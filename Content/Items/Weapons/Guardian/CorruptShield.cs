using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

using Eternia.Content.NPCs;

namespace Eternia.Content.Items.Weapons.Guardian
{
    // Evil-biome tier. Not subclass-locked.
    // Obtention (2nd pass): NOT craftable -- a drop from the evil-biome boss (Brain of
    // Cthulhu / Eater of Worlds), see ShieldDropsGlobalNPC.
    //
    // Signature -- ROT: every pulse strips the foe's armour -- 4 armour penetration per
    // stack, five stacks -- for EVERY hit it takes, from anyone (ShieldMarksNPC.Rot). The
    // shield that softens a boss for the whole party.
    public class CorruptShield : ShieldWeapon
    {
        public override int AuraPulseInterval => 18;
        public override float AuraRadius => 126f;
        public override Color AuraColor => new Color(150, 90, 200);

        public override string SignatureName => "ROT";
        public override string SignatureText => $"every pulse strips {ShieldMarksNPC.RotPerStack} armour from the foe, {ShieldMarksNPC.RotMaxStacks} times over, for every hit it takes from anyone";

        public override void SetDefaults()
        {
            Item.damage = 27;
            SetShieldDefaults(size: 36, knockback: 3f, value: Item.buyPrice(silver: 80), rarity: ItemRarityID.Green);
        }

        public override void OnAuraHit(Player owner, NPC target)
        {
            target.GetGlobalNPC<ShieldMarksNPC>().AddRot();

            if (Main.rand.NextBool(3))
            {
                Dust d = Dust.NewDustDirect(target.position, target.width, target.height, DustID.Corruption);
                d.noGravity = true;
            }
        }
    }
}
