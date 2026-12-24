using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Globals
{
    // The weapons held by their own look (D-069): what vanilla must not do for them, in one place.
    //   * a held sword (IHeldSwing): its FINISHER swing is slower by the sword's FinisherTime (the
    //     combo's next swing is known on the swinging client: HeldSwingPlayer).
    //   * a held gun or staff (IHeldWeapon): vanilla does not draw it in use; while it is used its
    //     owner's client keeps one HeldWeapon projectile out, which draws it on every client.
    public class HeldWeaponGlobalItem : GlobalItem
    {
        public override bool AppliesToEntity(Item item, bool lateInstantiation) =>
            item.ModItem is IHeldSwing || item.ModItem is IHeldWeapon;

        public override void SetDefaults(Item item)
        {
            if (item.ModItem is IHeldWeapon)
            {
                item.noUseGraphic = true;
            }

            // A held sword strikes, draws and sounds through its HeldSwing, never by vanilla's hand.
            if (item.ModItem is IHeldSwing)
            {
                item.noMelee = true;
                item.noUseGraphic = true;
                item.UseSound = null;
            }
        }

        // A held sword's swing starts with its use, not its shot: queued here, spawned once the game
        // has set this use's length (HeldSwingPlayer.PostItemCheck). A right click is the sword's own
        // other use (the Sanguine Cleaver's charge), never a swing of the combo.
        public override void UseAnimation(Item item, Player player)
        {
            if (item.ModItem is IHeldSwing && player.whoAmI == Main.myPlayer && player.altFunctionUse != 2)
            {
                player.GetModPlayer<HeldSwingPlayer>().Queue();
            }
            else if (item.ModItem is IHeldMoves && player.whoAmI == Main.myPlayer)
            {
                player.GetModPlayer<HeldSwingPlayer>().Queue(right: true);    // its right click is a move too (D-077)
            }
        }

        public override float UseSpeedMultiplier(Item item, Player player)
        {
            if (item.ModItem is IHeldSwing swing && player.altFunctionUse != 2 && player.GetModPlayer<HeldSwingPlayer>().NextIsFinisher(item, swing))
            {
                return 1f / System.Math.Max(0.1f, swing.FinisherTime);
            }

            return 1f;
        }

        public override void HoldItem(Item item, Player player)
        {
            if (item.ModItem is not IHeldWeapon || player.whoAmI != Main.myPlayer || player.itemAnimation <= 0)
            {
                return;
            }

            if (player.ownedProjectileCounts[ModContent.ProjectileType<HeldWeapon>()] < 1)
            {
                HeldWeapon.Ensure(player, item);
            }
        }
    }
}
