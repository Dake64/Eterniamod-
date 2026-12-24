using ETERNIA;
using Eternia.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Fighter
{
    // What a fist's signature is built from: a debuff that LANDS, a burst around a point, an
    // extra punch the fist throws by itself, and the enemy a punch could jump to.
    //
    // Owner, 2026-09-13: "no veo que envenene el Thornfist Gauntlets". It did call AddBuff --
    // and vanilla marks the jungle's own creatures (hornets, man eaters, the bee) immune to
    // Poisoned, so the jungle fists' poison never stuck where the fists are made. The same rule
    // the Warrior's bleed follows applies here: nothing shrugs off a Warrior's fist. The
    // immunity is lifted before the debuff goes on.
    //
    // Online the immunity table that matters is the SERVER's (a vanilla AddNPCBuff request is
    // checked there), so a multiplayer client applies quietly for instant feedback and asks the
    // server through an InflictDebuff packet, exactly as the bleed does.
    public static class FistEffects
    {
        // How long a burst's debuff lasts (a burst is a splash of the fist's effect, shorter
        // than the punch's own).
        public const int BurstDebuffTicks = 240;

        public static void Inflict(NPC target, int buff, int ticks)
        {
            if (target == null || !target.active || buff <= 0)
            {
                return;
            }

            if (buff < target.buffImmune.Length)
            {
                target.buffImmune[buff] = false;
            }

            target.AddBuff(buff, ticks, quiet: Main.netMode == NetmodeID.MultiplayerClient);

            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                ModPacket packet = ModContent.GetInstance<ETERNIA.ETERNIA>().GetPacket();
                packet.Write((byte)EterniaMessageType.InflictDebuff);
                packet.Write((short)target.whoAmI);
                packet.Write((short)buff);
                packet.Write(ticks);
                packet.Send();
            }
        }

        // The server's half of the packet: lift the immunity and apply; AddBuff on the server
        // syncs the buff to every client on its own.
        public static void Receive(int target, int buff, int ticks)
        {
            if (target < 0 || target >= Main.maxNPCs || !Main.npc[target].active)
            {
                return;
            }

            if (buff <= 0 || buff >= BuffLoader.BuffCount)
            {
                return;
            }

            NPC npc = Main.npc[target];

            if (buff < npc.buffImmune.Length)
            {
                npc.buffImmune[buff] = false;
            }

            npc.AddBuff(buff, System.Math.Clamp(ticks, 1, 60 * 60));
        }

        // A burst of the fist's effect around a point: a one-frame hitbox of the given radius
        // (px) that hits everything inside once, sheds a ring of dust and puts the debuff on
        // (0 = none). Spawned by the punch's owner, like the punch itself.
        // `exclude`: a foe the burst must skip (the one the blow already landed on) -- its index
        // rides in the burst's localAI[1], like the gancho's splash.
        public static void Burst(Player owner, Vector2 center, int radius, int damage, int buff, int dust, NPC exclude = null)
        {
            if (owner.whoAmI != Main.myPlayer || damage <= 0)
            {
                return;
            }

            int index = Projectile.NewProjectile(
                owner.GetSource_FromThis(),
                center,
                Vector2.Zero,
                ModContent.ProjectileType<FistBurst>(),
                damage,
                0f,
                owner.whoAmI,
                radius,
                buff,
                dust);

            if (exclude != null && index >= 0 && index < Main.maxProjectiles)
            {
                Main.projectile[index].localAI[1] = exclude.whoAmI + 1;
            }
        }

        // An extra punch the fist throws by itself: a jab back at the target from the hand, a
        // shadow punch from one enemy on to the next. Flagged in ai[1] with its kind so the fist
        // reading it never throws another one from it (no chains of chains).
        public static void Echo(Player owner, Vector2 from, Vector2 toward, float kind, int damage, float knockback)
        {
            if (owner.whoAmI != Main.myPlayer || damage <= 0)
            {
                return;
            }

            float speed = owner.HeldItem?.shootSpeed > 0f ? owner.HeldItem.shootSpeed : 14f;

            Vector2 velocity =
                (toward - from).SafeNormalize(Vector2.UnitX * owner.direction) * speed;

            Projectile.NewProjectile(
                owner.GetSource_FromThis(),
                from,
                velocity,
                ModContent.ProjectileType<FighterPunchProjectile>(),
                damage,
                knockback,
                owner.whoAmI,
                0f,
                kind);
        }

        // The nearest foe a blow of the BODY reaches (D-077): its nearest side within range of the
        // shoulder, no further than spread radians off the aim, and in sight; or null.
        public static NPC Within(Player owner, Vector2 aim, float range, float spread = 1.1f)
        {
            NPC best = null;
            float bestSquare = range * range;
            float way = aim.ToRotation();
            Vector2 from = owner.MountedCenter;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.active || npc.friendly || npc.dontTakeDamage || npc.CountsAsACritter)
                {
                    continue;
                }

                Vector2 to = Vector2.Clamp(from, npc.TopLeft, npc.BottomRight) - from;
                float square = to.LengthSquared();

                if (square > bestSquare || (square > 256f && System.Math.Abs(MathHelper.WrapAngle(to.ToRotation() - way)) > spread) || !owner.CanHit(npc))
                {
                    continue;
                }

                bestSquare = square;
                best = npc;
            }

            return best;
        }

        // The nearest other enemy within range of a point (something a punch could jump to), or
        // null. Skips the one just hit, friendlies, critters and anything that cannot be chased.
        public static NPC NearestOtherEnemy(NPC except, Vector2 center, float range)
        {
            NPC best = null;
            float bestDistance = range;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.active || npc == except || npc.friendly || npc.CountsAsACritter || !npc.CanBeChasedBy())
                {
                    continue;
                }

                float distance = Vector2.Distance(center, npc.Center);

                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = npc;
                }
            }

            return best;
        }
    }
}
