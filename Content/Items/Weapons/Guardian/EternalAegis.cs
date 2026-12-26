using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

using Eternia.Content.Players;
using Eternia.Content.Projectiles.Guardian;
using Eternia.Content.Projectiles.Guardian.Moves;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Items.Weapons.Guardian
{
    // The Escudero's exclusive endgame shield (Eternia capstone). Largest, fastest,
    // strongest aura, with the deepest secondary package: Shadowflame + Ichor + a
    // meaningful ally regen. Not subclass-locked.
    //
    // Signature -- AEGIS: the Retaliation returns everything absorbed one time MORE (doubled
    // becomes tripled; with the keystone, four times) and reaches twice as far. The shield
    // the Bastion was made for.
    //
    // Gesture -- FOUR PETALS (D-077): each of its quarters is one of the Pillars, asleep. A blow wakes one;
    // with the four awake they leave the shield and stand before its bearer, a wall that ends as a dawn.
    public class EternalAegis : ShieldWeapon
    {
        public override int AuraPulseInterval => 14;
        public override float AuraRadius => 210f;   // 13 tiles: with Rampart, the Adamant Covenant, every radius node of the branch (+125%) and the Moon Lord tier, 40 tiles (owner: "al final... 40 bloques de radio")
        public override Color AuraColor => new Color(235, 180, 120);

        public override string SignatureName => "AEGIS";
        public override string SignatureText => "Shadowflame and Ichor; the Retaliation returns everything absorbed one time more and reaches twice as far";

        public const float ReturnMultBonus = 1f;
        public const float RetaliationRadiusMult = 2f;

        public override void SetDefaults()
        {
            Item.damage = 86;
            SetShieldDefaults(size: 48, knockback: 4f, value: Item.sellPrice(gold: 30), rarity: ItemRarityID.Purple);
        }

        public override void HoldItem(Player player)
        {
            base.HoldItem(player);
            var guardian = player.GetModPlayer<GuardianPlayer>();
            guardian.AccReturnMultBonus += ReturnMultBonus;
            guardian.AccRetaliationRadiusMult *= RetaliationRadiusMult;
        }

        public override void OnAuraHit(Player owner, NPC target)
        {
            target.AddBuff(BuffID.ShadowFlame, 240);
            target.AddBuff(BuffID.Ichor, 300);
        }

        public override void OnAuraPulse(Player owner)
        {
            if (!Main.rand.NextBool(2))
            {
                return;
            }

            const float healRange = 260f;

            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player ally = Main.player[i];

                if (!ally.active || ally.dead || ally.statLife >= ally.statLifeMax2)
                {
                    continue;
                }

                if (i != owner.whoAmI && (ally.team == 0 || ally.team != owner.team))
                {
                    continue;
                }

                if (Vector2.Distance(owner.Center, ally.Center) > healRange)
                {
                    continue;
                }

                ally.statLife += 4;
                ally.HealEffect(4);
            }
        }

        // ---- its gesture ------------------------------------------------------------------------

        public override string GestureName => "FOUR PETALS";
        public override string GestureText => $"each blow the raised shield takes lights a quarter; with the four, they stand before you {WallTicks / 60f:0.#} seconds, no shot or foe passes them, and burst for {BurstDamage:0.#}x damage (again to burst them early)";

        public const int Quarters = 4;
        public const float BurstDamage = 8f;
        public const float BurstRadius = 250f;
        public const int WallTicks = 180;
        public const int RiseTicks = 26;

        public override int GestureRest => 60;

        public override bool Recall(Player player) => AegisWall.Of(player) is Projectile wall && AegisWall.Burst(wall);

        public override void OnBlowTaken(Player player, ShieldMovePlayer state, Player.HurtInfo info)
        {
            if (AegisWall.Of(player) == null)
            {
                state.Store(this, Quarters);
            }
        }

        public override bool StartMove(Player player, ShieldMovePlayer state, Vector2 aim)
        {
            if (state.Stored(this) < Quarters)
            {
                return false;
            }

            state.Spend(this);
            ShieldMove.Spawn<AegisRise>(player, Item, aim, BurstDamage, RiseTicks);
            return true;
        }

        // Its quarters: the ones that are awake.
        public override int HeldFrame(Player player) => player.GetModPlayer<ShieldMovePlayer>().Stored(this);

        // (a petal)
        public override string[] AuraMark => mark;

        private static readonly string[] mark =
        {
            "...#...",
            "..###..",
            ".##+##.",
            ".#+++#.",
            ".##+##.",
            "..###..",
            "...#...",
        };

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<PlaguebringerWall>(1)
                .AddIngredient<LuminiteBarrier>(1)
                .AddIngredient(ItemID.FragmentSolar, 4)
                .AddIngredient(ItemID.FragmentVortex, 4)
                .AddIngredient(ItemID.FragmentNebula, 4)
                .AddIngredient(ItemID.FragmentStardust, 4)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
