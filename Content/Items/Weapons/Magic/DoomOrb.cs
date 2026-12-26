using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Curses;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Something lives in it. DOOM (D-077, 2026-12-24): a cast lets the beast off its chain at the foe nearest where you
    // point -- three bites, harder the more Corruption you carry -- and the right click hauls it home with what
    // it has its teeth in (Projectiles.Curses.ChainedBeast). It was a homing orb that struck three times
    // (CurseOrb), 32 each: Chlorophyte opens it after the mechanical bosses, the Magical Harp's stage.
    public class DoomOrb : CurseWeapon
    {
        public override int EnergyCost => 12;
        public override int Signature => CurseSignatures.Doom;

        // Its bites a cast, how long the chain is, how long it waits by a foe with nothing to do, and what being
        // hauled home is worth to whoever is in the way, a share of the hit.
        public const int Bites = CurseSignatures.DoomStrikes;
        public const float Leash = 620f;
        public const int WaitTicks = 100;
        public const float HaulShare = 1.8f;
        private const float Search = 260f;

        protected override float SecondUsePace => 0.4f;

        private static ChainedBeast Beast(Player player) => StaffSpell.Find<ChainedBeast>(player)?.ModProjectile as ChainedBeast;

        // (the orb is empty while it is out)
        public override int HeldFrame(Player player) => Beast(player) != null ? 4 : (int)(Main.GameUpdateCount / 9 % 4);

        protected override bool SecondUse(Player player) => Beast(player) is { Loose: true, Fed: true };

        protected override bool Gesture(in StaffCast cast)
        {
            ChainedBeast beast = Beast(cast.Player);

            if (cast.Right)
            {
                beast?.Haul();
                return true;
            }

            Vector2 at = cast.Cursor(Leash);
            NPC foe = StaffSpell.NearestTo(at, Search);

            if (beast is not { Loose: true })
            {
                beast?.Projectile.Kill();
                beast = Curse<ChainedBeast>(cast, cast.Head(34f), cast.Velocity * 1.4f)?.ModProjectile as ChainedBeast;
            }

            beast?.Set(foe, at, cast.Damage);
            return true;
        }

        public override void SetDefaults()
        {
            SetCurseDefaults(32, 30, ItemRarityID.Yellow, 9f);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 56;
            Item.height = 56;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<EclipseStaff>(1)
                .AddIngredient(ItemID.ChlorophyteBar, 10)
                .AddIngredient(ItemID.SoulofNight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
