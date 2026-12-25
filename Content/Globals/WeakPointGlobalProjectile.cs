using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Globals
{
    // The bullets' side of the WEAK POINTS (2026-10-07, the Gunslinger pass), and the foes' shots:
    //   * a Gunslinger's gun shot is tagged where it spawns (its owner's client): its FAMILY, its
    //     blast (a shotgun's pellets share one), a calm pistol shot, a CALLED SHOT and its point;
    //   * when it hits, THE LINE DECIDES: its course is carried on through the foe and every open
    //     point it crosses counts (a rifle's from Plantera, the first otherwise); the bullet is a
    //     crit, and GunslingerPlayer does the verb;
    //   * a called shot bends to its point and counts as crossing it -- and so does a RICOCHET (the
    //     Ricochet node: once a second, a bullet that did a verb flies on to an open point nearby);
    //   * a foe's projectile remembers who shot it (where the AI runs): a foe whose shots are CUT
    //     loses them as they spawn, and a COUNTERSHOT takes the ones in flight;
    //   * a foe that shoots opens its attack points (Weak Point III's windows). The server and a
    //     single player know who shot; a client guesses it from where the projectile appears.
    public class WeakPointGlobalProjectile : GlobalProjectile
    {
        public override bool InstancePerEntity => true;

        // --- A Gunslinger's shot (the owner's client) ---
        public bool GunShot;
        public GunFamily Family;
        public int ShotId;
        public bool Calm;
        public bool Called;        // Dead Eye's: its verb is done in full
        public bool Homing;        // a called shot or a ricochet: it bends to a point and counts as crossing it
        public int HomingNpc = -1;
        public int HomingSpot = -1;

        // The points this hit crossed (decided in ModifyHitNPC, done in OnHitNPC).
        private readonly int[] crossed = new int[WeakPointRules.MaxSpots];
        private readonly int[] crossedWindow = new int[WeakPointRules.MaxSpots];
        private int crossedCount;

        // --- A foe's projectile ---
        public int ParentNpc = -1;
        private bool doomed;
        private bool seen;

        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            // A foe's shot (single player and the server): who shot it, cut if its shots are.
            if (projectile.hostile && source is EntitySource_Parent parent && parent.Entity is NPC shooter && shooter.active)
            {
                ParentNpc = shooter.whoAmI;
                var state = shooter.GetGlobalNPC<WeakPointGlobalNPC>();

                if (state.Cut > 0)
                {
                    doomed = true;
                }
                else
                {
                    state.OpenWindow();
                }

                return;
            }

            // A Gunslinger's gun shot.
            if (source is not EntitySource_ItemUse_WithAmmo use || use.Item == null || use.Item.useAmmo != AmmoID.Bullet ||
                projectile.owner < 0 || projectile.owner >= Main.maxPlayers || !projectile.friendly ||
                // (what a gun does besides its bullets -- a viper, a ghost, a wall of ice -- is no shot, and takes no call)
                projectile.ModProjectile is StaffSpell)
            {
                return;
            }

            Player player = Main.player[projectile.owner];
            var gunslinger = player.GetModPlayer<GunslingerPlayer>();

            if (!gunslinger.IsActiveGunslinger())
            {
                return;
            }

            GunShot = true;
            Family = FamilyOf(use.Item);
            ShotId = gunslinger.ShotId;
            Calm = gunslinger.ShotCalm && Family == GunFamily.Pistol;

            // The first bullet of the shot after the key is the called one.
            if (gunslinger.TakeCalledShot(out int npc, out int spot))
            {
                Called = true;
                Homing = true;
                HomingNpc = npc;
                HomingSpot = spot;
                projectile.netUpdate = true;
            }
        }

        // A gun's family: the Gunslinger's own guns say it; vanilla's by name and weight.
        public static GunFamily FamilyOf(Item item)
        {
            if (item.ModItem is GunnerGun gun)
            {
                return gun.Family;
            }

            bool shotgun = item.type == ItemID.Boomstick || item.type == ItemID.Shotgun || item.type == ItemID.TacticalShotgun ||
                item.type == ItemID.OnyxBlaster || item.type == ItemID.QuadBarrelShotgun;

            return WeakPointRules.Classify(item.useTime, shotgun);
        }

        public override bool PreAI(Projectile projectile)
        {
            // A cut shot never flies (the server tells the clients).
            if (doomed)
            {
                Vanish(projectile);
                return false;
            }

            // A client guesses who shot a foe's projectile from where it appeared, once.
            if (!seen)
            {
                seen = true;

                if (projectile.hostile && Main.netMode == NetmodeID.MultiplayerClient)
                {
                    OpenNearestWindow(projectile.Center - projectile.velocity);
                }
            }

            return true;
        }

        public override void AI(Projectile projectile)
        {
            if (!Homing || HomingNpc < 0 || HomingNpc >= Main.maxNPCs)
            {
                return;
            }

            NPC target = Main.npc[HomingNpc];
            WeakSpot[] spots = WeakPointProfiles.For(target);

            if (!target.active || HomingSpot >= spots.Length)
            {
                Homing = false;
                return;
            }

            // A called shot (or a ricochet) bends to its point, at its own speed.
            float speed = System.Math.Max(8f, projectile.velocity.Length());
            Vector2 want = (WeakPointProfiles.WorldPosition(target, spots[HomingSpot]) - projectile.Center).SafeNormalize(projectile.velocity.SafeNormalize(Vector2.UnitX)) * speed;
            projectile.velocity = Vector2.Lerp(projectile.velocity, want, WeakPointRules.CalledTurn).SafeNormalize(Vector2.UnitX) * speed;

            if (projectile.owner == Main.myPlayer && projectile.timeLeft % 6 == 0)
            {
                projectile.netUpdate = true;
            }
        }

        // --- THE LINE DECIDES ------------------------------------------------------------------

        public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers)
        {
            crossedCount = 0;

            if (!GunShot || projectile.owner != Main.myPlayer)
            {
                return;
            }

            Player player = Main.player[projectile.owner];
            var gunslinger = player.GetModPlayer<GunslingerPlayer>();
            WeakSpot[] spots = WeakPointProfiles.For(target);

            if (!gunslinger.IsActiveGunslinger() || spots.Length == 0)
            {
                return;
            }

            var state = target.GetGlobalNPC<WeakPointGlobalNPC>();
            int tier = MechanicTier.Current();

            // THE DEAD EYE SHOT: the called bullet hits five times as hard (six after the Moon Lord),
            // and the Marshal's and the covenant's on top.
            if (Called)
            {
                modifiers.SourceDamage *= WeakPointRules.CalledShotFor(tier) * (1f + gunslinger.AccCalledDamage);
            }

            // A called shot (or a ricochet) on its foe: its point, crossed or not.
            if (Homing && target.whoAmI == HomingNpc && HomingSpot < spots.Length &&
                state.Available(target, HomingSpot, spots[HomingSpot], player.Center, tier, out int calledWindow))
            {
                crossed[0] = HomingSpot;
                crossedWindow[0] = calledWindow;
                crossedCount = 1;
            }
            else
            {
                // The course, carried on through the foe: from where the bullet was a tick ago, past
                // the far side of the hitbox.
                Vector2 direction = projectile.velocity.SafeNormalize(Vector2.UnitX);
                Vector2 from = projectile.Center - projectile.velocity;
                Vector2 to = from + direction * (target.width + target.height + projectile.velocity.Length() * 2f + 16f);
                float radiusMult = gunslinger.SpotRadiusMult * (Calm ? WeakPointRules.CalmRadius : 1f);
                // A rifle's from Plantera; any gun's with Trick Shot.
                bool aligns = Family == GunFamily.Rifle && tier >= WeakPointRules.TierTwo || gunslinger.HasPassive("Trick Shot");
                float firstAlong = 2f;

                for (int i = 0; i < spots.Length && i < WeakPointRules.MaxSpots; i++)
                {
                    if (!state.Available(target, i, spots[i], player.Center, tier, out int window))
                    {
                        continue;
                    }

                    Vector2 at = WeakPointProfiles.WorldPosition(target, spots[i]);
                    float along = WeakPointRules.LineCrosses(from.X, from.Y, to.X, to.Y, at.X, at.Y, spots[i].Radius * radiusMult);

                    if (along < 0f)
                    {
                        continue;
                    }

                    if (aligns)
                    {
                        // A rifle's bullet does every point it lines up.
                        crossed[crossedCount] = i;
                        crossedWindow[crossedCount] = window;
                        crossedCount++;
                    }
                    else if (along < firstAlong)
                    {
                        // Anything else, the first point on its course.
                        firstAlong = along;
                        crossed[0] = i;
                        crossedWindow[0] = window;
                        crossedCount = 1;
                    }
                }
            }

            if (crossedCount > 0)
            {
                modifiers.SetCrit();
            }
        }

        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (crossedCount <= 0 || projectile.owner != Main.myPlayer)
            {
                return;
            }

            var gunslinger = Main.player[projectile.owner].GetModPlayer<GunslingerPlayer>();

            for (int i = 0; i < crossedCount; i++)
            {
                gunslinger.OnWeakPointHit(target, crossed[i], crossedWindow[i], Family, Called, ShotId, hit.SourceDamage,
                    projectile.GetGlobalProjectile<GunnerGunGlobalProjectile>().gunType);
            }

            crossedCount = 0;
            Called = false;

            if (target.whoAmI == HomingNpc)
            {
                Homing = false;
            }

            // Ricochet: once a second, the bullet flies on to the nearest open point on another foe.
            if (gunslinger.TryRicochet())
            {
                Ricochet(projectile, target);
            }
        }

        // A copy of the bullet leaves the struck foe for the nearest open point on another foe within
        // RicochetRange, bending to it like a called shot (but doing its verb at the bullet's own
        // strength). Hits are the owner's, so the copy is tagged right here.
        private void Ricochet(Projectile projectile, NPC from)
        {
            Player player = Main.player[projectile.owner];
            int tier = MechanicTier.Current();
            NPC best = null;
            int bestSpot = -1;
            float bestDistance = WeakPointRules.RicochetRange;

            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (npc.whoAmI == from.whoAmI)
                {
                    continue;
                }

                WeakSpot[] spots = WeakPointProfiles.For(npc);

                if (spots.Length == 0)
                {
                    continue;
                }

                var state = npc.GetGlobalNPC<WeakPointGlobalNPC>();

                for (int i = 0; i < spots.Length && i < WeakPointRules.MaxSpots; i++)
                {
                    if (!state.Available(npc, i, spots[i], player.Center, tier, out _))
                    {
                        continue;
                    }

                    float d = Vector2.Distance(from.Center, WeakPointProfiles.WorldPosition(npc, spots[i]));

                    if (d < bestDistance)
                    {
                        bestDistance = d;
                        best = npc;
                        bestSpot = i;
                    }
                }
            }

            if (best == null)
            {
                return;
            }

            WeakSpot spot = WeakPointProfiles.For(best)[bestSpot];
            Vector2 to = WeakPointProfiles.WorldPosition(best, spot);
            float speed = System.Math.Max(10f, projectile.velocity.Length());
            int p = Projectile.NewProjectile(projectile.GetSource_FromThis(), from.Center, (to - from.Center).SafeNormalize(Vector2.UnitX) * speed,
                projectile.type, projectile.damage, projectile.knockBack, projectile.owner);

            if (p < 0 || p >= Main.maxProjectiles)
            {
                return;
            }

            var copy = Main.projectile[p].GetGlobalProjectile<WeakPointGlobalProjectile>();
            copy.GunShot = true;
            copy.Family = Family;
            copy.ShotId = ShotId;
            copy.Homing = true;
            copy.HomingNpc = best.whoAmI;
            copy.HomingSpot = bestSpot;

            Particles.ParticleBursts.Sparks(from.Center, WeakPointGlobalNPC.ColorOf(spot.Verb), 6, 5f, 12);
        }

        // --- The foes' shots ----------------------------------------------------------------------

        // A COUNTERSHOT: what this foe has in flight vanishes (where the AI runs; the server tells
        // the clients).
        public static void CutInFlight(int npc)
        {
            foreach (Projectile projectile in Main.ActiveProjectiles)
            {
                if (projectile.hostile && projectile.GetGlobalProjectile<WeakPointGlobalProjectile>().ParentNpc == npc)
                {
                    Vanish(projectile);
                }
            }
        }

        // Gone without its death: a cut shot must not burst or spawn what it would have on a kill.
        private static void Vanish(Projectile projectile)
        {
            projectile.active = false;

            if (Main.netMode == NetmodeID.Server)
            {
                NetMessage.SendData(MessageID.KillProjectile, -1, -1, null, projectile.identity, projectile.owner);
            }
        }

        // A client's guess: the foe with an attack point nearest where the projectile appeared.
        private static void OpenNearestWindow(Vector2 at)
        {
            NPC best = null;
            float bestDistance = 72f;

            foreach (NPC npc in Main.ActiveNPCs)
            {
                Rectangle box = npc.Hitbox;
                box.Inflate(64, 64);

                if (!box.Contains(at.ToPoint()) || !HasWindow(npc))
                {
                    continue;
                }

                float d = Vector2.Distance(at, npc.Center) - System.Math.Max(npc.width, npc.height) * 0.5f;

                if (d < bestDistance)
                {
                    bestDistance = d;
                    best = npc;
                }
            }

            best?.GetGlobalNPC<WeakPointGlobalNPC>().OpenWindow();
        }

        private static bool HasWindow(NPC npc)
        {
            foreach (WeakSpot spot in WeakPointProfiles.For(npc))
            {
                if (spot.Window)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
