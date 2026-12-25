using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Crafted from the five Hardmode elemental staves. FIVE SEALS (D-077, 2026-12-24): the book lies open at one of
    // its four pages, and casts that page's element; the right button turns the page. Each cast hangs a seal
    // over your head (Mage.GrimoireSeals), and the fifth spends the four: their ORDER decides what comes, six
    // ways. (Its circle and its sprite show the page: a frame a page.)
    //
    // It was the Grimoire of the FIVE Elements until the Elementalist kept one of four (2026-10-01); the class
    // keeps its name, so saves keep the book.
    public class GrimoireOfFiveElements : ElementalStaff
    {
        public override int Element => -1;

        public override int Signature => ElementalSignature.Fourfold;

        protected override bool HeldAsStaff => false; // a tome, held as drawn (D-060)

        // It lies open (D-078): the hand is under its back.
        public override Vector2 HeldGrip => new Vector2(Item.width * 0.4f, Item.height * 0.86f);

        // What the fifth cast is worth on one foe, in hits, by the order (GrimoireSeals). Those that want pages
        // turned give back the time it takes, and more.
        public const float ColossusShare = 1.6f;
        public const float CollisionShare = 2.4f;
        public const float MirrorShare = 3.8f;
        public const float HelixShare = 4.4f;       // over all its strikes
        public const float QuartersShare = 3.6f;    // over the four pillars
        public const float ScatterShare = 2.2f;     // over the four glyphs
        public const int HelixTicks = 60;
        public const int HelixHits = 6;
        public const int PillarGap = 8;
        public const float AwakenedShare = 1.3f;

        // Turning a page: this many times as quick as a cast, and free.
        public const float TurnSpeed = 2.4f;

        // Where the book lies open (-1: not opened yet), on its reader's client.
        private int page = -1;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;
        }

        public override int HeldFrame(Player player) => PageOf(player);

        public override Color HeldCircle(Player player) => player.whoAmI == Main.myPlayer ? ElementalAttunement.ColorOf(PageOf(player)) : base.HeldCircle(player);

        protected override int CastType => ModContent.ProjectileType<GrimoireGlyph>();

        private int PageOf(Player player)
        {
            var elementalist = player.GetModPlayer<ElementalistPlayer>();
            return page >= 0 ? page : elementalist.IsActiveElementalist() ? elementalist.Element : 0;
        }

        protected override int ResolveElement(Player player) => PageOf(player);

        protected override string ElementLine => "FOUR PAGES - each cast is the open page's element, whoever reads it";

        public override bool AltFunctionUse(Player player) => true;

        public override float UseSpeedMultiplier(Player player) => player.altFunctionUse == 2 ? TurnSpeed : 1f;

        public override void ModifyManaCost(Player player, ref float reduce, ref float mult)
        {
            if (player.altFunctionUse == 2)
            {
                mult = 0f;
            }
        }

        protected override bool Gesture(in StaffCast cast)
        {
            Player player = cast.Player;

            if (cast.Right)
            {
                page = (PageOf(player) + 1) % ElementalAttunement.Count;
                SoundEngine.PlaySound(SoundID.MenuTick, player.Center);
                CombatText.NewText(player.Hitbox, ElementalAttunement.ColorOf(page), ElementalAttunement.Names[page], dot: true);
                return true;
            }

            var seals = (StaffSpell.Find<GrimoireSeals>(player) ?? cast.Send<GrimoireSeals>(player.Center, Vector2.Zero))?.ModProjectile as GrimoireSeals;

            if (seals == null || GrimoireSeals.CountOf(seals.Code) < GrimoireSeals.Four)
            {
                cast.Send<GrimoireGlyph>(cast.Head(24f), cast.Velocity);
                seals?.Seal(cast.Element);
                return true;
            }

            Technique(cast, seals.Code);
            seals.Break();
            return true;
        }

        // The fifth cast: the four seals, by their order.
        private static void Technique(in StaffCast from, int code)
        {
            int kind = GrimoireSeals.KindOf(code);
            var cast = new StaffCast(from.Player, from.Source, from.From, from.Velocity, (int)(from.Damage * (from.Awakened ? AwakenedShare : 1f)), from.Knockback, GrimoireSeals.At(code, 0), from.Awakened);
            CombatText.NewText(from.Player.Hitbox, new Color(255, 236, 170), GrimoireSeals.Names[kind], dramatic: true);
            HeldWeapon.MarkBig(from.Player, from.Player.HeldItem);

            switch (kind)
            {
                case GrimoireSeals.Colossus:
                    cast.Send<SealColossus>(cast.Head(24f), cast.Aim * 9f, ColossusShare);
                    break;

                case GrimoireSeals.Collision:
                    cast.Send<SealCollision>(cast.Cursor(700f), Vector2.Zero, CollisionShare, code);
                    break;

                case GrimoireSeals.Mirror:
                    cast.Send<SealMirror>(cast.Player.MountedCenter, Vector2.Zero, MirrorShare, code);
                    break;

                case GrimoireSeals.Helix:
                    cast.Send<SealHelix>(cast.Player.MountedCenter, cast.Velocity, HelixShare / HelixHits, code);
                    break;

                default:
                    for (int i = 0; i < GrimoireSeals.Four; i++)
                    {
                        var one = new StaffCast(cast.Player, cast.Source, cast.From, cast.Velocity, cast.Damage, cast.Knockback, GrimoireSeals.At(code, i), cast.Awakened);

                        if (kind == GrimoireSeals.Quarters)
                        {
                            one.Send<SealPillar>(cast.Cursor(700f), Vector2.Zero, QuartersShare / GrimoireSeals.Four, i);
                        }
                        else
                        {
                            one.Send<GrimoireGlyph>(cast.Head(24f), cast.Velocity.RotatedBy(MathHelper.ToRadians(26f * (i - 1.5f))), ScatterShare / GrimoireSeals.Four, 1f);
                        }
                    }
                    break;
            }
        }

        // The six orders, for the tooltip.
        protected override string OrdersText =>
            $"AAAA {GrimoireSeals.Names[0]}, AABB {GrimoireSeals.Names[1]}, ABBA {GrimoireSeals.Names[2]}, ABAB {GrimoireSeals.Names[3]}, the four {GrimoireSeals.Names[4]}, any other {GrimoireSeals.Names[5]}";

        public override void SetDefaults()
        {
            SetElementalDefaults(95, 22, 14, ItemRarityID.Cyan);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 48;
            Item.height = 38;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<PhoenixStaff>(1)
                .AddIngredient<GlacialScepter>(1)
                .AddIngredient<StormOrb>(1)
                .AddIngredient<HurricaneStaff>(1)
                .AddIngredient<SeismicScepter>(1)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
