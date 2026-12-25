using System;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Ranger.GunMoves
{
    // THE TWIN VORTEX'S KATA (D-077, 2026-12-24): both guns out, and every way at once is covered. Beat by beat it takes a
    // stance and fires both, at whoever is there and at whoever is behind; at the start of it nothing
    // touches the dancer, and a blow that goes by makes the dance longer.
    //
    // ai[1] the beats danced; ai[2] the way it began.
    public class GunKata : GunSpell
    {
        private static readonly Color Pale = new Color(214, 255, 240);
        private static readonly Color Vortex = new Color(60, 230, 190);
        private static readonly Color Deep = new Color(22, 116, 126);

        private float one, other;

        protected override int Lasts => TwinVortexSMG.KataTicks;

        protected override int Size => 40;

        public override bool? CanDamage() => false;

        public override bool ShouldUpdatePosition() => false;

        // The stances, one after another: each gun's angle from the way it began.
        private static readonly float[] Fore = { 0f, 0.8f, 2.4f, 3.9f, 5.2f, 6.28f, 0.5f, 5.7f };
        private static readonly float[] Back = { 3.14f, 4.4f, 5.6f, 0.7f, 2.2f, 2.9f, 3.9f, 2.6f };

        protected override void Begins()
        {
            one = Projectile.ai[2];
            other = one + MathHelper.Pi;
            SoundEngine.PlaySound(SoundID.Item24 with { Volume = 0.6f, Pitch = 0.2f }, Owner.Center);
            Moves.Dodged = false;

            if (Mine)
            {
                Moves.Dodge(TwinVortexSMG.DodgeTicks);
            }
        }

        protected override void Lives()
        {
            Projectile.Center = Owner.Center;
            Moves.TakeGun();
            Owner.itemAnimation = Owner.itemTime = Math.Max(Owner.itemTime, 2);

            int beat = Age / TwinVortexSMG.BeatTicks;
            float a = Projectile.ai[2] + Fore[beat % Fore.Length], b = Projectile.ai[2] + Back[beat % Back.Length];

            if (Mine)
            {
                if (Moves.Dodged)
                {
                    // it went by: the dance goes on
                    Moves.Dodged = false;
                    Moves.Dodge(TwinVortexSMG.DodgeTicks);
                    Projectile.timeLeft = Math.Min(Projectile.timeLeft + TwinVortexSMG.DodgeTicks, TwinVortexSMG.KataTicks);
                    Projectile.netUpdate = true;
                    ParticleBursts.Ring(Owner.Center, Pale, 10f, 60f, 14, 2);
                }

                if (Age % TwinVortexSMG.BeatTicks == 1)
                {
                    // one gun for the nearest, the other for whoever is on the far side; else the stance's own way
                    NPC first = Nearest(Owner.Center, TwinVortexSMG.KataReach);
                    NPC second = first == null ? null : Nearest(Owner.Center, TwinVortexSMG.KataReach, n => n.whoAmI != first.whoAmI && (n.Center.X - Owner.Center.X) * (first.Center.X - Owner.Center.X) < 0f);

                    if (first != null && beat % 2 == 0)
                    {
                        a = (first.Center - Owner.Center).ToRotation();
                    }

                    if ((second ?? first) is NPC last && beat % 2 == 1)
                    {
                        b = (last.Center - Owner.Center).ToRotation();
                    }

                    Round(a);
                    Round(b);
                }
            }

            one = one.AngleLerp(a, 0.55f);
            other = other.AngleLerp(b, 0.55f);
            Owner.ChangeDir(beat % 4 < 2 ? 1 : -1);
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, one - MathHelper.PiOver2);
            Owner.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full, other - MathHelper.PiOver2);
            Lighting.AddLight(Owner.Center, 0.12f, 0.4f, 0.34f);
        }

        private void Round(float way)
        {
            Vector2 along = way.ToRotationVector2();
            Spawn<Guns.VortexTwin>(Shoulder + along * 34f, along * 13f, TwinVortexSMG.KataShare, 0f, false);
            ParticleBursts.Flash(Shoulder + along * 44f, Vortex, 1, 2, 5);

            if (Age % (TwinVortexSMG.BeatTicks * 2) == 1)
            {
                SoundEngine.PlaySound(SoundID.Item11 with { Volume = 0.6f, Pitch = 0.15f }, Owner.Center);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            // two ribbons of vortex light in the wake of the muzzles
            float fade = Math.Min(1f, Projectile.timeLeft / 8f);
            ArtCells.Begin();

            for (int gun = 0; gun < 2; gun++)
            {
                float from = gun == 0 ? one : other;
                ArtCells.Band(Shoulder, 40f, 52f, from, from - 1.5f, (s, b) =>
                {
                    float mid = Math.Abs(b - 0.5f) * 2f, edge = 1f - s;
                    return mid > edge ? Color.Transparent : mid < edge * 0.35f ? Glow(Pale, 0.8f * edge) : mid < edge * 0.7f ? Glow(Vortex, 0.8f * edge) : Glow(Deep, 0.8f * edge);
                });
            }

            ArtCells.End(Color.White, Color.Transparent, fade);
            Color light = Lighting.GetColor(Owner.Center.ToTileCoordinates());
            Item item = Owner.HeldItem;
            Vector2 held = new Vector2(15f, 21f);
            DrawGun(item, Shoulder + other.ToRotationVector2() * 7f, other, held, Color.Lerp(light, Color.Black, 0.2f), 0);
            DrawGun(item, Shoulder + one.ToRotationVector2() * 7f, one, held, light, 1);
            return false;
        }
    }
}
