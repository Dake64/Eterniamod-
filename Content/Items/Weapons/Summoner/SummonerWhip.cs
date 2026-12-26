using System.Collections.Generic;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Promotion;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Summoner;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // Base for every Eternia whip. Whips are the Summoner's own weapon: they deal direct damage,
    // TAG foes (the pack piles onto whatever you strike) and are the Beast Tamer's taming tool.
    // Pre-Hardmode whips are open to any Summoner; most Hardmode ones are one subclass's. Its lash says
    // whose it is, and the whip itself says so and is not swung by another: until 2026-12-25 only the lash
    // knew, and it vanished from the hand of anyone else without a word.
    public abstract class SummonerWhip : ModItem
    {
        protected abstract int WhipProjectile { get; }

        // What it does besides (D-077, 2026-12-25), with the numbers the code uses (WhipGestures).
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            GunSignatures.AddLines(Mod, tooltips, WhipGestures.LeftOf(Name), WhipGestures.RightOf(Name));

            if (Subclass != null)
            {
                SubclassLockHelper.AddTooltip(Mod, tooltips, Subclass);
            }
        }

        // The one subclass it is for (null: any Summoner's), as its lash has it.
        public string Subclass =>
            (ModContent.GetModProjectile(WhipProjectile) as BaseEterniaWhipProjectile)?.Subclass;

        public override bool CanUseItem(Player player) => SubclassLockHelper.Allows(player, Subclass);

        protected void SetWhipDefaults(
            int damage, int useTime, int rare, float knockBack = 3f, float shootSpeed = 4.5f)
        {
            Item.width = 52;
            Item.height = 52;
            Item.damage = damage;
            Item.DamageType = DamageClass.SummonMeleeSpeed;
            Item.useTime = useTime;
            Item.useAnimation = useTime;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.knockBack = knockBack;
            Item.value = Item.sellPrice(silver: damage);
            Item.rare = rare;
            Item.UseSound = SoundID.Item152;
            Item.autoReuse = true;
            Item.shoot = WhipProjectile;
            Item.shootSpeed = shootSpeed;
        }
    }
}
