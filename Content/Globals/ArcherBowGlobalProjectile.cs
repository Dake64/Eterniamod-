using System.IO;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Globals
{
    // Carries which Archer bow fired an arrow and whether it was a Perfect Shot, then dispatches
    // the per-tick and on-hit behaviour back to that bow's virtuals. This is what lets each bow
    // keep its own identity in its own file instead of one giant switch.
    //
    // 2026-10-02 (the Archer pass): the bow and the Perfect Shot are read where the arrow is loosed
    // (OnSpawn runs inside NewProjectile, before the arrow is sent) and travel with it
    // (Send/ReceiveExtraAI), so every client runs the bow's flight -- the Wind Whisper's
    // acceleration, the Chlorophyte bow's course correction -- instead of the owner's alone. They
    // used to be set after the arrow was spawned, and only there. Arrows only: the global carried
    // data on every projectile in the world.
    public class ArcherBowGlobalProjectile : GlobalProjectile
    {
        public override bool InstancePerEntity => true;

        public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) => lateInstantiation && entity.arrow;

        public int bowType = -1;
        public bool perfectArrow;

        // A bow's own mark on an arrow -- the Celestial Horizon's star rain, the Eclipse Recurve's moon, the
        // Molten Longbow's arrow alight, the Hunter's Branch's still shot: set by the bow, read where it
        // acts, and sent with the arrow.
        public bool signatureShot;

        // How many enemies this arrow has already pierced (Eclipse Recurve ramps on it).
        public int pierceHits;

        // Updates since it was loosed, for a bow that counts them (the Hunter's Branch's straight stretch).
        public int age;

        private ArcherBow Bow =>
            bowType >= 0 ? ModContent.GetModItem(bowType) as ArcherBow : null;

        private Player Owner(Projectile projectile)
        {
            if (projectile.owner < 0 || projectile.owner >= Main.maxPlayers)
            {
                return null;
            }

            Player player = Main.player[projectile.owner];

            return player != null && player.active ? player : null;
        }

        // An arrow loosed by an Archer bow (ArcherBow.Shoot passes its own ammo source).
        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            if (source is not EntitySource_ItemUse_WithAmmo use || use.Item?.ModItem is not ArcherBow ||
                use.Player is not Player player)
            {
                return;
            }

            // (what a bow does besides its arrow is no arrow of it: BowSpell)
            if (projectile.ModProjectile is StaffSpell)
            {
                return;
            }

            var archer = player.GetModPlayer<ArcherPlayer>();

            bowType = use.Item.type;
            perfectArrow = archer.ShotIsPerfect || archer.ShotIsLegendary;
        }

        public override void SendExtraAI(Projectile projectile, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write(bowType);
            bitWriter.WriteBit(perfectArrow);
            bitWriter.WriteBit(signatureShot);
        }

        public override void ReceiveExtraAI(Projectile projectile, BitReader bitReader, BinaryReader binaryReader)
        {
            bowType = binaryReader.ReadInt32();
            perfectArrow = bitReader.ReadBit();
            signatureShot = bitReader.ReadBit();
        }

        public override void AI(Projectile projectile)
        {
            ArcherBow bow = Bow;

            if (bow == null)
            {
                return;
            }

            Player player = Owner(projectile);

            if (player != null)
            {
                bow.UpdateArrow(projectile, player);
            }
        }

        // The arrow met the ground: its bow may have something to do there (the owner's; it dies as always).
        public override bool OnTileCollide(Projectile projectile, Vector2 oldVelocity)
        {
            ArcherBow bow = Bow;
            Player player = Owner(projectile);

            if (bow != null && player != null && projectile.owner == Main.myPlayer)
            {
                bow.OnArrowGround(projectile, player, oldVelocity);
            }

            return true;
        }

        public override void ModifyHitNPC(
            Projectile projectile, NPC target, ref NPC.HitModifiers modifiers)
        {
            ArcherBow bow = Bow;
            Player player = Owner(projectile);

            if (bow != null && player != null)
            {
                bow.ModifyArrowHit(projectile, target, player, ref modifiers);
            }
        }

        public override void OnHitNPC(
            Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            ArcherBow bow = Bow;
            Player player = Owner(projectile);

            if (bow != null && player != null)
            {
                bow.OnArrowHit(projectile, target, player, perfectArrow, hit, damageDone);
            }

            pierceHits++;
        }
    }
}
