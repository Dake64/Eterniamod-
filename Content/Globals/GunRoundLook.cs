using System.IO;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Globals
{
    // D-065: a gun that keeps its ammo's effect (IOwnRound, ConvertsAmmo false) still fires its own
    // round's look. The ammo's bullet flies as vanilla made it (it seeks, it bursts, it melts) dressed
    // in the gun's round -- GunRound's Fly, Paint and Burst -- with the ammo's colour on top. Which
    // round a bullet wears is set where it is born (the owner's client) and synced, so every client
    // draws it; the bullet's numbers are never touched.
    public class GunRoundLook : GlobalProjectile
    {
        public override bool InstancePerEntity => true;

        // The bullets' and arrows' flight (aiStyle 1).
        public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) =>
            lateInstantiation && entity.aiStyle == ProjAIStyleID.Arrow;

        // The GunRound this bullet wears (-1: its own vanilla look), and whether it is the gun's heavy round.
        public int Round = -1;
        public bool Heavy;

        private int age;

        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            if (source is EntitySource_ItemUse_WithAmmo use && use.Item?.ModItem is IOwnRound gun &&
                !gun.ConvertsAmmo && ModContent.GetModProjectile(gun.Round) is GunRound)
            {
                Round = gun.Round;
                projectile.netUpdate = true;
            }
            else if (source is EntitySource_Parent { Entity: Projectile parent } && parent.type == projectile.type &&
                parent.TryGetGlobalProjectile(out GunRoundLook from) && from.Round >= 0)
            {
                // A copy of a dressed bullet (the Gunslinger's ricochet) is dressed the same.
                Round = from.Round;
                projectile.netUpdate = true;
            }
        }

        // The heavy round (the Scrap Pistol's fifth, an Archer's Perfect Shot), on the owner's client:
        // drawn bigger -- on a dressed bullet, or on a bow's own arrow (which flies vanilla's arrow AI).
        public static void MarkHeavy(Projectile projectile)
        {
            if (projectile.TryGetGlobalProjectile(out GunRoundLook look))
            {
                look.Heavy = true;
                projectile.netUpdate = true;
            }
        }

        private GunRound Look => Round >= 0 ? ModContent.GetModProjectile(Round) as GunRound : null;

        public override void PostAI(Projectile projectile)
        {
            GunRound look = Look;

            if (look == null)
            {
                return;
            }

            // Vanilla keeps no trail for a bullet: keep one here, a point an update.
            if (ProjectileID.Sets.TrailingMode[projectile.type] < 0)
            {
                for (int i = projectile.oldPos.Length - 1; i > 0; i--)
                {
                    projectile.oldPos[i] = projectile.oldPos[i - 1];
                }

                projectile.oldPos[0] = projectile.position;
            }

            look.Fly(projectile, age++, Heavy, AmmoColor(projectile.type));
        }

        public override bool PreDraw(Projectile projectile, ref Color lightColor)
        {
            GunRound look = Look;

            if (look == null)
            {
                return true;
            }

            look.Paint(projectile, age, Heavy, AmmoColor(projectile.type));
            return false;
        }

        public override void OnKill(Projectile projectile, int timeLeft)
        {
            Look?.Burst(projectile, Heavy, AmmoColor(projectile.type));
        }

        public override void SendExtraAI(Projectile projectile, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            bitWriter.WriteBit(Heavy);
            bitWriter.WriteBit(Round >= 0);

            if (Round >= 0)
            {
                binaryWriter.Write(Round);
            }
        }

        public override void ReceiveExtraAI(Projectile projectile, BitReader bitReader, BinaryReader binaryReader)
        {
            Heavy = bitReader.ReadBit();

            if (bitReader.ReadBit())
            {
                Round = binaryReader.ReadInt32();
            }
        }

        // The ammo's colour, the accent a dressed bullet or arrow carries. The musket ball, the wooden
        // arrow and any ammo not named here carry none: the round's own colours alone.
        public static Color AmmoColor(int type) => type switch
        {
            ProjectileID.MeteorShot => new Color(170, 90, 255),
            ProjectileID.SilverBullet => new Color(215, 225, 240),
            ProjectileID.CrystalBullet => new Color(255, 120, 220),
            ProjectileID.CursedBullet => new Color(170, 255, 60),
            ProjectileID.ChlorophyteBullet => new Color(90, 230, 90),
            ProjectileID.BulletHighVelocity => new Color(255, 248, 200),
            ProjectileID.IchorBullet => new Color(255, 210, 60),
            ProjectileID.VenomBullet => new Color(190, 90, 255),
            ProjectileID.PartyBullet => Main.DiscoColor,
            ProjectileID.NanoBullet => new Color(80, 220, 255),
            ProjectileID.ExplosiveBullet => new Color(255, 120, 40),
            ProjectileID.GoldenBullet => new Color(255, 200, 70),
            ProjectileID.MoonlordBullet => new Color(110, 255, 210),
            ProjectileID.FireArrow => new Color(255, 140, 40),
            ProjectileID.FrostburnArrow => new Color(120, 210, 255),
            ProjectileID.UnholyArrow => new Color(150, 80, 200),
            ProjectileID.JestersArrow => new Color(255, 230, 120),
            ProjectileID.HellfireArrow => new Color(255, 90, 30),
            ProjectileID.HolyArrow => new Color(255, 200, 240),
            ProjectileID.CursedArrow => new Color(170, 255, 60),
            ProjectileID.IchorArrow => new Color(255, 210, 60),
            ProjectileID.ChlorophyteArrow => new Color(90, 230, 90),
            ProjectileID.VenomArrow => new Color(190, 90, 255),
            ProjectileID.MoonlordArrow => new Color(110, 255, 210),
            ProjectileID.ShimmerArrow => new Color(230, 170, 255),
            ProjectileID.BoneArrowFromMerchant => new Color(225, 215, 190),
            _ => Color.Transparent,
        };
    }
}
