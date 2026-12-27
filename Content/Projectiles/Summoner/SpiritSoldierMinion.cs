using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Guardian;
using Eternia.Content.Projectiles.Ranger.EnergyMoves;

namespace Eternia.Content.Projectiles.Summoner
{
    // Two wisps fused into one. Steadier and harder-hitting -- the legion's rank and file.
    // VANGUARD: its first strike on a foe it has not struck lately hits twice as hard. It
    // remembers its last few foes, so darting between two of them does not double every blow;
    // on one foe it is a single opening strike (SummonDpsSourceSmokeTest does not count it).
    // A PHALANX (D-077, 2026-12-25; the hoplites of 300): they do not lunge about, they stand -- shield by shield, Files
    // to a rank, between you and the foe (or before you, with none near) -- and thrust their long spears all at the same
    // step, the ranks behind over the shoulders of the first. Each shield stops a small shot (SpiritBanner.GuardRest).
    public class SpiritSoldierMinion : LegionMinion
    {
        public const int AttackTicks = 36;
        public const float VanguardMult = 2f;
        private const int Remembered = 8;

        private const int Files = 3;
        private const int ThrustTicks = 9;
        private const float Reach = 96f;
        private const float RankGap = 26f;
        private const float FileGap = 28f;

        public static readonly Color Pale = new Color(236, 252, 255);
        public static readonly Color Blue = new Color(130, 208, 244);
        public static readonly Color Deep = new Color(40, 82, 140);

        public override int AttackInterval => AttackTicks;
        protected override Vector2 Bulk => new Vector2(44f, 52f);
        protected override float Slots => SummonSize.Small;
        public override float MoveSpeed => 9.5f;
        public override float Inertia => 12f;

        // Off duty: it walks its round, stops, looks one way and the other, and now and then drills with its spear.
        protected override SummonHabit Habit => Manner;
        private static readonly SummonHabit Manner = new() { OnFoot = true, Far = 180f, High = 3f, Pace = 1.35f, Loose = 12f, Least = 50, Most = 150 };
        private const int DrillTicks = 44;
        private float drill;

        // The last foes this soldier struck (whoAmI), oldest overwritten first; -1 = empty. Made in
        // SetDefaults, which runs for each soldier, so no two share it.
        private int[] struck;
        private int nextSlot;

        private Vector2 spear = Vector2.UnitX;
        private int guard;
        private int flash;

        private int Row => Rank / Files;

        // A spear is longer the farther back it stands: they all reach the same line.
        private float Length => Reach + RankGap * Row;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 26;
            Projectile.height = 30;
            struck = new int[Remembered];
            System.Array.Fill(struck, -1);
        }

        // Where this one stands: its file from top to bottom, the ones over a full rank behind it.
        private Vector2 Place(LegionMinionPlayer legion)
        {
            int inRow = Math.Min(Files, Ranks - Row * Files);
            float file = Rank % Files - (inRow - 1) / 2f;
            return legion.PhalanxAt + new Vector2(-legion.PhalanxFace * (Row * RankGap + 5f * Math.Abs(file)), file * FileGap);
        }

        // The lowest file has its feet on the ground, not in it.
        private Vector2 Standing(Vector2 at)
        {
            float feet = (Math.Min(Files, Ranks) - 1) / 2f * FileGap + 26f;
            return ShieldGround.Floor(at.X, at.Y, 2, 8) is float floor && floor - at.Y < feet ? new Vector2(at.X, floor - feet) : at;
        }

        protected override void Fight(Player player, NPC target)
        {
            LegionMinionPlayer legion = Legion;

            // the first of them leads: one foe, one wall
            if (Rank == 0)
            {
                legion.PhalanxFoe = target.whoAmI;

                if (Math.Abs(target.Center.X - player.Center.X) > 48f)
                {
                    legion.PhalanxFace = target.Center.X > player.Center.X ? 1 : -1;
                }

                Vector2 to = Standing(target.Center - new Vector2(legion.PhalanxFace * (target.width / 2f + 54f), 0f));
                legion.PhalanxAt = Vector2.DistanceSquared(legion.PhalanxAt, to) > 900f * 900f ? to : Vector2.Lerp(legion.PhalanxAt, to, 0.22f);
            }
            else if (legion.PhalanxFoe >= 0 && Main.npc[legion.PhalanxFoe].CanBeChasedBy())
            {
                target = Main.npc[legion.PhalanxFoe];
            }

            Vector2 place = Place(legion);
            Glide(place, MoveSpeed * 1.7f);
            Face = legion.PhalanxFace;
            Vector2 aim = (target.Center - Projectile.Center).SafeNormalize(new Vector2(Face, 0f));

            if (!Lunging)
            {
                spear = Vector2.Lerp(spear, aim, 0.35f).SafeNormalize(aim);
            }

            // all at the same step
            if (Ready && Beat() && Vector2.DistanceSquared(Projectile.Center, place) < 60f * 60f)
            {
                spear = aim;
                Strike(ThrustTicks);

                if (!Main.dedServ && Rank == 0)
                {
                    SoundEngine.PlaySound(SoundID.Item1 with { Pitch = 0.35f, Volume = 0.5f }, Projectile.Center);
                }
            }
        }

        // With no foe near they march behind you, shield by shield; where you stay, they break ranks.
        protected override void Rest(Player player)
        {
            LegionMinionPlayer legion = Legion;
            drill = 0f;

            if (player.GetModPlayer<SummonCampPlayer>().Camped)
            {
                base.Rest(player);

                if (Rank == 0)
                {
                    legion.PhalanxFoe = -1;
                    legion.PhalanxAt = Projectile.Center;
                }

                // two thrusts at nobody, its spear held level
                float level = (float)Math.Sin(MathHelper.Pi * Through(DrillTicks));
                drill = Antic is >= 8 and < 36 ? Math.Max(0f, (float)Math.Sin((Antic - 8) / 14f * MathHelper.Pi % MathHelper.Pi)) : 0f;
                Vector2 held = Vector2.Lerp(new Vector2(Face * 0.3f, -1f), new Vector2(Face, -0.08f), Math.Min(1f, level * 1.6f));
                spear = Vector2.Lerp(spear, held, 0.22f).SafeNormalize(-Vector2.UnitY);
                return;
            }

            if (Rank == 0)
            {
                legion.PhalanxFoe = -1;
                SummonCampPlayer camp = player.GetModPlayer<SummonCampPlayer>();
                legion.PhalanxFace = camp.Facing;
                // the first rank is the nearest to you, and the others that follow you come after the last
                float wide = Bulk.X + 10f;
                camp.Hold(SummonCampPlayer.Clear + wide + (Ranks - 1) / Files * RankGap);
                Vector2 to = Standing(new Vector2(camp.Leash(legion.PhalanxAt.X, SummonCampPlayer.Clear, wide), camp.Past(8).Y - player.height / 2f));
                legion.PhalanxAt = Vector2.DistanceSquared(legion.PhalanxAt, to) > 900f * 900f ? to : Vector2.Lerp(legion.PhalanxAt, to, 0.2f);
            }

            Vector2 place = Place(legion);
            Face = legion.PhalanxFace;
            spear = Vector2.Lerp(spear, new Vector2(Face * 0.3f, -1f), 0.15f).SafeNormalize(-Vector2.UnitY);

            if (!Strayed(player, place))
            {
                Glide(place, MoveSpeed * 1.7f);
            }
        }

        protected override void Spent()
        {
        }

        protected override float Lean => 0f;

        // The spear harms, not the body.
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float at = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + spear * Length, 14f, ref at);
        }

        // The shield takes a small shot that comes at it: the server takes it away, every client sees it break there.
        protected override void LegionAI(NPC target)
        {
            Lighting.AddLight(Projectile.Center, Blue.ToVector3() * 0.25f);
            flash = Math.Max(0, flash - 1);

            if (guard > 0)
            {
                guard--;
                return;
            }

            Rectangle shield = Utils.CenteredRectangle(Projectile.Center + new Vector2(Projectile.spriteDirection * 12f, 2f), new Vector2(26f, 36f));

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile shot = Main.projectile[i];

                if (!EnergyMove.Loose(shot) || !shot.Hitbox.Intersects(shield))
                {
                    continue;
                }

                guard = SpiritBanner.GuardRest;
                flash = 14;

                if (!Main.dedServ)
                {
                    SoundEngine.PlaySound(SoundID.NPCHit4 with { Pitch = 0.4f, Volume = 0.5f }, shot.Center);
                    ParticleBursts.Sparks(shot.Center, Pale, 7, 4f, 18);
                }

                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    shot.Kill();
                }

                return;
            }
        }

        // How far the spear is out, 0 to 1: out in three ticks, back in the rest.
        private float Thrust => !Lunging ? drill * 0.8f : SinceStrike < 3 ? (SinceStrike + 1) / 3f : MathHelper.Clamp(1f - (SinceStrike - 3) / (float)(ThrustTicks - 3), 0f, 1f);

        protected override void Behind(Color light)
        {
            float outBy = Thrust;
            Vector2 hand = Projectile.Center + new Vector2(Projectile.spriteDirection * 2f, 2f);
            float shaft = Length - 26f;
            Vector2 butt = hand - spear * (30f - 26f * outBy), tip = butt + spear * (shaft + 30f);
            Vector2 across = new Vector2(-spear.Y, spear.X);

            ArtCells.Begin();
            ArtCells.Line(butt, tip, Deep);
            ArtCells.Line(butt + spear * 4f - new Vector2(0f, 2f), tip - new Vector2(0f, 2f), Blue);

            // a leaf of a blade
            for (float s = -6f; s <= 14f; s += 2f)
            {
                float wide = s < 0f ? 3f + s * 0.3f : 3.6f * (1f - s / 15f);
                ArtCells.Line(tip + spear * s - across * wide, tip + spear * s + across * wide, s < 2f ? Blue : Pale);
            }

            ArtCells.End(light, new Color(20, 34, 70));

            if (outBy > 0.6f)
            {
                ShotFx.Flare(tip + spear * 12f, Pale, 4, 0.8f);
            }
        }

        protected override void Before(Color light)
        {
            if (flash > 0)
            {
                Vector2 at = Projectile.Center + new Vector2(Projectile.spriteDirection * 13f, 4f);
                ShotFx.Halo(at, Pale, 2, flash / 14f);
                ShotFx.Flare(at, Pale, 7, flash / 14f);
            }
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);

            if (System.Array.IndexOf(struck, target.whoAmI) < 0)
            {
                modifiers.SourceDamage *= VanguardMult;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (System.Array.IndexOf(struck, target.whoAmI) >= 0)
            {
                return;
            }

            struck[nextSlot] = target.whoAmI;
            nextSlot = (nextSlot + 1) % Remembered;
        }
    }
}
