using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

using Eternia.Content.Players;
using Eternia.Content.Projectiles.Guardian.Moves;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Items.Weapons.Guardian
{
    // Hardmode event tier (Solar Eclipse -> Broken Hero Sword). Aura coats foes in Ichor
    // (lowers their defense). Not subclass-locked. Also a bonus drop from Mothron.
    //
    // Signature -- ECLIPSE: at night the aura reaches a quarter further and every pulse hits
    // a fifth harder. The shield that fights best in the dark.
    //
    // Gesture -- SINK (D-077): the middle of it is not painted black, it is not there. Its bearer steps in
    // behind the shield and comes out on the far side of the foe.
    public class NightfallBarrier : ShieldWeapon
    {
        public override int AuraPulseInterval => 15;
        public override float AuraRadius => 166f;
        public override Color AuraColor => new Color(120, 90, 200);

        public override string SignatureName => "ECLIPSE";
        public override string SignatureText => "Ichor; at night the aura reaches 25% further and hits 20% harder";

        public const float NightRadiusMult = 1.25f;
        public const float NightDamageMult = 1.2f;

        public override void SetDefaults()
        {
            Item.damage = 48;
            SetShieldDefaults(size: 44, knockback: 3.5f, value: Item.sellPrice(gold: 8), rarity: ItemRarityID.Yellow);
        }

        public override float AuraRadiusMult(Player owner) => Main.dayTime ? 1f : NightRadiusMult;
        public override float PulseDamageMult(Player owner) => Main.dayTime ? 1f : NightDamageMult;

        public override void OnAuraHit(Player owner, NPC target)
        {
            target.AddBuff(BuffID.Ichor, 300);
        }

        // ---- its gesture ------------------------------------------------------------------------

        public override string GestureName => "SINK";
        public override string GestureText => $"step into its night and out behind the foe by the cursor, untouchable on the way, striking its back for {BackDamage:0.#}x damage";

        public const float BackDamage = 3f;
        public const int SinkTicks = 40;
        public const float SinkRange = 480f;
        public const float SinkCursor = 180f;

        public override int GestureRest => 270;
        public override bool NeedsFeet => true;

        public override bool StartMove(Player player, ShieldMovePlayer state, Vector2 aim)
        {
            if (NightSink.Way(player) is not (NPC foe, Vector2 place))
            {
                return false;
            }

            ShieldMove.Spawn<NightSink>(player, Item, foe.Center - player.MountedCenter, BackDamage, SinkTicks, place: place);
            return true;
        }

        // (a crescent)
        public override string[] AuraMark => mark;

        private static readonly string[] mark =
        {
            "..##..",
            ".##...",
            "##....",
            "##....",
            ".##..#",
            "..###.",
        };

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<HallowedBulwark>(1)
                .AddIngredient(ItemID.BrokenHeroSword, 1)
                .AddIngredient(ItemID.HallowedBar, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
