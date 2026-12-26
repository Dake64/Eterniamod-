using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Curses;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Items.Weapons.Magic
{
    // The Cursed Mage's ultimate weapon. Scales directly with the Corruption you carry, and in
    // hand the Cursed Burst's power is 15% stronger (it was the blast x1.5 until
    // 2026-10-01) -- the peak of the class's risk/reward. Crafted from the
    // Scepter of the End. NECROMANCY: what it kills rises as a wraith that hunts the nearest foe; and
    // (D-077, 2026-12-24) with enough Corruption on you the right click shuts a domain round you: inside it
    // nothing the book casts can miss (Projectiles.Curses.CurseDomain, SureCuts).
    // (119 -> 130: it sat at 0.6x the Lunar Flare, and the Scepter's sentence took it past it.)
    public class NecronomiconOfEternia : CurseWeapon
    {
        public override int EnergyCost => 18;
        public override int Signature => CurseSignatures.Necro;
        protected override bool HeldAsStaff => false; // a tome, held as drawn (D-060)
        public override float BurstMultiplier => 1.15f;

        // The domain: the Corruption it asks for, its price in Energy, how far it reaches, how long it holds and how
        // long the book rests after. Inside it, a cast cuts the foe nearest the cursor and two more, in shares
        // of the hit.
        public const int DomainCorruption = 100;
        public const int DomainEnergy = 40;
        public const float DomainReach = 430f;
        public const int DomainTicks = 420;
        public const int DomainRest = 1200;
        public const float SureShare = 1.6f;
        public const float OthersShare = 0.7f;
        private const int Others = 2;

        // When it can be opened again (its caster's own).
        private uint rests;

        // (its eyes open with the domain)
        public override int HeldFrame(Player player) => StaffSpell.Find<CurseDomain>(player) != null ? 4 : (int)(Main.GameUpdateCount / 8 % 4);

        protected override bool SecondUse(Player player)
        {
            var cursed = player.GetModPlayer<CursedMagePlayer>();
            return Main.GameUpdateCount >= rests && cursed.TotalCorruption >= DomainCorruption && cursed.CursedEnergy >= DomainEnergy && StaffSpell.Find<CurseDomain>(player) == null;
        }

        protected override bool Gesture(in StaffCast cast)
        {
            Projectile domain = StaffSpell.Find<CurseDomain>(cast.Player);

            if (cast.Right)
            {
                if (domain == null && cast.Player.GetModPlayer<CursedMagePlayer>().ConsumeEnergy(DomainEnergy))
                {
                    cast.Cast<CurseDomain>(cast.Player.MountedCenter, Vector2.Zero);
                    rests = Main.GameUpdateCount + DomainTicks + DomainRest;
                }

                return true;
            }

            if (domain == null)
            {
                return false;
            }

            NPC first = StaffSpell.NearestTo(Main.MouseWorld, DomainReach * 2f, npc => CurseDomain.Holds(domain, npc));

            if (first == null)
            {
                return false;
            }

            Curse<SureCuts>(cast, first.Center, Vector2.Zero, SureShare, first.whoAmI + 1f);
            int more = Others;

            for (int i = 0; i < Main.maxNPCs && more > 0; i++)
            {
                NPC npc = Main.npc[i];

                if (npc.whoAmI != first.whoAmI && npc.CanBeChasedBy() && CurseDomain.Holds(domain, npc))
                {
                    more--;
                    Curse<SureCuts>(cast, npc.Center, Vector2.Zero, OthersShare, npc.whoAmI + 1f);
                }
            }

            return true;
        }

        protected override float CorruptionDamageMultiplier(int corruption) =>
            1f + corruption * 0.004f; // +80% at 200

        public override void SetDefaults()
        {
            SetCurseDefaults(130, 20, ItemRarityID.Purple, 12f);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 48;
            Item.height = 56;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<BookOfCollapse>(1)
                .AddIngredient<ScepterOfTheEnd>(1)
                .AddIngredient(ItemID.LunarBar, 12)
                .AddIngredient(ItemID.FragmentNebula, 8)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
