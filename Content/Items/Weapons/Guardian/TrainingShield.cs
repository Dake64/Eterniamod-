using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Promotion;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Guardian.Moves;
using Eternia.Content.Projectiles.Guardian;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Items.Weapons.Guardian
{
    // The Guardian (Escudero) promotion reward: the signature shield that channels a
    // strong Defensive Aura. Unlike the open shield line, this one is locked to the
    // Guardian subclass (it is the promotion reward), and it benefits fully from the
    // Escudero's Defense-tree aura shaping.
    //
    // Signature -- DISCIPLINE: Guard builds a quarter faster while it is held. The shield
    // that teaches the Bastion.
    //
    // Gesture -- PARRY (D-077): the shield a Guardian learns on teaches the one thing that cannot be
    // bought: WHEN. Raised, or snapped forward, just before a blow lands, the blow is turned.
    public class TrainingShield : ShieldWeapon
    {
        // --- Aura identity (hardmode-entry tier) ---
        public override int AuraPulseInterval => 15;
        public override float AuraRadius => 162f;
        public override Color AuraColor => new Color(210, 200, 150);

        public override string SignatureName => "DISCIPLINE";
        public override string SignatureText => "Guard builds 25% faster while it is held";

        public override void SetDefaults()
        {
            Item.damage = 30;
            SetShieldDefaults(size: 40, knockback: 3f, value: Item.buyPrice(gold: 2), rarity: ItemRarityID.LightRed);
        }

        public override bool CanUseItem(Player player)
        {
            return SubclassLockHelper.PlayerHasSubclass(player, "Guardian") && base.CanUseItem(player);
        }

        public override void HoldItem(Player player)
        {
            base.HoldItem(player);
            player.GetModPlayer<GuardianPlayer>().AccGuardGainMult *= 1.25f;
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            base.ModifyTooltips(tooltips);

            SubclassLockHelper.AddTooltip(
                Mod,
                tooltips,
                "Guardian");
        }

        // ---- its gesture ------------------------------------------------------------------------

        public override string GestureName => "PARRY";
        public override string GestureKey => "RIGHT CLICK, OR RAISE IT";
        public override string GestureText => $"just before a blow lands ({ParryTicks} ticks): it does not touch you, builds its Guard, and goes back for {ParryDamage:0.#}x damage";

        public const int ParryTicks = 12;
        public const float ParryDamage = 4f;
        public const int SnapTicks = 18;
        public const int Stagger = 75;          // how long who struck is dazed

        // The parry is learnt, not mashed: one snap, and a breath before the next.
        public override int GestureRest => 60;

        public override bool StartMove(Player player, ShieldMovePlayer state, Vector2 aim)
        {
            state.OpenParry(ParryTicks);
            ShieldMove.Spawn<ShieldParry>(player, Item, aim, 1f, SnapTicks, ShieldParry.Snap);
            return true;
        }

        public override void OnRaised(Player player, ShieldMovePlayer state)
        {
            if (state.Ready)
            {
                state.OpenParry(ParryTicks);
                state.Rest(GestureRest);
            }
        }

        public override void OnParry(Player player, Player.HurtInfo info)
        {
            NPC striker = ShieldMovePlayer.Striker(info);
            Vector2 aim = striker != null ? striker.Center - player.MountedCenter : new Vector2(-info.HitDirection, 0f);

            if (striker != null && !striker.boss)
            {
                striker.AddBuff(BuffID.Confused, Stagger);
            }

            ShieldMove.Spawn<ShieldParry>(player, Item, aim, 1f, SnapTicks, ShieldParry.Turned);
            Projectile.NewProjectile(player.GetSource_ItemUse(Item), player.MountedCenter, aim.SafeNormalize(Vector2.UnitX) * ParryCrescent.Speed,
                Terraria.ModLoader.ModContent.ProjectileType<ParryCrescent>(), ShieldMove.Share(player, Item, ParryDamage), 7f, player.whoAmI);
        }

        // (the chevrons)
        public override string[] AuraMark => mark;

        private static readonly string[] mark =
        {
            "...#...",
            "..#.#..",
            ".#.#.#.",
            "#.#.#.#",
            ".#...#.",
        };
    }
}
