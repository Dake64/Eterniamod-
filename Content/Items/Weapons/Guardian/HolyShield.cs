using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

using Eternia.Content.Players;
using Eternia.Content.Projectiles.Guardian.Moves;
using Eternia.Content.Projectiles.Guardian;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Items.Weapons.Guardian
{
    // Final pre-Hardmode tier: a blessed aura. Not subclass-locked.
    //
    // Signature -- SANCTUARY: once per pulse the wielder and every ally inside the aura are
    // lightly healed and IRONSKINNED (+8 defense) -- the shield that makes a wall for the
    // whole party to stand behind.
    //
    // Gesture -- PLANT (D-077): a tower shield with a foot. It stands on its own and the light it holds
    // stands with it, over whoever is inside -- and its bearer has both hands free.
    public class HolyShield : ShieldWeapon
    {
        public override int AuraPulseInterval => 16;
        public override float AuraRadius => 187f;
        public override Color AuraColor => new Color(250, 235, 150);

        public override string SignatureName => "SANCTUARY";
        public override string SignatureText => "you and every ally inside the aura are lightly healed and Ironskinned";

        public override void SetDefaults()
        {
            Item.damage = 24;
            SetShieldDefaults(size: 44, knockback: 3f, value: Item.buyPrice(gold: 2), rarity: ItemRarityID.Orange);
        }

        public override void OnAuraPulse(Player owner)
        {
            float reach = AuraRadius * owner.GetModPlayer<Players.GuardianPlayer>().AuraRadiusMultiplier() + 48f;
            bool heal = Main.rand.NextBool(2);

            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player ally = Main.player[i];

                if (!ally.active || ally.dead)
                {
                    continue;
                }

                // Owner always benefits; other players only if on the same team.
                if (i != owner.whoAmI && (ally.team == 0 || ally.team != owner.team))
                {
                    continue;
                }

                if (Vector2.Distance(owner.Center, ally.Center) > reach)
                {
                    continue;
                }

                ally.AddBuff(BuffID.Ironskin, 120, quiet: true);

                if (heal && ally.statLife < ally.statLifeMax2)
                {
                    ally.statLife += 1;
                    ally.HealEffect(1);
                }
            }
        }

        // ---- its gesture ------------------------------------------------------------------------

        public override string GestureName => "PLANT";
        public override string GestureText => $"it stands in the ground {DomeTicks / 60} seconds under a dome of light that breaks small shots, guards you and your team and burns foes, while you fight with something else; again to take it back";

        public const int DomeTicks = 480;
        public const float DomeDamage = 0.6f;
        public const int DomeEvery = 30;
        public const float DomeRadius = 150f;
        public const int PlantTicks = 24;

        public override int GestureRest => 900;
        public override bool NeedsFeet => true;

        public override bool Recall(Player player) => HolyDome.Of(player) is Projectile dome && HolyDome.Close(dome);

        public override bool StartMove(Player player, ShieldMovePlayer state, Vector2 aim)
        {
            ShieldMove.Spawn<ShieldPlant>(player, Item, aim, DomeDamage, PlantTicks);
            return true;
        }

        // (a sun)
        public override string[] AuraMark => mark;

        private static readonly string[] mark =
        {
            "...#...",
            ".#...#.",
            "..###..",
            "#.###.#",
            "..###..",
            ".#...#.",
            "...#...",
        };

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<IronShield>(1)
                .AddRecipeGroup("EterniaChestSpear", 1)
                .AddRecipeGroup("EterniaGold", 6)
                .AddIngredient(ItemID.FallenStar, 10)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
