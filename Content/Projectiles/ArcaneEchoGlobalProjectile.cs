using System.IO;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.Projectiles
{
    // THE ECHO: while the Arcane Overload runs, every spell the Infinity Mage casts from its
    // ARSENAL is cast TWICE -- a copy of the same projectile, a third of the damage, a hair off
    // the line, a breath behind. It is the Overload ON THE ATTACK (the gates taught it: a power
    // state must show in numbers, on the body and on the attack, or it "does not feel" real),
    // with the projectile's own ai, so a bolt that was fire echoes as fire. Since 2026-09-26 only
    // the arsenal's spells (InfinityOverflow.IsArsenal: the Infinity weapons, vanilla's, any magic
    // weapon that is not another subclass's) -- an Elementalist's staff or a curse is never echoed.
    //
    // One echo per spell, not one per bolt of a spread (the owner's LastEchoTick), and never an
    // echo of an echo. Held beams (aiStyle 75: the Last Prism, the Charged Blaster) are left
    // alone -- a second held beam would fight the first for the hand. The owner's client spawns
    // it (OnSpawn only runs where NewProjectile ran) and the game syncs it like any projectile;
    // a remote copy never casts one of its own.
    public class ArcaneEchoGlobalProjectile : GlobalProjectile
    {
        public override bool InstancePerEntity => true;

        public bool IsEcho;

        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            if (IsEcho || projectile.owner != Main.myPlayer || projectile.owner < 0 || projectile.owner >= Main.maxPlayers)
            {
                return;
            }

            if (source is not EntitySource_ItemUse use || !InfinityOverflow.IsArsenal(use.Item))
            {
                return;
            }

            if (!projectile.friendly || projectile.hostile || projectile.minion || projectile.sentry
                || projectile.aiStyle == ProjAIStyleID.HeldProjectile
                || !projectile.DamageType.CountsAsClass(DamageClass.Magic))
            {
                return;
            }

            Player owner = Main.player[projectile.owner];
            var mage = owner.GetModPlayer<InfinityMagePlayer>();

            if (!mage.IsActiveInfinityMage() || !mage.Overloaded)
            {
                return;
            }

            // One echo per spell: a spread's bolts all spawn in the same tick.
            if (mage.LastEchoTick == Main.GameUpdateCount)
            {
                return;
            }

            mage.LastEchoTick = Main.GameUpdateCount;

            // The weapon may say what its echo carries (the Codex of the Infinite: all of it).
            float fraction = mage.EchoFraction();

            if (owner.HeldItem?.ModItem is Eternia.Content.Items.Weapons.Magic.InfinityWeapon weapon)
            {
                fraction = weapon.EchoFractionFor(owner, fraction);
            }

            int damage = System.Math.Max(1, (int)(projectile.damage * fraction));

            Vector2 velocity = projectile.velocity.RotatedBy(Main.rand.NextFloat(-0.12f, 0.12f)) * 0.92f;

            Projectile echo = Projectile.NewProjectileDirect(
                projectile.GetSource_FromThis("ArcaneEcho"),
                projectile.Center,
                velocity,
                projectile.type,
                damage,
                projectile.knockBack,
                projectile.owner,
                projectile.ai[0],
                projectile.ai[1],
                projectile.ai[2]);

            echo.GetGlobalProjectile<ArcaneEchoGlobalProjectile>().IsEcho = true;
            echo.netUpdate = true;

            for (int i = 0; i < 8; i++)
            {
                Dust d = Dust.NewDustPerfect(projectile.Center, DustID.BlueTorch, Main.rand.NextVector2Circular(2f, 2f), 0, InfinityOverflow.OverloadColor, 1.2f);
                d.noGravity = true;
            }
        }

        // The ghost's look travels with the projectile, so every screen tints it.
        public override void SendExtraAI(Projectile projectile, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            bitWriter.WriteBit(IsEcho);
        }

        public override void ReceiveExtraAI(Projectile projectile, BitReader bitReader, BinaryReader binaryReader)
        {
            IsEcho = bitReader.ReadBit();
        }

        // The echo is a ghost of the spell: drawn a little paler, trailing blue.
        public override void AI(Projectile projectile)
        {
            if (!IsEcho)
            {
                return;
            }

            if (Main.rand.NextBool(3))
            {
                Dust d = Dust.NewDustPerfect(projectile.Center, DustID.BlueTorch, -projectile.velocity * 0.1f, 0, InfinityOverflow.OverloadColor, 0.9f);
                d.noGravity = true;
            }
        }

        public override Color? GetAlpha(Projectile projectile, Color lightColor)
        {
            if (!IsEcho)
            {
                return null;
            }

            return Color.Lerp(lightColor, InfinityOverflow.OverloadColor, 0.5f) * 0.75f;
        }
    }
}
