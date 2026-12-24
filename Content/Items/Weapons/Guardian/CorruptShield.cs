using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

using Eternia.Content.NPCs;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Guardian;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Items.Weapons.Guardian
{
    // Evil-biome tier. Not subclass-locked.
    // Obtention (2nd pass): NOT craftable -- a drop from the evil-biome boss (Brain of
    // Cthulhu / Eater of Worlds), see ShieldDropsGlobalNPC.
    //
    // Signature -- ROT: every pulse strips the foe's armour -- 4 armour penetration per
    // stack, five stacks -- for EVERY hit it takes, from anyone (ShieldMarksNPC.Rot). The
    // shield that softens a boss for the whole party.
    //
    // Gesture -- JAWS (D-077): it is not a shield with an eye, it is a mouth held by the back of its
    // head. Whoever strikes it from the front puts their hand in it.
    public class CorruptShield : ShieldWeapon
    {
        public override int AuraPulseInterval => 18;
        public override float AuraRadius => 151f;
        public override Color AuraColor => new Color(150, 90, 200);

        public override string SignatureName => "ROT";
        public override string SignatureText => $"every pulse strips {ShieldMarksNPC.RotPerStack} armour from the foe, {ShieldMarksNPC.RotMaxStacks} times over, for every hit it takes from anyone";

        public override void SetDefaults()
        {
            Item.damage = 15;
            SetShieldDefaults(size: 40, knockback: 3f, value: Item.buyPrice(silver: 80), rarity: ItemRarityID.Green);
        }

        public override void OnAuraHit(Player owner, NPC target)
        {
            target.GetGlobalNPC<ShieldMarksNPC>().AddRot();

            if (Main.rand.NextBool(3))
            {
                Dust d = Dust.NewDustDirect(target.position, target.width, target.height, DustID.Corruption);
                d.noGravity = true;
            }
        }

        // ---- its gesture ------------------------------------------------------------------------

        public override string GestureName => "JAWS";
        public override string GestureKey => "STRUCK FROM THE FRONT";
        public override string GestureText => $"whoever dealt the blow is caught in its jaws and chewed for {ChewTicks / 60f:0.#} seconds (a boss is only bitten); it opens again {JawRest / 60} seconds later";

        public const int ChewTicks = 110;
        public const int BossChewTicks = 40;
        public const int BiteEvery = 22;
        public const float BiteDamage = 0.8f;
        public const int JawRest = 360;
        public const float JawReach = 170f;

        public override bool RightClicks => false;

        public override void OnBlowTaken(Player player, ShieldMovePlayer state, Player.HurtInfo info)
        {
            NPC striker = ShieldMovePlayer.Striker(info);

            if (!state.Ready || striker == null || !striker.CanBeChasedBy() || !state.Before(striker.Center) ||
                Vector2.Distance(striker.Center, player.Center) > JawReach + striker.width / 2f)
            {
                return;
            }

            state.Rest(JawRest);
            Projectile.NewProjectile(player.GetSource_ItemUse(Item), striker.Center, Vector2.Zero, Terraria.ModLoader.ModContent.ProjectileType<JawTrap>(),
                ShieldMove.Share(player, Item, BiteDamage), 0f, player.whoAmI, striker.whoAmI, NPCs.GrippedNPC.Fits(striker) ? 1f : 0f);
        }

        // Its mouth: open while it is hungry, shut and chewing until it opens again.
        public override int HeldFrame(Player player)
        {
            if (player.GetModPlayer<ShieldMovePlayer>().Ready)
            {
                return Main.GameUpdateCount % 90 < 45 ? 0 : 1;
            }

            return Main.GameUpdateCount % 20 < 10 ? 2 : 3;
        }

        // (a tooth)
        public override string[] AuraMark => mark;

        private static readonly string[] mark =
        {
            "#####",
            ".###.",
            ".##..",
            "..#..",
        };
    }
}
