using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

using Eternia.Content.NPCs;

namespace Eternia.Content.Items.Weapons.Guardian
{
    // Hardmode boss tier (post-Plantera/Golem: Chlorophyte + Beetle Husks). Aura inflicts
    // Venom + Cursed Inferno. Not subclass-locked. Also a bonus drop from Plantera.
    //
    // Signature -- PLAGUE: every pulse adds a stack of Plague to the foe -- 4% more damage
    // taken from anyone per stack, five stacks (ShieldMarksNPC.Plague). The shield that
    // opens a boss for the whole party.
    public class PlaguebringerWall : ShieldWeapon
    {
        public override int AuraPulseInterval => 15;
        public override float AuraRadius => 144f;
        public override Color AuraColor => new Color(160, 230, 90);

        public override string SignatureName => "PLAGUE";
        public override string SignatureText => $"Venom and Cursed Inferno; every pulse stacks Plague, {ShieldMarksNPC.PlaguePerStack * 100:0}% more damage taken from anyone per stack, {ShieldMarksNPC.PlagueMaxStacks} at most";

        public override void SetDefaults()
        {
            Item.damage = 104;
            SetShieldDefaults(size: 42, knockback: 3.5f, value: Item.sellPrice(gold: 12), rarity: ItemRarityID.Cyan);
        }

        public override void OnAuraHit(Player owner, NPC target)
        {
            target.AddBuff(BuffID.Venom, 300);
            target.AddBuff(BuffID.CursedInferno, 240);
            target.GetGlobalNPC<ShieldMarksNPC>().AddPlague();
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.ChlorophyteBar, 14)
                .AddIngredient(ItemID.BeetleHusk, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
