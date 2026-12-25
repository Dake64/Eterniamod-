using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Curses;

namespace Eternia.Content.Items.Weapons.Magic
{
    // First curse weapon. Low damage, low cost, refunds a little Cursed Energy on hit --
    // it teaches you to keep casting without draining out. HEX (D-077, 2026-12-24): it drives black nails; each
    // stays in the foe and hexes it (your curse spells strike a hexed foe harder), and the right click
    // brings a hammer down, however far, that sinks them all (Projectiles.Curses.HexNail, HexHammer).
    public class InitiatesGrimoire : CurseWeapon
    {
        public override int EnergyCost => 3;
        protected override int RefundOnHit => 2;
        public override int Signature => CurseSignatures.Hex;
        protected override bool HeldAsStaff => false; // a tome, held as drawn (D-060)

        // Five nails in one foe, as many as its hexes; what each is worth to the hammer, a share of the hit; and
        // how many foes a hammer falls on at once.
        public const int MostNails = 5;
        public const int NailTicks = 480;
        public const float SinkShare = 0.55f;
        private const int MostHammers = 4;

        protected override float SecondUsePace => 0.7f;

        // (the nails left on its cover: one fewer for each in the foe that has the most)
        public override int HeldFrame(Player player) => System.Math.Min(MostNails, HexNail.MostIn(player));

        protected override bool SecondUse(Player player) => HexNail.MostIn(player) > 0;

        protected override bool Gesture(in StaffCast cast)
        {
            if (!cast.Right)
            {
                Curse<HexNail>(cast, cast.Head(20f), cast.Velocity);
                return true;
            }

            int hammers = 0;

            for (int i = 0; i < Main.maxNPCs && hammers < MostHammers; i++)
            {
                NPC npc = Main.npc[i];
                int nails = npc.active ? HexNail.CountIn(cast.Player, npc) : 0;

                if (nails > 0)
                {
                    hammers++;
                    cast.Cast<HexHammer>(npc.Center, Vector2.Zero, 1f, 0f, npc.whoAmI + 1f, nails);
                }
            }

            return true;
        }

        public override void SetDefaults()
        {
            SetCurseDefaults(10, 22, ItemRarityID.White);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 44;
            Item.height = 50;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Wood, 15)
                .AddIngredient(ItemID.Cobweb, 10)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}
