using System;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Items.Weapons.Promotion;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Infinity
{
    // WHAT THE CODEX'S GATES THROW (D-077, 2026-12-24): the arsenal itself, nine weapons of pure mana made of gold,
    // flung like spears; the books go spinning. It goes through a foe, sticks in the ground a moment, and is light.
    //
    // ai[0]: which of the nine. ai[1]: 1 when it has struck a wall.
    public class GateArm : InfinitySpell
    {
        private const int StuckTicks = 26;

        private static readonly string[] Paths =
        {
            "ETERNIA/Content/Items/Weapons/Magic/ManaSpark",
            "ETERNIA/Content/Items/Weapons/Magic/StarlitWand",
            "ETERNIA/Content/Items/Weapons/Promotion/InfinityTome",
            "ETERNIA/Content/Items/Weapons/Magic/ArcaneSiphon",
            "ETERNIA/Content/Items/Weapons/Magic/WellspringTome",
            "ETERNIA/Content/Items/Weapons/Magic/RecursionScepter",
            "ETERNIA/Content/Items/Weapons/Magic/Loopstaff",
            "ETERNIA/Content/Items/Weapons/Magic/BoundlessOrb",
            "ETERNIA/Content/Items/Weapons/Magic/CodexOfTheInfinite",
        };

        private static Asset<Texture2D>[] arms;
        private static int[] types;

        protected override int Lasts => 90;

        protected override int Size => 18;

        protected override int MostFoes => 2;

        private int Which => Math.Clamp((int)Projectile.ai[0], 0, Paths.Length - 1);

        private static bool Book(int which) => which is 2 or 4 or 8;

        public override void SetStaticDefaults()
        {
            types = new[]
            {
                ModContent.ItemType<ManaSpark>(), ModContent.ItemType<StarlitWand>(), ModContent.ItemType<InfinityTome>(),
                ModContent.ItemType<ArcaneSiphon>(), ModContent.ItemType<WellspringTome>(), ModContent.ItemType<RecursionScepter>(),
                ModContent.ItemType<Loopstaff>(), ModContent.ItemType<BoundlessOrb>(), ModContent.ItemType<CodexOfTheInfinite>(),
            };

            if (Main.dedServ)
            {
                return;
            }

            arms = new Asset<Texture2D>[Paths.Length];

            for (int i = 0; i < Paths.Length; i++)
            {
                arms[i] = ModContent.Request<Texture2D>(Paths[i]);
            }
        }

        public override void Unload()
        {
            arms = null;
            types = null;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.tileCollide = true;
        }

        public override bool? CanDamage() => State == 0f ? null : false;

        protected override void Begins() => Projectile.rotation = Projectile.velocity.ToRotation();

        protected override void Lives()
        {
            Lighting.AddLight(Projectile.Center, new Vector3(0.8f, 0.6f, 0.25f));

            if (State > 0f)
            {
                Projectile.velocity = Vector2.Zero;

                if (Projectile.localAI[1]++ == 0f)
                {
                    Projectile.timeLeft = StuckTicks;
                }

                return;
            }

            Projectile.rotation = Book(Which) ? Projectile.rotation + 0.5f : Projectile.velocity.ToRotation();

            if (!Main.dedServ)
            {
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center + Main.rand.NextVector2Circular(6f, 6f) - Projectile.velocity * 0.4f, Projectile.velocity * 0.05f, Main.rand.NextBool() ? PureMana.Gold[1] : PureMana.Gold[2], 16));
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (State == 0f)
            {
                State = 1f;
                Projectile.position += oldVelocity.SafeNormalize(Vector2.Zero) * 8f;
                Projectile.velocity = Vector2.Zero;
                Projectile.netUpdate = true;
                SoundEngine.PlaySound(SoundID.Dig with { Volume = 0.5f, Pitch = 0.3f, MaxInstances = 4 }, Projectile.Center);
                ParticleBursts.Sparks(Projectile.Center, PureMana.Gold[1], 6, 3.4f, 16);
            }

            return false;
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ShotFx.Twinkle(Projectile.Center, PureMana.Gold[0], 8, 14, diagonal: true);
            ParticleBursts.Sparks(Projectile.Center, PureMana.Gold[1], 7, 4.4f, 18);

            if (StruckFoes >= MostFoes)
            {
                Projectile.Kill();
            }
        }

        public override void OnKill(int timeLeft) => ParticleBursts.Motes(Projectile.Center, PureMana.Gold[1], 8, 16f, 30);

        public override bool PreDraw(ref Color lightColor)
        {
            float fade = State > 0f ? Projectile.timeLeft / (float)StuckTicks : 1f;

            if (State == 0f)
            {
                // the way it came, a blade of light
                Vector2 way = Projectile.velocity.SafeNormalize(Vector2.UnitX);
                float length = MathHelper.Clamp(Age * 22f, 0f, 96f);
                ArtCells.Begin();
                ArtCells.Strip(Projectile.Center - way * length, way, length, 6f, (s, b) =>
                {
                    float half = 5f * s / length;
                    return Math.Abs(b) > half ? Color.Transparent : Math.Abs(b) < half * 0.4f ? Veil(PureMana.Gold[0], 0.8f) : Veil(PureMana.Gold[1], 0.55f);
                });
                ArtCells.End(Color.White, Color.Transparent, 0.8f);
            }

            Draw(Which, Projectile.Center, Projectile.rotation, 1f, fade);
            return false;
        }

        // One of the nine, its head the way it goes, in gold light. out: how much of it is out of its gate.
        public static void Draw(int which, Vector2 at, float rotation, float out1, float opacity)
        {
            Texture2D texture = arms?[which]?.Value;

            if (texture == null || out1 <= 0f)
            {
                return;
            }

            // (the first frame of its strip; the item's own size is a frame's)
            int tall = Math.Min(texture.Height, ContentSamples.ItemsByType[types[which]].height);
            var frame = new Rectangle(0, 0, texture.Width, tall);
            float turn = rotation + (Book(which) ? 0f : MathHelper.PiOver4), scale = 0.55f + 0.45f * out1;
            Vector2 origin = frame.Size() / 2f, place = at - Main.screenPosition;
            Color halo = PureMana.Gold[1] with { A = 0 };

            for (int i = 0; i < 4; i++)
            {
                Main.EntitySpriteDraw(texture, place + (MathHelper.PiOver2 * i).ToRotationVector2() * 2f, frame, halo * (0.7f * opacity), turn, origin, scale, SpriteEffects.None);
            }

            Main.EntitySpriteDraw(texture, place, frame, Color.Lerp(Color.White, PureMana.Gold[1], 0.35f) * opacity, turn, origin, scale, SpriteEffects.None);
        }
    }
}
