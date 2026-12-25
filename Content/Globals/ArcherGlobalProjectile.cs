using System.IO;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Globals
{
    // A promoted Archer's arrows: the SNIPER's distance (10 tiles nothing, 50 or more +40%;
    // Marksman half again), Volley's bite into a foe at full health, the PREY's share (ArcherHunt;
    // Hunter's Mark more, Exposed Prey through its armour) -- and the PERFECT SHOT, every arrow
    // loosed inside the Hawk's Eye: it pierces (Piercing Shot), punches through armour (True
    // Flight more), trails gold and BENDS TOWARD THE PREY (Keen Talons harder); a Legendary Shot
    // (the keystone) pierces everything.
    //
    // The Perfect Shot is decided where the arrow is loosed (OnSpawn runs only there) and travels
    // with it to every client (Send/ReceiveExtraAI), so every screen sees the gold -- until
    // 2026-10-02 only the archer saw it. The hits and the bending are the owner's.
    public class ArcherGlobalProjectile : GlobalProjectile
    {
        public override bool InstancePerEntity => true;

        // Arrows only: the global carries no data for any other projectile.
        public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) => lateInstantiation && entity.arrow;

        private bool perfect;
        private bool legendary;
        private bool shaped;

        private static ArcherPlayer OwnerArcher(Projectile projectile)
        {
            if (!projectile.arrow ||
                projectile.owner < 0 || projectile.owner >= Main.maxPlayers)
            {
                return null;
            }

            Player player = Main.player[projectile.owner];

            if (player == null || !player.active)
            {
                return null;
            }

            var archer = player.GetModPlayer<ArcherPlayer>();

            return archer.IsActiveArcher() ? archer : null;
        }

        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            ArcherPlayer archer = OwnerArcher(projectile);

            // Only an arrow a bow looses (its own shot, or the Phantasm's held draw): the Perfect
            // tag holds the whole Hawk's Eye, and an arrow from anything else -- a sentry, a trap --
            // is not the archer's.
            if (archer == null || source is not EntitySource_ItemUse use || use.Item?.useAmmo != AmmoID.Arrow)
            {
                return;
            }

            legendary = archer.ShotIsLegendary;
            perfect = archer.ShotIsPerfect && !legendary;

            if (!perfect && !legendary)
            {
                return;
            }

            Player player = Main.player[projectile.owner];
            var stats = player.GetModPlayer<EterniaStatsPlayer>();
            var soul = player.GetModPlayer<EterniaPlayer>();

            if (legendary)
            {
                projectile.penetrate = -1; // pierces everything
                projectile.ArmorPenetration += ArcherHunt.LegendaryArmorPen;
            }
            else
            {
                // True Flight: Perfect Shots ignore more defense.
                projectile.ArmorPenetration += stats.HasActivePassive(soul.ActiveSoul, "True Flight")
                    ? ArcherHunt.TrueFlightArmorPen
                    : ArcherHunt.PerfectArmorPen;

                // Piercing Shot: Perfect Shots punch through foes.
                if (stats.HasActivePassive(soul.ActiveSoul, "Piercing Shot") && projectile.penetrate > 0)
                {
                    projectile.penetrate += ArcherHunt.PiercingShotPierce;
                }
            }

            Shape(projectile);
        }

        // The Perfect Shot's look: bigger, the Legendary bigger still.
        private void Shape(Projectile projectile)
        {
            shaped = true;
            projectile.scale *= legendary ? ArcherHunt.LegendaryScale : ArcherHunt.PerfectScale;
        }

        // The Perfect Shot travels: 0 a plain arrow, 1 perfect, 2 legendary.
        public override void SendExtraAI(Projectile projectile, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write((byte)(legendary ? 2 : perfect ? 1 : 0));
        }

        public override void ReceiveExtraAI(Projectile projectile, BitReader bitReader, BinaryReader binaryReader)
        {
            byte state = binaryReader.ReadByte();
            legendary = state == 2;
            perfect = state == 1;
        }

        public override void PostAI(Projectile projectile)
        {
            if (!perfect && !legendary)
            {
                return;
            }

            // A copy that arrived by the net never ran Shape: its size is the look, set once.
            if (!shaped)
            {
                Shape(projectile);
            }

            // The golden trail, on every client.
            if (Main.rand.NextBool(legendary ? 1 : 2))
            {
                int d = Dust.NewDust(
                    projectile.position, projectile.width, projectile.height,
                    DustID.GoldFlame, 0f, 0f, 100, default, legendary ? 1.4f : 1f);

                Main.dust[d].noGravity = true;
            }

            Lighting.AddLight(projectile.Center, ArcherHunt.EyeColor.ToVector3() * (legendary ? 0.6f : 0.35f));

            // The Hawk's Eye: the arrow bends toward the prey -- the owner's, synced.
            // (what goes its own way -- a falcon, a dragon, BowSpell -- is not bent)
            if (projectile.owner == Main.myPlayer && projectile.ModProjectile is not StaffSpell)
            {
                Seek(projectile);
            }
        }

        private static void Seek(Projectile projectile)
        {
            ArcherPlayer archer = OwnerArcher(projectile);
            NPC prey = archer?.PreyNpc;

            if (prey == null || projectile.velocity.LengthSquared() < 1f)
            {
                return;
            }

            // Keen Talons: they bend twice as hard, from farther.
            bool keen = archer.HasPassive("Keen Talons");
            float range = keen ? ArcherHunt.KeenTalonsSeekRange : ArcherHunt.EyeSeekRange;
            float turn = keen ? ArcherHunt.EyeSeekTurn * ArcherHunt.KeenTalonsTurn : ArcherHunt.EyeSeekTurn;

            if (Vector2.Distance(projectile.Center, prey.Center) > range)
            {
                return;
            }

            float speed = projectile.velocity.Length();
            Vector2 wanted = Vector2.Normalize(prey.Center - projectile.Center) * speed;
            projectile.velocity = Vector2.Lerp(projectile.velocity, wanted, turn);

            if (projectile.timeLeft % 15 == 0)
            {
                projectile.netUpdate = true;
            }
        }

        public override void ModifyHitNPC(
            Projectile projectile, NPC target, ref NPC.HitModifiers modifiers)
        {
            ArcherPlayer archer = OwnerArcher(projectile);

            if (archer == null)
            {
                return;
            }

            Player player = Main.player[projectile.owner];
            var stats = player.GetModPlayer<EterniaStatsPlayer>();
            var soul = player.GetModPlayer<EterniaPlayer>();

            // The sniper: 10 tiles away nothing, 50 or more +40% (Marksman: half again).
            float tiles = Vector2.Distance(player.Center, target.Center) / 16f;
            float bonus = ArcherHunt.DistanceBonusAt(tiles, stats.HasActivePassive(soul.ActiveSoul, "Marksman"));

            // Volley: more to a foe still at full health.
            if (stats.HasActivePassive(soul.ActiveSoul, "Volley") &&
                target.life >= target.lifeMax)
            {
                bonus += ArcherHunt.VolleyBonus;
            }

            // THE PREY: your arrows hit it harder (Hunter's Mark more, through AccPreyBonus) --
            // and through its armour with Exposed Prey.
            if (target.whoAmI == archer.Prey)
            {
                bonus += ArcherHunt.PreyBonus + archer.AccPreyBonus;

                if (stats.HasActivePassive(soul.ActiveSoul, "Exposed Prey"))
                {
                    modifiers.ArmorPenetration += ArcherHunt.ExposedPreyArmorPen;
                }
            }

            if (bonus > 0f)
            {
                modifiers.SourceDamage *= 1f + bonus;
            }
        }

        public override void OnHitNPC(
            Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (!legendary)
            {
                return;
            }

            // Legendary Shot: golden burst on impact.
            for (int i = 0; i < 20; i++)
            {
                int d = Dust.NewDust(
                    target.position, target.width, target.height,
                    DustID.GoldFlame, 0f, 0f, 100, default, 1.5f);

                Main.dust[d].noGravity = true;
            }
        }
    }
}
