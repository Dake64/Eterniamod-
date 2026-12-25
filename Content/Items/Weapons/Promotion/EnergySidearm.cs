using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger;
using Eternia.Content.Projectiles.Ranger.Energy;
using Eternia.Content.Projectiles.Ranger.EnergyMoves;

namespace Eternia.Content.Items.Weapons.Promotion
{
    // The Energy Gunner's promotion weapon (D-051, step 5): a REAL energy gun now -- it fired plain
    // bullets and never heated. No ammo, an energy bolt, its heat by the 5-second rule (6.7 a
    // shot), and its signature: it pings the moment the heat reaches the Discharge, so the first
    // gun teaches the key.
    // IEnergyWeapon's other knobs keep their defaults.
    public class EnergySidearm : SubclassLockedItem, IEnergyWeapon, IHeldWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/EnergyGuns.js.
        public Vector2 HeldGrip => new Vector2(13f, 23f);

        public Vector2 HeldMuzzle => new Vector2(48f, 15f);

        public float HeldRecoil => 0.2f;

        public float HeldKickback => 3.0f;

        protected override string RequiredSubclass => "Energy Gunner";

        protected override string TexturePath =>
            "ETERNIA/Content/Items/Weapons/Promotion/EnergySidearm";

        public float HeatPerShot => 6.7f;

        public int BoltsPerShot => 1;

        public bool PingsWhenReady => true;

        // THE PING (D-077): the eighth shot sends the clip up. Let go, and shoot again when it comes back down to the
        // hand: on the beat, that shot hits twice as hard.
        public const int Clip = 8;
        public const int BeatTicks = 30;
        public const int BeatSlack = 6;
        public const float BeatShare = 2f;
        public const int BeatPierce = 3;

        private int fired;
        private uint pinged;
        private bool letGo;

        // Its frames are its clip (D-078): full, three quarters, half, the last two.
        public int HeldFrame(Player player) => fired * 4 / Clip;

        public override void HoldItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer && !player.controlUseItem)
            {
                letGo = true;
            }
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int since = pinged == 0 ? 0 : (int)(Main.GameUpdateCount - pinged);
            bool beat = letGo && since >= BeatTicks - BeatSlack && since <= BeatTicks + BeatSlack;
            int p = Projectile.NewProjectile(source, position, velocity * (beat ? 1.4f : 1f), type, (int)(damage * (beat ? BeatShare : 1f)), knockback, player.whoAmI);

            if (beat && p >= 0 && p < Main.maxProjectiles)
            {
                Main.projectile[p].penetrate = BeatPierce;
                Main.projectile[p].scale *= 1.5f;
                pinged = 0;
                (StaffSpell.Find<SpentClip>(player)?.ModProjectile as SpentClip)?.Catch();
                SoundEngine.PlaySound(SoundID.Item36 with { Volume = 0.5f, Pitch = 0.5f }, position);
            }

            if (++fired >= Clip)
            {
                fired = 0;
                pinged = Main.GameUpdateCount;
                letGo = false;
                Projectile.NewProjectile(source, position, Vector2.Zero, ModContent.ProjectileType<SpentClip>(), 0, 0f, player.whoAmI);
            }

            return false;
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            base.ModifyTooltips(tooltips);
            GunSignatures.AddLines(Mod, tooltips, EnergyGestures.LeftOf(Name), "");
        }

        public override void SetDefaults()
        {
            Item.width = 48;
            Item.height = 32;
            Item.damage = 32;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2f;
            Item.value = Item.buyPrice(gold: 2);
            Item.rare = ItemRarityID.LightRed;
            Item.UseSound = SoundID.Item91; // energy zap
            Item.useAmmo = AmmoID.None;     // reactor-powered, no ammo
            Item.shoot = ModContent.ProjectileType<SidearmBolt>(); // its own shot (D-065)
            Item.shootSpeed = 12f;
            Item.autoReuse = true;
        }
    }
}
