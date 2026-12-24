using System;
using System.IO;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using ReLogic.Content;

using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Fighter;
using Eternia.Content.Systems;

namespace Eternia.Content.Projectiles.Held
{
    // ONE MOVE OF A FIST THAT FIGHTS ITS OWN WAY (D-077, the fists, 2026-12-24): an elbow, a knee, a
    // slip, a grab. A HeldMove whose weapon is the BODY -- both hands, how far it leans, how the legs
    // stand -- and whose blow lands like any punch: it builds the Combo, it pulses and heals inside a
    // gate, it carries the fist's signature (FistMovePlayer.Land).
    //
    // It travels as a punch does, so a signature can tell it is the hand's: ai[1] is the punch's KIND
    // (FighterPunchProjectile.KindHand), ai[2] the aim, and ai[0] holds the move's own number and how
    // long it lasts (own * Step + ticks). Foe is whoever it holds, and travels in SendExtraAI.
    //
    // A blow that takes the time of three punches stands for three (Worth), and one of a flurry for a
    // part of one: the Combo is built by time spent punching, whatever the gesture.
    public abstract class FistMove : HeldMove
    {
        private const int Step = 1000;

        // The tick a move last posed each player: while it does, HeldWeapon draws nothing.
        private static readonly uint[] posed = new uint[Main.maxPlayers + 1];

        protected int Own => (int)Projectile.ai[0] / Step;

        protected override int Duration => Math.Max(1, (int)Projectile.ai[0] % Step);

        // The foe it holds, or -1.
        protected int Foe = -1;

        // ---- the body, set by Move() every tick ------------------------------------------------

        // The other hand (null: at rest), and where its knuckles point.
        protected Vector2? OtherHand;
        protected float OtherAngle;

        // How far the body leans the way it faces (radians), and which frame the legs stand in
        // (-1: their own; 5: off the ground, a knee up).
        protected float Lean;
        protected int Legs = -1;

        // It turns round its own middle (a somersault), not on its feet.
        protected virtual bool Flips => false;

        // How many ordinary punches this blow stands for (the Combo it builds).
        protected virtual float Worth => 1f;

        private int struck;

        // own: the move's number. ticks: how long it lasts (0: the use). carry: Projectile.velocity.
        public static int Spawn<T>(Player player, Item item, Vector2 aim, int damage, float knockback, int own = 0, int ticks = 0, Vector2 carry = default) where T : FistMove
        {
            int lasts = Math.Clamp(ticks > 0 ? ticks : player.itemAnimationMax, 1, Step - 1);
            return Projectile.NewProjectile(player.GetSource_ItemUse(item), player.MountedCenter, carry,
                ModContent.ProjectileType<T>(), Math.Max(1, damage), knockback, player.whoAmI,
                own * Step + lasts, FighterPunchProjectile.KindHand, aim.ToRotation());
        }

        // Is a move posing this player now?
        public static bool Poses(Player player) => posed[player.whoAmI] > 0 && Main.GameUpdateCount - posed[player.whoAmI] <= 1;

        // The next part of the same move, its clock started again (its owner's client).
        protected void Turn(int own, int ticks)
        {
            Projectile.ai[0] = own * Step + Math.Clamp(ticks, 1, Step - 1);
            Projectile.localAI[0] = 0f;
            Projectile.netUpdate = true;
            struck = 0;
            Again();
        }

        protected override Color TintOf(Item item) => item.ModItem is IFistWeapon fist ? PunchLook.Swoosh(fist) : Color.White;

        protected override void Posed(Player owner)
        {
            posed[owner.whoAmI] = Main.GameUpdateCount;

            if (OtherHand is Vector2 other)
            {
                owner.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full, (other - Shoulder).ToRotation() - MathHelper.PiOver2 - owner.fullRotation);
            }

            owner.GetModPlayer<FistMovePlayer>().Pose(Lean * Facing, Legs, Flips);
        }

        // ---- the blow --------------------------------------------------------------------------

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);

            if (Owner.HeldItem.ModItem is IFistWeapon fist && Owner.GetModPlayer<FighterPlayer>().IsActiveWarrior())
            {
                fist.ModifyPunchHit(Owner, target, Projectile, ref modifiers);
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
            Owner.GetModPlayer<FistMovePlayer>().Land(Projectile, target, hit, damageDone, struck++ == 0 ? Worth : Math.Min(1f, Worth));

            if (Owner.HeldItem.ModItem is IFistWeapon fist)
            {
                PunchLook.Impact(fist, Vector2.Clamp(Point, target.TopLeft, target.BottomRight), Aim.ToRotationVector2());
            }
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.Write((short)Foe);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            Foe = reader.ReadInt16();
        }

        // ---- helpers for a move ----------------------------------------------------------------

        // The foe it holds, while it lives.
        protected NPC Held => Foe >= 0 && Foe < Main.maxNPCs && Main.npc[Foe].active ? Main.npc[Foe] : null;

        // The aim goes where the cursor does, a few times a second (its owner's client says it).
        protected void FollowAim(int every = 4)
        {
            if (Projectile.owner != Main.myPlayer || Main.GameUpdateCount % every != 0)
            {
                return;
            }

            float wish = (Main.MouseWorld - Shoulder).ToRotation();

            if (Math.Abs(MathHelper.WrapAngle(wish - Aim)) > 0.03f)
            {
                Projectile.ai[2] = wish;
                Projectile.netUpdate = true;
            }
        }

        // The use lasts as long as what comes next (its owner's client).
        protected void UseFor(int ticks) => Owner.itemAnimation = Owner.itemTime = Math.Max(2, ticks);

        // Throws an ordinary punch from this move (its owner's client): what a fist does when nobody is near.
        protected void ThrowPunch(float share, Vector2 from)
        {
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), from, Aim.ToRotationVector2() * Owner.HeldItem.shootSpeed,
                ModContent.ProjectileType<FighterPunchProjectile>(), Math.Max(1, (int)(Projectile.damage * share + 0.5f)), Projectile.knockBack, Projectile.owner);
        }

        // ---- drawing ---------------------------------------------------------------------------

        // The gauntlet on a hand, its knuckles along angle. frame: which of its frames (-1: the one its
        // animation shows).
        protected void DrawGauntlet(Vector2 hand, float angle, Color light, int frame = -1, float opacity = 1f, float scale = 1f)
        {
            WornFist.Draw(Owner, hand, angle, light, Math.Cos(angle) < 0.0, Projectile.scale * scale, frame, opacity);
        }

        // The other hand's gauntlet: behind, in the body's shade.
        protected void DrawOther(Color light, int frame = -1)
        {
            if (OtherHand is Vector2 other)
            {
                DrawGauntlet(other, OtherAngle, new Color((int)(light.R * 0.72f), (int)(light.G * 0.72f), (int)(light.B * 0.78f), light.A), frame);
            }
        }

        // The fist's punch (its _Punch sprite, knuckles first), as light or as itself.
        protected void DrawPunch(Vector2 at, float angle, Color color, float scale = 1f)
        {
            if (Owner.HeldItem.ModItem is IFistWeapon fist && Punch(fist) is Texture2D texture)
            {
                Main.EntitySpriteDraw(texture, at - Main.screenPosition, null, color, angle + MathHelper.PiOver2, texture.Size() / 2f, scale, SpriteEffects.None, 0);
            }
        }

        private Asset<Texture2D> punch;

        private Texture2D Punch(IFistWeapon fist)
        {
            if (punch == null && ModContent.HasAsset(fist.PunchTexture))
            {
                punch = ModContent.Request<Texture2D>(fist.PunchTexture);
            }

            return punch?.Value;
        }
    }
}
