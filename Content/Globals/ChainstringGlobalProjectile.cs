using System.IO;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

using Eternia.Content.Particles;
using Eternia.Content.Players;

namespace Eternia.Content.Globals
{
    // The Chainstring's answered shot (D-070, 2026-12-18): a ranged shot a weapon looses while the
    // Chainstring is armed (ChainstringPlayer) deals 50% more damage, and an ARROW or a BULLET pierces
    // every foe, hitting each once. Rockets, flames and energy shots keep how they end (many explode
    // where they first hit): they only take the 50%.
    //
    // It is decided where the shot is loosed (OnSpawn runs only there, the shooter's own client) and
    // travels with it to every client (Send/ReceiveExtraAI), so every screen sees the violet trail.
    // The hits are the owner's.
    public class ChainstringGlobalProjectile : GlobalProjectile
    {
        public override bool InstancePerEntity => true;

        // Friendly ranged shots only: the global carries no data for any other projectile.
        public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) =>
            lateInstantiation && entity.friendly && entity.DamageType.CountsAsClass(DamageClass.Ranged);

        private bool answered;

        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            // Only a shot a weapon looses: not a split, a sentry's or a minion's.
            if (source is not EntitySource_ItemUse use || projectile.owner != Main.myPlayer ||
                projectile.damage <= 0 || projectile.minion || projectile.sentry)
            {
                return;
            }

            var chainstring = Main.player[projectile.owner].GetModPlayer<ChainstringPlayer>();

            if (!chainstring.Armed)
            {
                return;
            }

            answered = true;
            chainstring.Loose(projectile.Center);

            bool arrowOrBullet = use.Item != null && (use.Item.useAmmo == AmmoID.Arrow || use.Item.useAmmo == AmmoID.Bullet);

            if (arrowOrBullet && projectile.penetrate > 0)
            {
                projectile.penetrate = -1;
                projectile.usesLocalNPCImmunity = true;
                projectile.localNPCHitCooldown = -1; // each foe once
            }
        }

        public override void SendExtraAI(Projectile projectile, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            bitWriter.WriteBit(answered);
        }

        public override void ReceiveExtraAI(Projectile projectile, BitReader bitReader, BinaryReader binaryReader)
        {
            answered = bitReader.ReadBit();
        }

        public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (answered)
            {
                modifiers.SourceDamage *= 1f + ChainstringPlayer.AnswerBonus;
            }
        }

        // The violet trail, on every client.
        public override void PostAI(Projectile projectile)
        {
            if (!answered || Main.dedServ)
            {
                return;
            }

            if (projectile.timeLeft % 2 == 0)
            {
                ParticleBursts.Motes(projectile.Center, ChainstringPlayer.Violet, 1, 2f, 18);
            }

            Lighting.AddLight(projectile.Center, ChainstringPlayer.Violet.ToVector3() * 0.4f);
        }

        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (answered && !Main.dedServ)
            {
                ParticleBursts.Sparks(target.Center, ChainstringPlayer.Violet, 6, 4f, 16);
            }
        }
    }
}
