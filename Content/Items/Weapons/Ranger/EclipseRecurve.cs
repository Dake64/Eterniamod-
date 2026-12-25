using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Eternia.Content.Globals;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Ranger.BowMoves;
using Eternia.Content.Projectiles.Ranger.Bows;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Dropped during a Solar Eclipse. SUN AND MOON (D-077, 2026-12-24): the left button looses suns, that burst
    // where they strike; the right one moons, that pass through foes and hit harder for each. Both gather
    // over the foe they strike, and the first of the other kind makes an eclipse of all that had
    // gathered (Projectiles.Ranger.BowMoves.SkyMark).
    public class EclipseRecurve : ArcherBow
    {
        public override Vector2 HeldGrip => new Vector2(26f, 36f);
        public override Vector2 HeldMuzzle => new Vector2(34f, 36f);

        // Its own arrow (D-065); it converts its ammo: its signature is its arrow.
        public override int Round => ModContent.ProjectileType<EclipseArrow>();

        public override bool ConvertsAmmo => true;

        public const int Most = 5;
        public const int MarkTicks = 300;
        public const float EclipseShare = 0.55f;
        public const float EclipseReach = 92f;
        public const int EclipseTicks = 34;
        public const float SunShare = 0.4f;
        public const float SunReach = 80f;
        public const int MoonPasses = 4;
        public const float PassBonus = 0.15f;

        public override bool SecondShoots => true;

        protected override bool SecondUse(Player player) => true;

        public override void SetDefaults()
        {
            SetBowDefaults(145, 13, ItemRarityID.Yellow, shootSpeed: 14f);
            Item.width = 60;
            Item.height = 72;
        }

        public static bool IsMoon(Projectile arrow) => arrow.TryGetGlobalProjectile(out ArcherBowGlobalProjectile shot) && shot.signatureShot;

        protected override bool Gesture(in StaffCast cast, int arrow)
        {
            Loose(cast, arrow, cast.From, cast.Velocity);
            return true;
        }

        public override void OnArrowSpawn(Projectile arrow, Player player, bool perfect)
        {
            if (player.altFunctionUse != 2 || !arrow.TryGetGlobalProjectile(out ArcherBowGlobalProjectile shot))
            {
                return;
            }

            shot.signatureShot = true;
            arrow.penetrate = arrow.penetrate > 0 ? arrow.penetrate + MoonPasses : arrow.penetrate;
            arrow.netUpdate = true;
        }

        public override void ModifyArrowHit(
            Projectile arrow, NPC target, Player player, ref NPC.HitModifiers modifiers)
        {
            int pierced = arrow.GetGlobalProjectile<ArcherBowGlobalProjectile>().pierceHits;
            // more for each foe already passed.
            modifiers.SourceDamage *= 1f + PassBonus * pierced;
        }

        public override void OnArrowHit(
            Projectile arrow, NPC target, Player player,
            bool perfect, NPC.HitInfo hit, int damageDone)
        {
            if (player.whoAmI != Main.myPlayer)
            {
                return;
            }

            bool moon = IsMoon(arrow);

            if (StuckSpell.In<SkyMark>(player, target) is SkyMark sky)
            {
                sky.Take(moon, arrow.damage);
            }
            else
            {
                StuckSpell.Stick<SkyMark>(arrow, target, 1f, moon ? 1f : 0f);
            }

            if (moon)
            {
                return;
            }

            // the sun bursts, on those round its foe
            int burst = System.Math.Max(1, (int)(damageDone * SunShare));
            ParticleBursts.Ring(target.Center, SkyMark.Sun[1], 6f, SunReach * 0.6f, 14, 2);

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (npc.CanBeChasedBy() && npc.whoAmI != target.whoAmI && Vector2.Distance(npc.Center, target.Center) < SunReach)
                {
                    npc.SimpleStrikeNPC(burst, 0, false, 0f, DamageClass.Ranged);
                }
            }
        }
    }
}
