using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Projectiles;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Fire, start tier. Craftable. SNAP: ember dust that hangs in the air until the fingers snap; more puffs
    // hung, more goes off (Mage.EmberDust). Two casts to a blast, and it is worth both.
    public class EmberSpark : ElementalStaff
    {
        public override int Element => 0;

        public override int Signature => ElementalSignature.Cinders;

        // Awakened (the Elementalist's infusion): three puffs a cast.
        public override int AwakenedShots => ElementalSignature.AwakenedEmberShots;

        // THE SNAP (D-077, 2026-12-24): a cast throws a puff of ember dust that hangs in the air; the next
        // snaps the fingers and every puff goes up (Mage.EmberDust). The right button only throws dust, up to
        // MostDust puffs, so the snap finds more. Shares of the hit: a puff alone gives back its two casts;
        // each one more over the same foe, a little over its own.
        public const int MostDust = 4;
        public const int DustTicks = 420;
        public const float DustReach = 380f;
        public const float DustDrag = 0.84f;
        public const float BlastRadius = 58f;
        public const float FirstShare = 2f;
        public const float NextShare = 1.4f;

        public override bool AltFunctionUse(Player player) => StaffSpell.Count<EmberDust>(player) < MostDust;

        protected override bool Gesture(in StaffCast cast)
        {
            if (!cast.Right && StaffSpell.Find<EmberDust>(cast.Player) != null)
            {
                Vector2 hand = cast.Head();
                SoundEngine.PlaySound(SoundID.Item66 with { Volume = 0.4f, Pitch = 0.9f }, hand);
                ShotFx.Twinkle(hand, new Color(255, 236, 170), 5, 12);
                ParticleBursts.Sparks(hand, new Color(255, 190, 80), 8, 4f, 12);
                EmberDust.Snap(cast.Player);
                return true;
            }

            // (awakened, three puffs a cast)
            int puffs = cast.Awakened ? AwakenedShots : 1;
            Vector2 from = cast.Head(), to = cast.Cursor(DustReach) - from;

            for (int i = 0; i < puffs; i++)
            {
                Vector2 way = to.RotatedBy(MathHelper.ToRadians(16f * (i - (puffs - 1) / 2f)));
                cast.Send<EmberDust>(from, way * ((1f - DustDrag) / DustDrag), puffs > 1 ? AwakenedShotShare : 1f);
            }

            return true;
        }

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;
        }

        public override void SetDefaults()
        {
            SetElementalDefaults(12, 24, 6, ItemRarityID.White);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 44;
            Item.height = 44;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Torch, 15)
                .AddIngredient(ItemID.Wood, 10)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}
