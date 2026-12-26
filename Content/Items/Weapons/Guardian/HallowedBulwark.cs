using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

using Eternia.Content.Players;
using Eternia.Content.Projectiles.Guardian;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior;

namespace Eternia.Content.Items.Weapons.Guardian
{
    // Hardmode biome tier (Hallow, post-mech). Aura inflicts Cursed Inferno. Not
    // subclass-locked. Also a bonus drop from the mechanical bosses (ShieldDropsGlobalNPC).
    //
    // Signature -- RADIANCE: every pulse that lands fires a star at the FARTHEST foe within
    // twice the aura's reach, worth a pulse -- the shield that answers what keeps its distance.
    //
    // Gesture -- MIRROR (D-077): polished until it forgot it was metal. A shot that meets its face leaves
    // as light, toward the cursor.
    public class HallowedBulwark : ShieldWeapon
    {
        public override int AuraPulseInterval => 16;
        public override float AuraRadius => 162f;
        public override Color AuraColor => new Color(255, 200, 240);

        public override string SignatureName => "RADIANCE";
        public override string SignatureText => "Cursed Inferno; every pulse that lands fires a star at the farthest foe within twice the reach";

        public override void SetDefaults()
        {
            Item.damage = 41;
            SetShieldDefaults(size: 40, knockback: 3f, value: Item.sellPrice(gold: 6), rarity: ItemRarityID.Lime);
        }

        public override void OnAuraHit(Player owner, NPC target)
        {
            target.AddBuff(BuffID.CursedInferno, 240);
        }

        public override void OnAuraPulseResolved(Player owner, int landed)
        {
            if (landed <= 0)
            {
                return;
            }

            var foes = FoesInReach(owner, AuraRadius * 2f);

            if (foes.Count == 0)
            {
                return;
            }

            // Nearest first, so the last is the farthest.
            Throw(owner, ProjectileID.HallowStar, foes[foes.Count - 1].Center, 14f, PulseDamage(owner), 4f);
        }

        // ---- its gesture ------------------------------------------------------------------------

        public override string GestureName => "MIRROR";
        public override string GestureKey => "RAISED";
        public override string GestureText => $"a small shot that comes at you from the front leaves as a ray of light toward the cursor, for {RayDamage:0.#}x damage, one every {MirrorRest / 60f:0.#} seconds";

        public const float RayDamage = 1.6f;
        public const int MirrorRest = 30;
        public const float MirrorReach = 54f;

        public override bool RightClicks => false;

        public override void WhileRaised(Player player, ShieldMovePlayer state)
        {
            if (!state.Ready)
            {
                return;
            }

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile shot = Main.projectile[i];

                // small, in flight, before the shield and coming at it
                if (!ReturnedShot.CanTurn(shot) || !state.Before(shot.Center) || Vector2.Dot(shot.velocity, player.Center - shot.Center) <= 0f ||
                    Vector2.Distance(shot.Center, player.Center) > MirrorReach + shot.velocity.Length() * (1 + shot.extraUpdates))
                {
                    continue;
                }

                state.Rest(MirrorRest);
                MirrorRay.Send(player, Item, shot, ShieldMove.Share(player, Item, RayDamage));
                player.GetModPlayer<GuardianPlayer>().OnAuraPulseLanded(1);
                HeldWeapon.Brace(player);
                return;
            }
        }

        // The mirror is clear, or still full of the last light it turned.
        public override int HeldFrame(Player player)
        {
            var state = player.GetModPlayer<ShieldMovePlayer>();
            return state.Ready ? (Main.GameUpdateCount % 160 < 12 ? 1 : 0) : 2 + (int)(Main.GameUpdateCount / 6 % 2);
        }

        // (a star of light)
        public override string[] AuraMark => mark;

        private static readonly string[] mark =
        {
            "...#...",
            "...#...",
            "..#+#..",
            "##+#+##",
            "..#+#..",
            "...#...",
            "...#...",
        };

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<HolyShield>(1)
                .AddIngredient(ItemID.HallowedBar, 10)
                .AddIngredient(ItemID.SoulofLight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
