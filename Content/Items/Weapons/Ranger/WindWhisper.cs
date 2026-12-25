using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Eternia.Content.Projectiles.Ranger.Bows;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Found in Sky Island chests (see ArcherChestLoot). THE WIND LISTENS (D-077, 2026-12-24): while the button is
    // down every arrow in the air flies to your cursor, round it and back through it, faster and faster;
    // let go and they fly straight on. Each strikes a foe once, passes two, and the faster it goes
    // the harder it hits.
    public class WindWhisper : ArcherBow
    {
        public override Vector2 HeldGrip => new Vector2(24f, 32f);
        public override Vector2 HeldMuzzle => new Vector2(32f, 32f);

        // Its own arrow (D-065); it keeps the arrow's effect: the ammo's arrow wears it.
        public override int Round => ModContent.ProjectileType<WhisperArrow>();

        public const int Passes = 2;
        public const float TopSpeed = 24f;
        public const float SpeedBonus = 0.25f;
        public const float Turn = 0.13f;
        public const int AloftTicks = 240;

        public override void SetDefaults()
        {
            SetBowDefaults(9, 20, ItemRarityID.Green, shootSpeed: 12f);
            Item.width = 50;
            Item.height = 64;
        }

        public override void OnArrowSpawn(Projectile arrow, Player player, bool perfect)
        {
            if (arrow.penetrate != -1)
            {
                arrow.penetrate += Passes;
            }

            // each foe once, however many times it comes round
            arrow.usesLocalNPCImmunity = true;
            arrow.localNPCHitCooldown = -1;
            arrow.timeLeft = System.Math.Min(arrow.timeLeft, AloftTicks * (arrow.extraUpdates + 1));
        }

        // The archer's client steers and tells the rest; between two messages the arrow just flies.
        public override void UpdateArrow(Projectile arrow, Player player)
        {
            if (arrow.velocity.Length() < TopSpeed)
            {
                arrow.velocity *= 1.02f;
            }

            if (player.whoAmI != Main.myPlayer || !player.controlUseItem || player.HeldItem.type != Type)
            {
                return;
            }

            arrow.ai[0] = 0f;                               // (the wind holds it up)
            float wanted = (Main.MouseWorld - arrow.Center).ToRotation(), now = arrow.velocity.ToRotation();
            arrow.velocity = arrow.velocity.RotatedBy(MathHelper.Clamp(MathHelper.WrapAngle(wanted - now), -Turn, Turn));

            if (arrow.timeLeft % 6 == 0)
            {
                arrow.netUpdate = true;
            }
        }

        public override void ModifyArrowHit(
            Projectile arrow, NPC target, Player player, ref NPC.HitModifiers modifiers)
        {
            modifiers.SourceDamage *= 1f + SpeedBonus * MathHelper.Clamp((arrow.velocity.Length() - 12f) / (TopSpeed - 12f), 0f, 1f);
        }
    }
}
