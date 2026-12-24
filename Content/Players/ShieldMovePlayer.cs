using System;
using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Guardian;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Guardian;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Players
{
    // WHAT A SHIELD'S GESTURE NEEDS FROM ITS BEARER (D-077, the shields; Projectiles.Held.ShieldMove):
    //   * the right button, read while the left one keeps the aura up, and the rest between gestures;
    //   * the blows the raised shield took and still holds (Ember's rings, Mythril's vibrations, the
    //     Aegis's lit quarters): each shield says how many it keeps, and they fade if nothing feeds them;
    //   * the parry (Training Shield): a few ticks in which a blow is turned instead of taken;
    //   * the cover: what is in front does not touch who rams it; and the vanishing (Nightfall).
    // Its owner's client decides all of it; what others must see travels in the move, or in the frame the
    // held shield shows (IHeldWeapon.HeldFrame).
    public class ShieldMovePlayer : ModPlayer
    {
        // How long the blows a shield holds last without another one.
        public const int HoldTicks = 720;

        private bool rightWasDown;
        // (each shield rests on its own: another one in the hand is another gesture)
        private readonly Dictionary<int, uint> readyAt = new();
        private int tells;

        private int storedFor;
        private uint fadesAt;
        private int stored;

        private uint parryUntil;
        private uint coverUntil;
        private uint vanishUntil;

        private static uint Now => Main.GameUpdateCount;

        // ---- the button -------------------------------------------------------------------------

        // Every tick a shield is held, its owner's client (ShieldWeapon.HoldItem).
        public void Tend(ShieldWeapon shield)
        {
            bool down = Player.controlUseTile && !Player.tileInteractionHappened && !Player.mouseInterface &&
                !Main.HoveringOverAnNPC && !Player.noItems && !Player.CCed && !Player.dead;

            if (down && !rightWasDown)
            {
                Press(shield);
            }

            rightWasDown = Player.controlUseTile;
        }

        private void Press(ShieldWeapon shield)
        {
            // what it left standing (a dome, a wall of light) answers the button before anything else
            if (!shield.RightClicks || shield.Recall(Player) || ShieldMove.Takes(Player))
            {
                return;
            }

            bool held = shield.NeedsFeet && Player.GetModPlayer<GuardianSkillPlayer>().Planted;

            if (held || !Ready || !shield.CanUseItem(Player) || !shield.StartMove(Player, this, Main.MouseWorld - Player.MountedCenter))
            {
                SoundEngine.PlaySound(SoundID.Tink with { Volume = 0.35f, Pitch = -0.5f }, Player.Center);
                return;
            }

            Rest(shield.GestureRest);
        }

        // Is the held shield's gesture ready?
        public bool Ready => !readyAt.TryGetValue(Player.HeldItem.type, out uint at) || Now >= at;

        // The held shield's next gesture has to wait this long.
        public void Rest(int ticks)
        {
            readyAt[Player.HeldItem.type] = Now + (uint)Math.Max(0, ticks);
            tells = ticks >= 90 ? Player.HeldItem.type : 0;
        }

        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer)
            {
                return;
            }

            // rested: a glint and a chime, so nobody has to count
            if (tells > 0 && tells == Player.HeldItem.type && Ready)
            {
                tells = 0;

                if (Player.HeldItem.ModItem is ShieldWeapon shield)
                {
                    SoundEngine.PlaySound(SoundID.MaxMana with { Volume = 0.3f, Pitch = 0.25f }, Player.Center);
                    ParticleBursts.Flash(Player.Center + new Vector2(Player.direction * 8f, 0f), shield.AuraColor * 0.7f, 1, 2, 12);
                }
            }

            if (stored > 0 && Now >= fadesAt)
            {
                stored = 0;
            }
        }

        // ---- the blows it holds -----------------------------------------------------------------

        // How many blows this shield holds now.
        public int Stored(ShieldWeapon shield) => storedFor == shield.Type ? stored : 0;

        public void Store(ShieldWeapon shield, int most)
        {
            int had = Stored(shield);
            storedFor = shield.Type;
            stored = Math.Min(most, had + 1);
            fadesAt = Now + HoldTicks;

            if (stored > had)
            {
                SoundEngine.PlaySound(SoundID.Item35 with { Volume = 0.5f, Pitch = -0.4f + 0.25f * stored }, Player.Center);
                ParticleBursts.Ring(Player.Center + new Vector2(Player.direction * 8f, 0f), shield.AuraColor, 6f, 20f + 6f * stored, 14, 2);
            }
        }

        // Lets go of them all: how many there were.
        public int Spend(ShieldWeapon shield)
        {
            int had = Stored(shield);
            stored = 0;
            return had;
        }

        public override void OnHurt(Player.HurtInfo info)
        {
            if (Player.whoAmI == Main.myPlayer && DefensiveAuraProjectile.Stands(Player) && Player.HeldItem.ModItem is ShieldWeapon shield)
            {
                shield.OnBlowTaken(Player, this, info);
            }
        }

        // Who dealt this blow: a foe, or null (a shot, a trap, a fall).
        public static NPC Striker(Player.HurtInfo info) =>
            info.DamageSource.TryGetCausingEntity(out Entity entity) ? entity as NPC : null;

        // Is a point on the side the shield faces?
        public bool Before(Vector2 at) => (at.X - Player.Center.X) * Player.direction > -6f;

        // ---- the parry --------------------------------------------------------------------------

        public void OpenParry(int ticks) => parryUntil = Now + (uint)ticks;

        public override bool FreeDodge(Player.HurtInfo info)
        {
            if (Now >= parryUntil || Player.HeldItem.ModItem is not ShieldWeapon shield)
            {
                return false;
            }

            parryUntil = 0;
            Player.SetImmuneTimeForAllTypes(30);
            Player.GetModPlayer<GuardianPlayer>().TurnBlow(info.SourceDamage);
            shield.OnParry(Player, info);
            return true;
        }

        // ---- the cover --------------------------------------------------------------------------

        // For this many ticks, no foe in front touches the bearer.
        public void Cover(int ticks) => coverUntil = Math.Max(coverUntil, Now + (uint)ticks);

        // For this many ticks there is nobody there: nothing touches them, and nothing of them is drawn.
        public void Vanish(int ticks) => vanishUntil = Math.Max(vanishUntil, Now + (uint)ticks);

        public bool Vanished => Now < vanishUntil;

        public override bool CanBeHitByNPC(NPC npc, ref int cooldownSlot) => !Vanished && (Now >= coverUntil || !Before(npc.Center));

        public override bool CanBeHitByProjectile(Projectile proj) => !Vanished;

        public override void HideDrawLayers(PlayerDrawSet drawInfo)
        {
            if (!Vanished)
            {
                return;
            }

            foreach (PlayerDrawLayer layer in PlayerDrawLayerLoader.Layers)
            {
                layer.Hide();
            }
        }
    }
}
