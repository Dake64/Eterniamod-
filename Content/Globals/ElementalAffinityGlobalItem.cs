using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.Globals
{
    // The Elementalist's element, item side: Wind makes the Elementalist's magic projectiles fly
    // faster (Lightning did too, until it went on 2026-10-01). Mana cost, cast speed, damage,
    // regeneration and defense are handled in ElementalistPlayer; on-hit effects in
    // ElementalAffinityGlobalProjectile.
    public class ElementalAffinityGlobalItem : GlobalItem
    {
        public override void ModifyShootStats(
            Item item,
            Player player,
            ref Vector2 position,
            ref Vector2 velocity,
            ref int type,
            ref int damage,
            ref float knockback)
        {
            var ele = player.GetModPlayer<ElementalistPlayer>();

            if (!ele.IsActiveElementalist() ||
                !item.DamageType.CountsAsClass(DamageClass.Magic))
            {
                return;
            }

            // Wind: faster projectiles. Tempest Winds makes them faster still.
            if (ele.Element == ElementalAttunement.Wind)
            {
                velocity *= ele.HasElementNode("Tempest Winds")
                    ? ElementalAttunement.TempestWindsVelocity
                    : ElementalAttunement.WindVelocity;
            }
        }
    }
}
