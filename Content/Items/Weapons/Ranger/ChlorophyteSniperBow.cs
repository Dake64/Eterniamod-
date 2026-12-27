using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.BowMoves;
using Eternia.Content.Projectiles.Ranger.Bows;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Crafted from Chlorophyte. Its arrows nudge their aim toward nearby foes -- forgiving at
    // long range without becoming an auto-tracking weapon. THE ROOTS (D-077, 2026-12-24): every foe struck takes
    // one, and what strikes one runs down to the rest; the right click pulls them tight
    // (Projectiles.Ranger.BowMoves.RootMark).
    public class ChlorophyteSniperBow : ArcherBow
    {
        public override Vector2 HeldGrip => new Vector2(26f, 46f);
        public override Vector2 HeldMuzzle => new Vector2(34f, 46f);

        // Its own arrow (D-065); it keeps the arrow's effect: the ammo's arrow wears it.
        public override int Round => ModContent.ProjectileType<SniperArrow>();

        public const int RootTicks = 360;
        public const int RootDepth = 6;
        public const float RootReach = 560f;
        public const float RootShare = 0.25f;
        public const float SqueezeShare = 0.5f;
        public const int SqueezeTicks = 24;
        private const float LeanReach = 360f;

        protected override bool SecondUse(Player player) => StaffSpell.Count<RootMark>(player) > 0;

        public override void SetDefaults()
        {
            SetBowDefaults(58, 13, ItemRarityID.Lime, shootSpeed: 14f);
            Item.width = 54;
            Item.height = 80;
        }

        protected override bool Gesture(in StaffCast cast, int arrow)
        {
            if (!cast.Right)
            {
                return false;
            }

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                if (Main.projectile[i].active && Main.projectile[i].owner == cast.Player.whoAmI && Main.projectile[i].ModProjectile is RootMark { Quiet: true } root)
                {
                    root.Tighten();
                }
            }

            return true;
        }

        // Through one foe, so a line of them is rooted by one arrow.
        public override void OnArrowSpawn(Projectile arrow, Player player, bool perfect)
        {
            if (arrow.penetrate > 0)
            {
                arrow.penetrate++;
            }
        }

        // The foe it leans to: the nearest with no root of this archer's; if all have one, the nearest.
        private static NPC Lean(Projectile arrow)
        {
            System.Span<bool> rooted = stackalloc bool[Main.maxNPCs + 1];

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == arrow.owner && p.ModProjectile is RootMark && p.ai[0] > 0f && p.ai[0] <= Main.maxNPCs)
                {
                    rooted[(int)p.ai[0] - 1] = true;
                }
            }

            NPC bare = null, any = null;
            float bareAt = LeanReach, anyAt = LeanReach;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.CanBeChasedBy())
                {
                    continue;
                }

                float far = Vector2.Distance(npc.Center, arrow.Center);
                (any, anyAt) = far < anyAt ? (npc, far) : (any, anyAt);

                // (behind it is behind it)
                if (!rooted[i] && far < bareAt && Vector2.Dot(npc.Center - arrow.Center, arrow.velocity) > 0f)
                {
                    (bare, bareAt) = (npc, far);
                }
            }

            return bare ?? any;
        }

        public override void UpdateArrow(Projectile arrow, Player player)
        {
            NPC target = Lean(arrow);

            if (target == null)
            {
                return;
            }

            Vector2 toTarget = (target.Center - arrow.Center).SafeNormalize(Vector2.Zero);
            float speed = arrow.velocity.Length();

            // Gentle course correction (5% blend), so it corrects but does not home hard.
            arrow.velocity = Vector2.Lerp(
                arrow.velocity.SafeNormalize(Vector2.Zero), toTarget, 0.05f) * speed;
        }

        public override void OnArrowHit(
            Projectile arrow, NPC target, Player player,
            bool perfect, NPC.HitInfo hit, int damageDone)
        {
            if (player.whoAmI != Main.myPlayer)
            {
                return;
            }

            // down the roots to all the others near enough
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == player.whoAmI && p.ModProjectile is RootMark { Quiet: true } other && (int)p.ai[0] != target.whoAmI + 1 &&
                    Vector2.Distance(p.Center, target.Center) < RootReach)
                {
                    other.Share(arrow.damage);
                }
            }

            if (StuckSpell.In<RootMark>(player, target) is RootMark { Quiet: true } root)
            {
                root.Projectile.damage = arrow.damage;
                root.Feed(RootDepth);
            }
            else
            {
                StuckSpell.Stick<RootMark>(arrow, target);
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<JungleStinger>(1)
                .AddIngredient(ItemID.ChlorophyteShotbow, 1)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
