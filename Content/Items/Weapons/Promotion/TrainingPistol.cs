using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Eternia.Content.Globals;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.GunMoves;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Promotion
{
    // The promoted Gunslinger's revolver. THE DUEL (D-077, 2026-12-24): the right button calls a foe out, and a watch
    // plays (Projectiles.Ranger.GunMoves.Duel). When it shuts, draw: that shot hits six times as hard. Fire
    // too soon, or too late, and it was only a shot.
    public class TrainingPistol : SubclassLockedItem, IOwnRound, IHeldWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/GunslingerGuns.js.
        public Vector2 HeldGrip => new Vector2(13f, 23f);

        public Vector2 HeldMuzzle => new Vector2(60f, 9f);

        public float HeldRecoil => 0.3f;

        public float HeldKickback => 4.0f;

        // Its own round (D-065); it keeps the ammo's effect: the ammo's bullet wears it.
        public int Round => ModContent.ProjectileType<TrainingRound>();

        public bool ConvertsAmmo => false;

        public const float DuelReach = 130f;
        public const int BellLeast = 32;
        public const int BellMost = 78;
        public const int DrawWindow = 26;
        public const float DrawShare = 6f;
        public const int DuelRest = 90;

        private uint rested;
        private int fired;

        private static Duel DuelOf(Player player) => StaffSpell.Find<Duel>(player)?.ModProjectile as Duel;

        private static NPC Called(Player player) => StaffSpell.NearestTo(Main.MouseWorld, DuelReach, n => Collision.CanHit(player, n));

        // Its frames are its cylinder (D-078): it turns a chamber a shot; and in a duel the hammer is back.
        public int HeldFrame(Player player) => DuelOf(player) != null ? 3 : fired % 3;

        public bool HeldQuiet(Player player) => player.altFunctionUse == 2;

        public override void SetStaticDefaults() => ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;

        public override bool AltFunctionUse(Player player) => Main.GameUpdateCount >= rested && DuelOf(player) == null && Called(player) != null;

        public override bool CanUseItem(Player player)
        {
            Item.UseSound = player.altFunctionUse == 2 ? null : SoundID.Item11;
            return base.CanUseItem(player);
        }

        public override bool CanConsumeAmmo(Item ammo, Player player) => player.altFunctionUse != 2;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                if (Called(player) is NPC foe)
                {
                    new StaffCast(player, source, position, velocity, damage, knockback).Cast<Duel>(player.Top, Vector2.Zero, 1f, foe.whoAmI + 1f, Main.rand.Next(BellLeast, BellMost + 1));
                }

                return false;
            }

            fired++;
            bool drew = false;

            if (DuelOf(player) is Duel duel)
            {
                drew = duel.Fired();
                rested = Main.GameUpdateCount + DuelRest;
            }

            int p = Projectile.NewProjectile(source, position, velocity * (drew ? 1.5f : 1f), type, damage, knockback, player.whoAmI);

            if (drew && p < Main.maxProjectiles)
            {
                // (Dead Eye's called shot is a blow of its own: the draw does not go on top)
                if (!Main.projectile[p].GetGlobalProjectile<WeakPointGlobalProjectile>().Called)
                {
                    Main.projectile[p].damage = (int)(damage * DrawShare);
                }

                GunRoundLook.MarkHeavy(Main.projectile[p]);
            }

            return false;
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            GunSignatures.AddLines(Mod, tooltips, Name);
            base.ModifyTooltips(tooltips);
        }

        protected override string RequiredSubclass => "Gunslinger";

        // Its own revolver (tools/gen_items.ps1, drawn with the Gunslinger's guns). Until 2026-12-05
        // it borrowed the Ranger Soul, so the game never showed the TrainingPistol.png beside it.
        protected override string TexturePath =>
            "ETERNIA/Content/Items/Weapons/Promotion/TrainingPistol";

        public override void SetDefaults()
        {
            Item.width = 60;
            Item.height = 34;
            Item.damage = 38;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = 18;
            Item.useAnimation = 18;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2f;
            Item.value = Item.buyPrice(gold: 2);
            Item.rare = ItemRarityID.LightRed;
            Item.UseSound = SoundID.Item11;
            Item.useAmmo = AmmoID.Bullet;
            Item.shoot = ProjectileID.Bullet;
            Item.shootSpeed = 11f;
            Item.autoReuse = true;
        }
    }
}
