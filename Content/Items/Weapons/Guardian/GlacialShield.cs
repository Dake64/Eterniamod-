using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

using Eternia.Content.Globals;
using Eternia.Content.NPCs;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Guardian.Moves;
using Eternia.Content.Projectiles.Guardian;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Items.Weapons.Guardian
{
    // Ice tier: the aura chills and slows the enemies it touches. Not subclass-locked. Also
    // seeded into underground chests (ShieldChestLoot) as a find.
    //
    // Signature -- FROST: foes hit are slowed and frostburnt, and every third pulse in a row
    // on the same foe FREEZES it in place (ShieldMarksNPC.Chill; bosses for a fraction).
    //
    // Gesture -- SLED (D-077): a long plate of ice with a turned-up prow. Thrown down and stood on, it
    // runs: it rams whoever is in the way and leaves the floor frozen behind it.
    public class GlacialShield : ShieldWeapon
    {
        public const int ChillTicks = 120;

        public override int AuraPulseInterval => 18;
        public override float AuraRadius => 162f;
        public override Color AuraColor => new Color(150, 210, 255);

        public override string SignatureName => "FROST";
        public override string SignatureText => $"slows and frostburns; every {ShieldMarksNPC.ChillToFreeze}rd pulse in a row on a foe freezes it";

        public override void SetDefaults()
        {
            Item.damage = 17;
            SetShieldDefaults(size: 40, knockback: 3f, value: Item.buyPrice(gold: 1), rarity: ItemRarityID.Blue);
        }

        public override void OnAuraHit(Player owner, NPC target)
        {
            // The slow is the mod's own chill (lesser foes move 40% less, bosses 15%, 2 s). Until
            // 2026-12-06 it was vanilla's Slow, a PLAYER debuff: an NPC has no slow of its own, so
            // it did nothing (NpcDebuffSourceSmokeTest).
            ElementalStatusGlobalNPC.Chill(target, deep: false, ChillTicks);
            target.AddBuff(BuffID.Frostburn, 120);

            var marks = target.GetGlobalNPC<ShieldMarksNPC>();
            marks.AddChill();

            if (marks.Chill < ShieldMarksNPC.ChillToFreeze)
            {
                return;
            }

            marks.ResetChill();

            target.GetGlobalNPC<StunnedNPC>().stunTimer =
                target.boss ? ShieldMarksNPC.BossFreezeTicks : ShieldMarksNPC.FreezeTicks;

            for (int i = 0; i < 12; i++)
            {
                Dust d = Dust.NewDustDirect(target.position, target.width, target.height, DustID.Ice);
                d.noGravity = true;
                d.velocity *= 0.4f;
            }
        }

        // ---- its gesture ------------------------------------------------------------------------

        public override string GestureName => "SLED";
        public override string GestureText => $"hold it to ride the shield: it rams for {RamDamage:0.#}x damage and leaves ice that chills whoever steps on it; no aura while you ride";

        public const float RamDamage = 1.8f;
        public const float IceDamage = 0.35f;
        public const float SledSpeed = 11.5f;
        public const int SledTicks = 70;
        public const int IceTicks = 200;

        public override int GestureRest => 200;
        public override bool NeedsFeet => true;

        public override bool StartMove(Player player, ShieldMovePlayer state, Vector2 aim)
        {
            ShieldMove.Spawn<ShieldSled>(player, Item, aim, RamDamage, SledTicks);
            Projectile.NewProjectile(player.GetSource_ItemUse(Item), player.Bottom, Vector2.Zero, Terraria.ModLoader.ModContent.ProjectileType<FrostPath>(),
                ShieldMove.Share(player, Item, IceDamage), 0f, player.whoAmI);
            return true;
        }

        // (a flake)
        public override string[] AuraMark => mark;

        private static readonly string[] mark =
        {
            "..#..",
            "#.#.#",
            ".#+#.",
            "#.#.#",
            "..#..",
        };

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaIceBlade", 1)
                .AddIngredient(ItemID.IceBlock, 50)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
