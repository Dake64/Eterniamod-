using System;
using System.IO;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Warrior;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Projectiles.Warrior.Moves
{
    // THE BONEWARDEN SABRE COMES APART (D-077): its vertebrae slide off one another along a cord of old
    // blood and the whole spine lashes out, stiff as a whip of bone. It goes AROUND walls: the owner's
    // client looks for the lowest arch that reaches the cursor with nothing solid in the way, over or
    // under, and if there is none the spine stops at the wall.
    //
    // A tap is one crack and back. The button held keeps it stretched: the point follows the cursor
    // and whatever touches the spine is gnawed every HoldTicks. The dead only answer (the bone spike of
    // SwordIdentityGlobalItem) to the crack, never to the gnawing.
    //
    // Its point, its arch and the held button are the owner's; they travel in SendExtraAI.
    // The art (three frames: vertebra, small vertebra, fang) is in tools/weapons/BonewardenSabre.js.
    public class VertebraLash : HeldMove
    {
        private const int Joints = 24;              // the spine's path, in pieces
        private const float Spacing = 15f;          // between one vertebra and the next
        private const float Out = 0.24f, Taut = 0.5f, Back = 0.64f;

        private static readonly float[] Arches = { 14f, -14f, 34f, -34f, 58f, -58f, 86f, -86f, 120f, -120f, 156f };
        private static readonly Color Cord = new Color(192, 57, 43);
        private static readonly Color Bone = new Color(239, 226, 192);

        public override string Texture => "ETERNIA/Content/Projectiles/Warrior/Moves/VertebraLash";

        private readonly Vector2[] path = new Vector2[Joints + 1];
        private int last;                           // how far along the path it is out now
        private Vector2 mark;                       // where its point goes, from the shoulder
        private float arch = Arches[0];
        private float bowed = Arches[0];
        private bool held;
        private bool gnawing;
        private int gnaw;

        protected override bool Wields(Item item) => item.ModItem is BonewardenSabre;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 3;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.ownerHitCheck = false;       // it reaches round corners; the path itself stops at walls
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.WriteVector2(mark);
            writer.Write(arch);
            writer.Write(held);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            mark = reader.ReadVector2();
            arch = reader.ReadSingle();
            held = reader.ReadBoolean();
        }

        private bool AtFullStretch => T >= Taut && T < Back;

        protected override bool Waits => held && AtFullStretch;

        protected override Vector2 Point => path[last];

        protected override void Start()
        {
            bowed = arch;
            SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.35f, Volume = 0.8f }, Owner.Center);
        }

        // The owner aims it: all the way out to the cursor, then after it while the button is held.
        private void Steer()
        {
            if (Projectile.owner != Main.myPlayer)
            {
                return;
            }

            Vector2 wish = Main.MouseWorld - Shoulder;
            float reach = BonewardenSabre.LashReach * Projectile.scale;
            float length = MathHelper.Clamp(wish.Length(), 70f, reach);
            wish = wish.SafeNormalize(Vector2.UnitX * Facing) * length;

            bool first = Age == 0 && mark == Vector2.Zero;

            if (first || Waits)
            {
                mark = first ? wish : Vector2.Lerp(mark, wish, 0.16f);
            }

            if (first || (Waits && gnaw % 5 == 0))
            {
                arch = FindArch();
                Projectile.netUpdate = true;
            }

            bool now = Owner.channel && !Owner.noItems && !Owner.CCed;

            if (now != held)
            {
                held = now;
                Projectile.netUpdate = true;
            }
        }

        private Vector2 Along(Vector2 from, Vector2 to, float bow, float q)
        {
            Vector2 line = to - from;
            Vector2 up = new Vector2(line.Y, -line.X).SafeNormalize(-Vector2.UnitY);

            if (up.Y > 0f || (up.Y == 0f && up.X * Facing > 0f))
            {
                up = -up;
            }

            Vector2 a = from + line * 0.28f + up * bow;
            Vector2 b = from + line * 0.9f + up * bow * 1.1f;
            float m = 1f - q;
            return m * m * m * from + 3f * m * m * q * a + 3f * m * q * q * b + q * q * q * to;
        }

        private static bool Solid(Vector2 at) => Collision.SolidCollision(at - new Vector2(3f), 6, 6);

        // How many pieces of the path are clear, from the hand on.
        private int Clear(Vector2 from, Vector2 to, float bow)
        {
            Vector2 before = from;

            for (int i = 1; i <= Joints; i++)
            {
                Vector2 at = Along(from, to, bow, i / (float)Joints);

                if (Solid(at) || Solid((at + before) / 2f))
                {
                    return i - 1;
                }

                before = at;
            }

            return Joints;
        }

        // The lowest arch that gets there; if none does, the one that gets furthest.
        private float FindArch()
        {
            Vector2 from = Shoulder;
            float best = Arches[0];
            int far = -1;

            foreach (float bow in Arches)
            {
                int clear = Clear(from, from + mark, bow);

                if (clear == Joints)
                {
                    return bow;
                }

                if (clear > far)
                {
                    far = clear;
                    best = bow;
                }
            }

            return best;
        }

        protected override void Move()
        {
            Steer();
            Vector2 goal = mark == Vector2.Zero ? Aim.ToRotationVector2() * BonewardenSabre.LashReach * 0.8f : mark;
            bowed = MathHelper.Lerp(bowed, arch, 0.25f);

            // thrown over the head, out, taut, and home
            float wind = Span(0f, Out);
            float gone = T < Out ? 0f : T < Taut ? EaseOut(Span(Out, Taut)) : T < Back ? 1f : 1f - (float)Math.Pow(Span(Back, 1f), 2);
            float turn = T < Taut ? (1f - gone) * -1.3f * Facing : 0f;
            float quiver = (T >= Taut ? 5f : 0f) * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 11f + Projectile.identity);

            float lift = T < Out ? Aim - Facing * (0.6f + 1.4f * wind) : Aim - Facing * 0.25f + turn * 0.6f;
            Hand = Shoulder + lift.ToRotationVector2() * (T < Out ? 8f : 13f);

            Vector2 to = Hand + (Shoulder + goal - Hand).RotatedBy(turn);
            last = 0;
            path[0] = Hand;

            if (gone > 0f)
            {
                int out_ = Math.Min((int)Math.Round(Joints * gone), Clear(Hand, to, bowed + quiver));

                for (int i = 1; i <= out_; i++)
                {
                    path[i] = Along(Hand, to, bowed + quiver, i / (float)Joints);
                }

                last = Math.Max(0, out_);
            }

            Angle = last > 1 ? (path[2] - Hand).ToRotation() : lift - Facing * 0.3f * wind;
            Reach = 40f;

            if (Waits)
            {
                if (++gnaw % BonewardenSabre.HoldTicks == 0)
                {
                    gnawing = true;
                    Array.Clear(Projectile.localNPCImmunity, 0, Projectile.localNPCImmunity.Length);
                }
            }
        }

        protected override bool Cuts => T >= Out + 0.06f && T < Back + 0.05f && last > 1;

        protected override bool Bites(NPC target) => !gnawing;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            for (int i = 1; i <= last; i++)
            {
                if (LineHits(targetHitbox, path[i - 1], path[i], 20f * Projectile.scale))
                {
                    return true;
                }
            }

            return false;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);

            if (gnawing)
            {
                modifiers.SourceDamage *= BonewardenSabre.HoldDamage / BonewardenSabre.LashDamage;
                modifiers.Knockback *= 0.2f;
            }
        }

        protected override void Struck(NPC target, NPC.HitInfo hit)
        {
            Vector2 at = target.Center;
            ShotFx.Shards(at, Bone, gnawing ? 2 : 6, 2.6f, 0.2f, 24, glowing: false);

            if (!gnawing)
            {
                ShotFx.Punch(at, 2f, 8);
            }
        }

        protected override void Effects()
        {
            int crack = (int)Math.Ceiling(Taut * Duration);

            if (ReachesTick(crack) && gnaw == 0 && last > 1 && Projectile.localAI[1] == 0f)
            {
                Projectile.localAI[1] = 1f;
                SoundEngine.PlaySound(SoundID.NPCHit2 with { Pitch = -0.25f, Volume = 0.8f }, Point);
                SoundEngine.PlaySound(SoundID.Item153 with { Pitch = -0.2f, Volume = 0.55f }, Point);
                ParticleBursts.Sparks(Point, Cord, 6, 3f, 16);
                ShotFx.Twinkle(Point, Color.White, 3, 10);
            }

            // the bones knock as they gnaw, and as they come home
            if (Waits && gnaw % 20 == 10)
            {
                SoundEngine.PlaySound(SoundID.NPCHit2 with { Pitch = 0.35f, Volume = 0.18f, PitchVariance = 0.2f }, Owner.Center);
            }

            if (Projectile.localAI[1] == 1f && T >= 0.92f)
            {
                Projectile.localAI[1] = 2f;
                SoundEngine.PlaySound(SoundID.NPCHit2 with { Pitch = 0.5f, Volume = 0.4f }, Owner.Center);
                ShotFx.Shards(Hand + Angle.ToRotationVector2() * 24f, Bone, 4, 1.6f, 0.2f, 20, glowing: false);
            }

            Lighting.AddLight(Point, Tint.ToVector3() * 0.3f);
        }

        protected override void DrawMove(Color light)
        {
            if (last < 2)
            {
                DrawSword(light);
                return;
            }

            // the cord of old blood
            ArtCells.Begin();

            for (int i = 1; i <= last; i++)
            {
                ArtCells.Line(path[i - 1], path[i], Cord);
            }

            ArtCells.End(Color.White, Color.Transparent);

            Texture2D texture = TextureAssets.Projectile[Type].Value;
            int height = texture.Height / 3;
            SpriteEffects flip = Facing > 0 ? SpriteEffects.None : SpriteEffects.FlipVertically;
            float walked = 0f, next = 20f;
            float whole = 0f;

            for (int i = 1; i <= last; i++)
            {
                whole += Vector2.Distance(path[i - 1], path[i]);
            }

            for (int i = 1; i <= last; i++)
            {
                Vector2 piece = path[i] - path[i - 1];
                float length = piece.Length();

                while (length > 0f && walked + length >= next && next < whole - 9f)
                {
                    Vector2 at = path[i - 1] + piece * ((next - walked) / length);
                    int frame = next > whole * 0.62f ? 1 : 0;
                    Bit(texture, frame, height, at, piece.ToRotation(), flip);
                    next += frame == 0 ? Spacing : Spacing - 2f;
                }

                walked += length;
            }

            Bit(texture, 2, height, path[last], (path[last] - path[last - 1]).ToRotation(), flip);
            DrawSword(light, hilt: true);
        }

        private void Bit(Texture2D texture, int frame, int height, Vector2 at, float turn, SpriteEffects flip)
        {
            Color light = Lighting.GetColor(at.ToTileCoordinates());
            Main.EntitySpriteDraw(texture, at - Main.screenPosition, new Rectangle(0, frame * height, texture.Width, height), light,
                turn, new Vector2(texture.Width / 2f, height / 2f), Projectile.scale, flip, 0);
        }
    }
}
