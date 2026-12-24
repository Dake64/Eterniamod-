using System;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Fighter;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Fighter
{
    // THE NIGHTFALL'S SHADOW FIGHTS TOO (D-077): the fighter's shadow stands on the far side of the foe
    // they are punching and throws every punch that landed again, a moment later and from behind. It goes
    // from foe to foe with them and fades when they stop.
    //
    // ai[0]: the foe; ai[1]: how many punches it has thrown (a client that sees it change plays one).
    // Only its owner's client throws them, as shadow punches (FistEffects.Echo, KindShadow): they build no
    // chain, a shadow casts no shadow.
    public class NightDouble : ModProjectile
    {
        public const int Frames = 4;            // two of guard, two of a punch (tools/weapons/Fists.js)

        private const int Lingers = 100;        // ticks it waits for another punch
        private const int Fades = 14;

        private static readonly Color Dusk = new Color(110, 84, 190);

        // Punches to repeat: the tick each is due, and its damage (its owner's client).
        private readonly uint[] due = new uint[6];
        private readonly int[] blow = new int[6];

        private float played = -1f;
        private int swinging;
        private int side;

        // The fighter's punch landed on a foe: the shadow goes there and will do it again.
        public static void Repeat(Player owner, NPC foe, int damage)
        {
            if (owner.whoAmI != Main.myPlayer || damage <= 0)
            {
                return;
            }

            int type = ModContent.ProjectileType<NightDouble>();
            NightDouble shadow = null;

            for (int i = 0; i < Main.maxProjectiles && shadow == null; i++)
            {
                Projectile other = Main.projectile[i];

                if (other.active && other.owner == owner.whoAmI && other.type == type)
                {
                    shadow = other.ModProjectile as NightDouble;
                }
            }

            if (shadow == null)
            {
                int made = Projectile.NewProjectile(owner.GetSource_FromThis(), foe.Center, Vector2.Zero, type, 0, 0f, owner.whoAmI, foe.whoAmI);

                if (made >= Main.maxProjectiles)
                {
                    return;
                }

                shadow = (NightDouble)Main.projectile[made].ModProjectile;
            }

            shadow.Take(foe, damage);
        }

        private void Take(NPC foe, int damage)
        {
            if ((int)Projectile.ai[0] != foe.whoAmI)
            {
                Projectile.ai[0] = foe.whoAmI;
                side = 0;
                Projectile.netUpdate = true;
            }

            Projectile.timeLeft = Lingers;

            for (int i = 0; i < due.Length; i++)
            {
                if (due[i] == 0)
                {
                    due[i] = Main.GameUpdateCount + NightfallGauntlets.ShadowDelay;
                    blow[i] = damage;
                    return;
                }
            }
        }

        public override void SetStaticDefaults() => Main.projFrames[Type] = Frames;

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 42;
            Projectile.timeLeft = Lingers;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
        }

        public override bool? CanDamage() => false;

        public override bool ShouldUpdatePosition() => false;

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];

            if (!owner.active || owner.dead || owner.HeldItem?.ModItem is not NightfallGauntlets)
            {
                Projectile.Kill();
                return;
            }

            int index = (int)Projectile.ai[0];
            NPC foe = index >= 0 && index < Main.maxNPCs && Main.npc[index].active ? Main.npc[index] : null;

            if (foe != null)
            {
                // across the foe from the fighter; it slips through it when they change sides
                int far = foe.Center.X >= owner.Center.X ? 1 : -1;
                Vector2 to = foe.Center + new Vector2(far * (foe.width * 0.5f + 34f), Math.Min(0f, foe.height * 0.5f - 24f));
                Projectile.Center = side == 0 ? to : Vector2.Lerp(Projectile.Center, to, 0.22f);

                if (side != far)
                {
                    side = far;
                    Appear();
                }

                Projectile.spriteDirection = -far;
            }
            else
            {
                Projectile.timeLeft = Math.Min(Projectile.timeLeft, Fades);
            }

            if (Projectile.owner == Main.myPlayer)
            {
                for (int i = 0; i < due.Length; i++)
                {
                    if (due[i] == 0 || Main.GameUpdateCount < due[i])
                    {
                        continue;
                    }

                    due[i] = 0;

                    if (foe != null)
                    {
                        Projectile.ai[1]++;
                        Projectile.netUpdate = true;
                        FistEffects.Echo(owner, Projectile.Center, foe.Center, FighterPunchProjectile.KindShadow, blow[i], 0.5f);
                    }
                }
            }

            if (played != Projectile.ai[1])
            {
                swinging = played < 0f ? 0 : 9;
                played = Projectile.ai[1];
            }

            swinging = Math.Max(0, swinging - 1);
            Projectile.frame = swinging > 5 ? 2 : swinging > 0 ? 3 : (int)(Main.GameUpdateCount / 14 % 2);

            if (!Main.dedServ && Main.rand.NextBool(3))
            {
                ParticleBursts.Puff(Projectile.Bottom + new Vector2(Main.rand.NextFloat(-10f, 10f), -4f), new Color(34, 24, 60), 1, 22);
            }
        }

        private void Appear()
        {
            SoundEngine.PlaySound(SoundID.Item8 with { Pitch = -0.6f, Volume = 0.35f }, Projectile.Center);
            ParticleBursts.Ring(Projectile.Center, Dusk, 26f, 6f, 14, 2);
            ParticleBursts.Puff(Projectile.Center, new Color(40, 28, 70), 5, 26);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Rectangle frame = texture.Frame(1, Frames, 0, Projectile.frame);
            float fade = Math.Min(1f, Projectile.timeLeft / (float)Fades) * 0.88f;
            SpriteEffects effects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 at = Projectile.Bottom + new Vector2(0f, 2f) - Main.screenPosition;
            Vector2 origin = new Vector2(frame.Width / 2f, frame.Height);

            // it is not quite still: two paler ones either side of it
            float sway = 2f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 5f);

            for (int i = -1; i <= 1; i += 2)
            {
                Main.EntitySpriteDraw(texture, at + new Vector2(i * (3f + sway), 0f), frame, new Color(Dusk.R, Dusk.G, Dusk.B, 0) * (0.35f * fade), 0f, origin, 1f, effects, 0);
            }

            Main.EntitySpriteDraw(texture, at, frame, Color.White * fade, 0f, origin, 1f, effects, 0);
            return false;
        }
    }
}
