using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Boss;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Finishers;

namespace Eternia.Content.Projectiles.Warrior.Moves
{
    // THE SOULFORGED GREATSABER HAS A TRIGGER (D-077): three cells of soul in its guard. Pull it (right
    // click) as the blade bites -- a breath before, a breath after -- and a cell goes off in the wound,
    // in a crescent of gold (Finishers.GildedCrescent). Pulled at nothing, the cell is wasted. Every
    // few cuts that land fill one again.
    //
    // ai[0]: 0 down, 1 up.
    public class TriggerCut : HeldMove
    {
        private static readonly Color Gold = new Color(255, 205, 90);
        private static readonly Color Spark = new Color(255, 244, 200);

        private bool wasDown = true;        // the button must be pressed anew
        private int pulledAt = -99;
        private int hitAt = -99;
        private int clock;                  // its own time: the blade's stops when it bites
        private bool fired;
        private Vector2 wound;
        private float kick;

        protected override bool Wields(Item item) => item.ModItem is SoulforgedGreatsaber;

        protected override void Start()
        {
            SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.15f, PitchVariance = 0.08f }, Owner.Center);
        }

        protected override void Move()
        {
            bool up = Projectile.ai[0] > 0f;
            Cut(up ? 1.6f : -2.1f, up ? -2f : 1.6f, 0.2f);

            // the shot throws the blade on
            Angle += Facing * (up ? -1f : 1f) * kick * 0.25f;
            Hand -= Angle.ToRotationVector2() * kick * 6f;
            kick *= 0.8f;
        }

        protected override bool Cuts => T >= 0.2f && T <= 0.85f;

        protected override float Width => 26f;

        protected override void Struck(NPC target, NPC.HitInfo hit)
        {
            if (hitAt < 0)
            {
                hitAt = clock;
                wound = Vector2.Clamp(Point, target.TopLeft, target.BottomRight);
                (Owner.HeldItem.ModItem as SoulforgedGreatsaber)?.Feed();
            }
        }

        protected override void Effects()
        {
            Lighting.AddLight(Point, Gold.ToVector3() * (0.25f + kick));
            clock++;

            if (Projectile.owner != Main.myPlayer || Owner.HeldItem.ModItem is not SoulforgedGreatsaber saber)
            {
                return;
            }

            bool down = Owner.controlUseTile;

            if (down && !wasDown && pulledAt < 0 && saber.Cells > 0)
            {
                pulledAt = clock;
                saber.Spend();
                SoundEngine.PlaySound(SoundID.Item98 with { Pitch = -0.2f, Volume = 0.5f }, Owner.Center);
                ParticleBursts.Sparks(Hand + Angle.ToRotationVector2() * 16f, Gold, 6, 3f, 14);
            }

            wasDown = down;

            if (fired || pulledAt < 0 || hitAt < 0 || pulledAt < hitAt - SoulforgedGreatsaber.Early || pulledAt > hitAt + SoulforgedGreatsaber.Late)
            {
                return;
            }

            fired = true;
            kick = 1f;
            SoundEngine.PlaySound(SoundID.Item14 with { Pitch = 0.3f, Volume = 0.8f }, wound);
            SoundEngine.PlaySound(SoundID.Item36 with { Pitch = -0.2f, Volume = 0.7f }, wound);
            ParticleBursts.Flash(wound, Gold, 2, 5, 10);
            ShotFx.Shards(wound, Spark, 16, 6f, 0.15f, 28);
            ShotFx.Punch(wound, 4f, 10);
            float radius = Vector2.Distance(Shoulder, wound);
            HeldFinisher.Spawn<GildedCrescent>(Owner, Projectile, Shoulder, (int)(Projectile.damage / SoulforgedGreatsaber.CutDamage * SoulforgedGreatsaber.CellDamage + 0.5f), radius);
        }

        protected override void DrawMove(Color light)
        {
            if (Cuts)
            {
                DrawGhosts(Gold, fired ? 5 : 2, 0.17f, fired ? 0.6f : 0.25f);
            }

            DrawSword(light);

            if (kick > 0.05f)
            {
                DrawSword(new Color(Spark.R, Spark.G, Spark.B, 0), opacity: kick);
            }

            // the cells in the guard: lit, or a dark socket
            if (Projectile.owner != Main.myPlayer || Owner.HeldItem.ModItem is not SoulforgedGreatsaber saber)
            {
                return;
            }

            Vector2 way = Angle.ToRotationVector2();
            Vector2 side = way.RotatedBy(-Facing * MathHelper.PiOver2);
            ArtCells.Begin();

            for (int i = 0; i < SoulforgedGreatsaber.MostCells; i++)
            {
                Vector2 at = Hand + way * (20f + 9f * i) + side * 11f;
                bool lit = i < saber.Cells;
                ArtCells.Line(at, at + way * 4f, lit ? Gold : new Color(70, 56, 40), 2);

                if (lit)
                {
                    ArtCells.Dot(at + way * 2f, Spark);
                }
            }

            ArtCells.End(Color.White, new Color(44, 30, 16));
        }
    }
}
