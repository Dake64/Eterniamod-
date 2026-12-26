using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Eternia.Content.Globals;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles;
using Eternia.Content.Projectiles.Guardian;
using Eternia.Content.Projectiles.Ranger.BowMoves;
using Eternia.Content.Projectiles.Ranger.Bows;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Forged from Hellstone. Every arrow sets its target On Fire!; a Perfect Shot (every arrow of
    // the Hawk's Eye) detonates in a fiery blast that burns the foes around its target for half
    // the hit. THE CURTAIN (D-077, 2026-12-24): an arrow in the ground stands a sheet of fire up there; an arrow of
    // yours that goes through it comes out alight, hits harder and bursts like a Perfect Shot
    // (Projectiles.Ranger.BowMoves.FireCurtain).
    public class MoltenLongbow : ArcherBow
    {
        public override Vector2 HeldGrip => new Vector2(26f, 38f);
        public override Vector2 HeldMuzzle => new Vector2(34f, 38f);

        // Its own arrow (D-065); it converts its ammo: its signature is its arrow.
        public override int Round => ModContent.ProjectileType<MoltenArrow>();

        public override bool ConvertsAmmo => true;

        public const int Curtains = 2;
        public const int CurtainTicks = 360;
        public const float CurtainTall = 120f;
        public const float CurtainShare = 0.25f;
        public const int CurtainEvery = 20;
        public const float AlightBonus = 0.35f;
        public const float BlastReach = 150f;

        public override void SetDefaults()
        {
            SetBowDefaults(24, 20, ItemRarityID.Orange, shootSpeed: 12f, knockBack: 3.5f);
            Item.width = 50;
            Item.height = 76;
        }

        public override void OnArrowGround(Projectile arrow, Player player, Vector2 velocity)
        {
            Vector2 at = arrow.Center - velocity.SafeNormalize(Vector2.UnitY) * 4f;

            if (ShieldGround.Floor(at.X, at.Y, 2, 10) is not float floor)
            {
                return;
            }

            // (one already there: it burns on)
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == player.whoAmI && p.ModProjectile is FireCurtain && Vector2.Distance(p.Center, new Vector2(at.X, floor)) < 60f)
                {
                    p.timeLeft = CurtainTicks;
                    p.netUpdate = true;
                    return;
                }
            }

            Projectile.NewProjectile(arrow.GetSource_FromThis(), new Vector2(at.X, floor), Vector2.Zero, ModContent.ProjectileType<FireCurtain>(),
                System.Math.Max(1, (int)(arrow.damage * CurtainShare + 0.5f)), 0f, arrow.owner);
        }

        public override void OnArrowHit(
            Projectile arrow, NPC target, Player player,
            bool perfect, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, 180);
            bool alight = arrow.TryGetGlobalProjectile(out ArcherBowGlobalProjectile shot) && shot.signatureShot;

            if (!perfect && !alight || player.whoAmI != Main.myPlayer)
            {
                return;
            }

            // Perfect, or through the fire: a blast around the target.
            int blast = System.Math.Max(1, damageDone / 2);

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.CanBeChasedBy() || npc.whoAmI == target.whoAmI || Vector2.Distance(target.Center, npc.Center) > BlastReach)
                {
                    continue;
                }

                npc.SimpleStrikeNPC(blast, 0, false, 0f, DamageClass.Ranged);
                npc.AddBuff(BuffID.OnFire, 180);
            }

            ParticleBursts.Ring(target.Center, new Color(255, 150, 50), 8f, 60f, 16, 3);

            // (a flash for the Perfect ones only: through the curtain every arrow bursts)
            if (perfect)
            {
                ParticleBursts.Flash(target.Center, new Color(255, 210, 110), 2, 5, 10);
            }

            ShotFx.Shards(target.Center, new Color(255, 170, 60), 14, 5f, 0.08f, 30);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaHunterBow", 1)
                .AddIngredient(ItemID.HellstoneBar, 10)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
