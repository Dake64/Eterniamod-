using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.Projectiles.Summoner;
using Eternia.Content.Projectiles.Summoner.SummonMoves;

namespace Eternia.Content.Players
{
    // Tracks whether any drone is deployed this frame, so one shared buff can keep a mixed drone
    // fleet flying. Set by each living drone's AI, read by DroneMinionBuff, reset every frame.
    public class DroneMinionPlayer : ModPlayer
    {
        // Is any out? LAST tick's answer: the engine updates a player's buffs (UpdateBuffs) right after ResetEffects and
        // BEFORE the creatures move and report, so a flag wiped in ResetEffects always read "none" there, and the buff
        // took itself off, and every summon with it, one tick after being called (2026-12-25).
        public bool DroneActive;

        private bool reported;

        // THE FLEET FLIES TOGETHER (D-077, 2026-12-25): each drone's place among its own kind.
        private readonly SummonRanks ranks = new();

        // Scout: the foe its light is on, this tick's. Every other drone's shot turns to it (DroneLaser).
        private int litFoe = -1;
        private uint litAt;

        // Omega: the warship your drones make up (SummonMoves.OmegaWarship says so itself every tick), and when it may be
        // called again.
        private Projectile ship;
        private uint shipSeen;
        private uint shipRest;
        private bool callingShip;

        public override void ResetEffects()
        {
            DroneActive = reported;
            reported = false;
            ranks.Turn();
        }

        // Called by every drone out, every tick; the answer is its rank among its own kind.
        public int Report(Projectile drone)
        {
            reported = true;
            return ranks.Report(drone);
        }

        public int CountOf(int type) => ranks.CountOf(type);

        public Projectile Member(int type, int rank) => ranks.Member(type, rank);

        public void Light(NPC foe)
        {
            litFoe = foe.whoAmI;
            litAt = Main.GameUpdateCount;
        }

        // The foe in the light, or null.
        public NPC Lit => litFoe >= 0 && Main.GameUpdateCount - litAt <= 3 && Main.npc[litFoe].CanBeChasedBy() ? Main.npc[litFoe] : null;

        public Projectile Ship
        {
            get => ship != null && ship.active && Main.GameUpdateCount - shipSeen <= 2 ? ship : null;
            set
            {
                ship = value;
                shipSeen = Main.GameUpdateCount;
            }
        }

        // Omega Drone Kit, right click: the ship is put together. (Vanilla's own right click of a kit marks the foe under
        // the cursor and launches nothing, so the item cannot do it itself.)
        public override void PostItemCheck()
        {
            if (Player.whoAmI != Main.myPlayer)
            {
                return;
            }

            bool called = Player.altFunctionUse == 2 && Player.itemAnimation > 0;
            bool now = called && !callingShip;
            callingShip = called;

            if (!now || Player.HeldItem?.ModItem is not OmegaDroneKit kit || Ship != null)
            {
                return;
            }

            int drones = OmegaWarship.Ready(Player);

            if (drones < OmegaDroneKit.ShipLeast || Main.GameUpdateCount < shipRest)
            {
                return;
            }

            shipRest = Main.GameUpdateCount + OmegaDroneKit.ShipRest;
            Projectile.NewProjectile(Player.GetSource_ItemUse(kit.Item), Player.MountedCenter + new Vector2(0f, -OmegaWarship.Height), Vector2.Zero,
                ModContent.ProjectileType<OmegaWarship>(), Player.GetWeaponDamage(kit.Item), kit.Item.knockBack * 2f, Player.whoAmI, drones);
        }
    }
}
