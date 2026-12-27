using System;

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;

namespace Eternia.Content.Players
{
    // WHAT A CLASS'S WINGS DO (D-096, 2026-12-27; the owner: "mete tambien alas de accesorios"). The numbers of the flight are a
    // vanilla pair's of the same stage (EterniaWings); what makes them the class's own is here, by how far along they are (1
    // early Hardmode, 2 after Plantera, 3 the Fourfold Wings, which do all four):
    //
    //   Slam    the Warrior dives with Down held, and the ground breaks where it lands
    //   Drink   the Mage's flight, once spent, goes on drinking mana
    //   Aim     the Ranger hangs in the air with Down held as well as Jump, and aims better from it
    //   Flock   the Summoner is carried: every slot of its army is more time in the air
    //
    // How it flies is worked out on every client, as the game's own flight is (the controls are synced); what it strikes and what
    // it costs, only on the wearer's.
    public class ClassWingPlayer : ModPlayer
    {
        public const float DiveSpeed = 16f;
        public const float SlamAt = 12f;                  // slower than this it is only a landing
        public const int SlamRest = 60;
        public const int DrinkCost = 1;                   // mana a tick
        public const float FlockTicks = 9f;               // a slot

        public static int SlamDamage(int step) => step switch { 1 => 45, 2 => 95, _ => 170 };
        public static float SlamReach(int step) => step switch { 1 => 7f, 2 => 9f, _ => 11f };       // in tiles
        public static int DrinkTicks(int step) => step == 1 ? 60 : 120;
        public static float AimCrit(int step) => step == 1 ? 6f : 10f;
        public static int FlockMost(int step) => step == 1 ? 45 : 75;

        public int Slam, Drink, Aim, Flock;

        // The pair on the Winged Terraspark Boots it last wore, on its own client: when it changes, the others are told.
        public int Joined;

        private int rest, drunk;
        private float falling, fell;                      // its fall a tick ago, and two: the last one is cut short by the ground

        public bool Airborne => Player.velocity.Y != 0f;

        public override void ResetEffects() => Slam = Drink = Aim = Flock = 0;

        public override void PostUpdateEquips()
        {
            if (Aim > 0 && Airborne)
            {
                Player.GetCritChance(DamageClass.Ranged) += AimCrit(Aim);
            }

            if (Flock > 0)
            {
                Player.wingTimeMax += (int)Math.Min(FlockMost(Flock), Player.slotsMinions * FlockTicks);
            }

            if (!Airborne)
            {
                drunk = 0;
            }

            // the last of the flight is held open a tick at a time, and paid
            if (Drink > 0 && Airborne && Player.controlJump && Player.wingTime <= 1f && drunk < DrinkTicks(Drink) && Player.statMana >= DrinkCost && !Player.mount.Active)
            {
                Player.wingTime = 2f;

                if (Player.whoAmI == Main.myPlayer)
                {
                    Player.statMana -= DrinkCost;
                    Player.manaRegenDelay = Math.Max(Player.manaRegenDelay, 40f);
                }

                if (++drunk % 5 == 0)
                {
                    ParticleBursts.Motes(Player.Center + new Vector2(-Player.direction * 10f, 4f), ClassLinePlayer.Star, 1, 16f, 26);
                }
            }

            if (Slam > 0 && Airborne && Diving)
            {
                Player.maxFallSpeed = DiveSpeed;
                Player.velocity.Y = Math.Min(DiveSpeed, Player.velocity.Y + 0.7f);

                if (Player.velocity.Y > SlamAt && Main.GameUpdateCount % 2 == 0)
                {
                    ParticleBursts.Sparks(Player.Bottom, ClassLinePlayer.Ember, 1, 2f, 14);
                }
            }
        }

        // Down held in full flight: they hang there, and it costs half unless they also go sideways. The game does this itself,
        // but only for six of its own wings, by number (Player.Update and WingMovement), so WingStats' hover -- which is the speed
        // sideways -- is not enough. The same numbers.
        public override void PreUpdateMovement()
        {
            if (Aim <= 0 || !Player.controlJump || !Player.TryingToHoverDown || Player.wingTime <= 0f || Player.mount.Active || Player.merman || !Airborne)
            {
                return;
            }

            // (the stronger pairs climb harder than nine tenths can hold back: the game's own strongest takes eight)
            Player.velocity.Y *= Aim == 1 ? 0.9f : 0.8f;

            if (Player.velocity.Y is > -2f and < 1f)
            {
                Player.velocity.Y = 1E-05f;
            }

            if (!Player.controlLeft && !Player.controlRight)
            {
                Player.wingTime += 0.5f;
            }
        }

        // Falling with Down held and no wing beating.
        private bool Diving => Player.controlDown && !Player.controlJump && Player.velocity.Y > 0f && !Player.mount.Active && !Player.wet && Player.grappling[0] < 0;

        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer)
            {
                return;
            }

            rest = Math.Max(0, rest - 1);

            if (Slam > 0 && !Airborne && Math.Max(falling, fell) >= SlamAt && rest == 0 && !Player.dead)
            {
                Land();
            }

            fell = falling;
            falling = Player.velocity.Y;
        }

        private void Land()
        {
            rest = SlamRest;
            float reach = SlamReach(Slam) * 16f;
            int damage = (int)Player.GetTotalDamage(DamageClass.Melee).ApplyTo(SlamDamage(Slam));

            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (npc.CanBeChasedBy() && Vector2.DistanceSquared(npc.Hitbox.ClosestPointInRect(Player.Bottom), Player.Bottom) < reach * reach)
                {
                    Player.ApplyDamageToNPC(npc, damage, 7f, npc.Center.X >= Player.Center.X ? 1 : -1, false, DamageClass.Melee, true);
                }
            }

            ParticleBursts.Ring(Player.Bottom, ClassLinePlayer.Ember, 10f, reach, 20, 3);
            ParticleBursts.Puff(Player.Bottom, new Color(150, 130, 120), 10, 36);
            ParticleBursts.Sparks(Player.Bottom, ClassLinePlayer.Ember, 14, 7f, 22);
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.55f, Pitch = -0.25f }, Player.Bottom);
        }
    }
}
