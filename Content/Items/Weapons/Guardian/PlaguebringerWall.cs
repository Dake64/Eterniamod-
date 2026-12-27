using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

using Eternia.Content.NPCs;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Guardian.Moves;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Items.Weapons.Guardian
{
    // Hardmode boss tier (post-Plantera/Golem: Chlorophyte + Beetle Husks). Aura inflicts
    // Venom + Cursed Inferno. Not subclass-locked. Also a bonus drop from Plantera.
    //
    // Signature -- PLAGUE: every pulse adds a stack of Plague to the foe -- 4% more damage
    // taken from anyone per stack, five stacks (ShieldMarksNPC.Plague). The shield that
    // opens a boss for the whole party.
    //
    // Gesture -- ROOTS (D-077): it is still alive, and it still knows how to grow. Driven into the ground
    // it comes up where the cursor is: a wall that will not let anyone past, and eats.
    public class PlaguebringerWall : ShieldWeapon
    {
        public override int AuraPulseInterval => 15;
        public override float AuraRadius => 173f;
        public override Color AuraColor => new Color(160, 230, 90);

        public override string SignatureName => "PLAGUE";
        public override string SignatureText => $"Venom and Cursed Inferno; every pulse stacks Plague, {ShieldMarksNPC.PlaguePerStack * 100:0}% more damage taken from anyone per stack, {ShieldMarksNPC.PlagueMaxStacks} at most";

        public override void SetDefaults()
        {
            Item.damage = 57;
            SetShieldDefaults(size: 44, knockback: 3.5f, value: Item.sellPrice(gold: 12), rarity: ItemRarityID.Cyan);
        }

        public override void OnAuraHit(Player owner, NPC target)
        {
            target.AddBuff(BuffID.Venom, 300);
            target.AddBuff(BuffID.CursedInferno, 240);
            target.GetGlobalNPC<ShieldMarksNPC>().AddPlague();
        }

        // ---- its gesture ------------------------------------------------------------------------

        public override string GestureName => "ROOTS";
        public override string GestureText => $"a living wall grows where the cursor is for {WallTicks / 60} seconds: lesser foes cannot pass it, small shots die in it, and whoever touches it is eaten for {WallDamage:0.#}x damage and takes the Plague";

        public const float WallDamage = 0.55f;
        public const int WallTicks = 360;
        public const int WallEvery = 24;
        public const float WallRange = 380f;
        public const int CallTicks = 28;

        public override int GestureRest => 540;

        public override bool StartMove(Player player, ShieldMovePlayer state, Vector2 aim)
        {
            if (RootCall.Ground(player) is not Vector2 place)
            {
                return false;
            }

            ShieldMove.Spawn<RootCall>(player, Item, aim, WallDamage, CallTicks, place: place);
            return true;
        }

        // (a leaf)
        public override string[] AuraMark => mark;

        private static readonly string[] mark =
        {
            "....##",
            "..####",
            ".##+#.",
            ".#+##.",
            ".###..",
            "#.....",
        };

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<MythrilBulwark>(1)
                .AddIngredient(ItemID.ChlorophytePartisan, 1)
                .AddIngredient(ItemID.BeetleHusk, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
