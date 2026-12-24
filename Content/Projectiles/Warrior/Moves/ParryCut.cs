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
    // THE SOULFORGED SABRE PLAYS THE SHOT BACK (D-077): a shot of the foe's that meets its edge is
    // turned round and sent at the cursor (ReturnedShot), and leaves a charge of soul in the blade; the
    // next cut spends one and lashes out with 01's chain (Finishers.SoulChain). The right click holds
    // it in guard: it does not cut, and turns everything that comes from the front.
    //
    // ai[0]: 0 down, 1 up, 2 the guard; +10 when the cut spends a charge.
    public class ParryCut : HeldMove
    {
        public const int Guard = 2;

        private const float Open = 0.3f;

        private static readonly Color Soul = new Color(180, 115, 255);
        private static readonly Color Edge = new Color(236, 214, 255);

        private int guarded;
        private int flashed;

        private int Kind => (int)Projectile.ai[0] % 10;
        private bool Charged => Projectile.ai[0] >= 10f;

        protected override bool Wields(Item item) => item.ModItem is SoulforgedSabre;

        protected override Button Listens => Kind == Guard ? Button.Right : Button.None;

        protected override bool Waits => Kind == Guard && Pressed && T >= Open && guarded < SoulforgedSabre.GuardTicks;

        protected override void Start()
        {
            SoundEngine.PlaySound(SoundID.Item15 with { Pitch = Kind == Guard ? 0.3f : 0.1f * Kind, Volume = 0.55f, PitchVariance = 0.08f }, Owner.Center);
        }

        protected override void Move()
        {
            if (Kind != Guard)
            {
                // wide, low hand: the sabre is always between its owner and the shot
                Cut(Kind == 0 ? -1.9f : 1.5f, Kind == 0 ? 1.4f : -1.8f, 0.1f, 0.95f, 12f);
                return;
            }

            if (Waits)
            {
                guarded++;

                if (Projectile.owner == Main.myPlayer && guarded % 5 == 0)
                {
                    float wish = (Main.MouseWorld - Shoulder).ToRotation();

                    if (Math.Abs(MathHelper.WrapAngle(wish - Aim)) > 0.04f)
                    {
                        Projectile.ai[2] = wish;
                        Projectile.netUpdate = true;
                    }
                }
            }

            // upright, across the way the shots come
            float set = EaseOut(Span(0f, Open)) * (1f - Span(0.75f, 1f));
            Angle = Aim - Facing * MathHelper.PiOver2 * 0.95f * set;
            Hand = Shoulder + Aim.ToRotationVector2() * (10f + 6f * set) - Angle.ToRotationVector2() * 15f * set;
            Reach = SwordReach;
        }

        protected override bool Cuts => Kind != Guard && T >= 0.1f && T <= 0.85f;

        private bool Turns => Kind == Guard ? T >= Open * 0.6f && T <= 0.85f : T <= 0.85f;

        protected override void Struck(NPC target, NPC.HitInfo hit)
        {
            if (Charged)
            {
                ShotFx.Crackle(target.Center, Soul, 3, 22f);
            }
        }

        protected override void Effects()
        {
            Lighting.AddLight(Point, Soul.ToVector3() * 0.35f);
            flashed--;

            if (Charged && ReachesTick(2) && Projectile.owner == Main.myPlayer)
            {
                HeldFinisher.Spawn<SoulChain>(Owner, Projectile, Owner.MountedCenter, (int)(Projectile.damage * SoulforgedSabre.ChainShare + 0.5f));
            }

            // turning a shot is its owner's client's to see: the shot sent back tells the rest
            if (Projectile.owner == Main.myPlayer && Turns)
            {
                TurnShots();
            }
        }

        private void TurnShots()
        {
            Vector2 way = Angle.ToRotationVector2();

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile shot = Main.projectile[i];

                if (!ReturnedShot.CanTurn(shot) || !LineHits(shot.Hitbox, Hand - way * 8f, Point + way * 6f, (Kind == Guard ? 40f : 30f) * Projectile.scale))
                {
                    continue;
                }

                ReturnedShot.Send(Owner, Projectile, shot);
                flashed = 8;

                if (Owner.HeldItem.ModItem is SoulforgedSabre sabre)
                {
                    sabre.Charge();
                }
            }
        }

        protected override void DrawMove(Color light)
        {
            if (Cuts)
            {
                DrawGhosts(Soul, Charged ? 4 : 2, 0.16f, Charged ? 0.5f : 0.25f);
            }

            DrawSword(light);

            if (Kind == Guard)
            {
                // the wall it makes: a thin bow of light before the blade
                float set = Span(0f, Open) * (1f - Span(0.75f, 1f));
                Vector2 middle = Hand + Angle.ToRotationVector2() * 32f - Aim.ToRotationVector2() * 30f;
                Color wall = flashed > 0 ? Edge : Soul;
                ArtCells.Begin();
                ArtCells.Band(middle, 44f, 50f, Aim - 0.85f, Aim + 0.85f, (f, b) =>
                {
                    float edge = 1f - Math.Abs(f - 0.5f) * 2f;
                    return edge < 0.12f && ((int)(f * 60f) & 1) == 0 ? Color.Transparent
                        : new Color(wall.R, wall.G, wall.B, 0) * (0.35f + 0.65f * edge);
                });
                ArtCells.End(Color.White, Color.Transparent, set * (flashed > 0 ? 1f : 0.55f));
            }

            // its charges, set in the blade like stones
            if (Projectile.owner == Main.myPlayer && Owner.HeldItem.ModItem is SoulforgedSabre held)
            {
                for (int i = 0; i < held.Charges; i++)
                {
                    ShotFx.Flare(Hand + Angle.ToRotationVector2() * (26f + 12f * i), Edge, 2, 0.9f);
                }
            }
        }
    }
}
