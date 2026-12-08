using System;
using System.IO;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Buffs;
using Eternia.Content.Globals;
using Eternia.Content.Players;
using Eternia.Content.Taming;

namespace Eternia.Content.Projectiles.Summoner
{
    // A creature from your Stable, called by the Tamer's Whistle (D-053). What you tamed is what
    // fights: it is drawn with the game's own sheet of the very NPC you subdued (TextureAssets.Npc,
    // loaded at runtime -- no Re-Logic art enters the repo; this class's Texture only points at a
    // vanilla sheet so tModLoader has one to load) and moves the way its family does:
    //   Walker  - runs and jumps after its prey; flies back to you when left behind or stuck;
    //   Flyer   - dives at its prey through the air;
    //   Shooter - hovers off its prey and stings from range (the Hornet);
    //   Swimmer - fast and 25% stronger in water, slower out of it (the Shark).
    // ai[0] carries the species and the look (every client draws it), ai[1] the creature's id in
    // its owner's Stable, ai[2] a walker's mode. Its slots come from its size: 0.5, 1 or 2.
    // It has LIFE (step 3): enemies' bodies and shots hurt it, on its owner's client, which keeps
    // the Stable (D-038); at 0 it faints and leaves. Tamer whips heal it; food revives it.
    public class TamedCreatureMinion : ModProjectile
    {
        private const int LookBias = 1000;

        public static float Pack(int speciesIndex, int look) => (look + LookBias) * 64 + speciesIndex;

        public int SpeciesIndex => (int)Projectile.ai[0] % 64;

        private int Look => (int)Projectile.ai[0] / 64 - LookBias;

        public int CreatureId => (int)Projectile.ai[1];

        private TameSpecies Species => TameSpeciesRegistry.Get(SpeciesIndex);

        // ai[2]: a walker's mode.
        private bool FlyingHome
        {
            get => Projectile.ai[2] == 1f;
            set => Projectile.ai[2] = value ? 1f : 0f;
        }

        // localAI: [0] body applied, [1] landed last tick, [2] blocked last tick. Local only.
        private int hopTimer;
        private int stuckTimer;
        private int shootTimer;
        private bool fallThrough;

        // LIFE (step 3). Its owner's Stable keeps the truth; the minion carries a copy of the share
        // left (1 = whole) so every client can draw its bar (SendExtraAI). hurtTimer: the moment
        // after a blow when it cannot be hurt again (owner only).
        private float health = 1f;
        private int hurtTimer;

        public override string Texture => "Terraria/Images/NPC_" + NPCID.BlueSlime;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 1;
            Main.projPet[Type] = true;
            ProjectileID.Sets.MinionSacrificable[Type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.minionSlots = 1f;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 18000;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.netImportant = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }

        public override bool MinionContactDamage() => Species?.Family != TameFamily.Shooter;

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            TameSpecies species = Species;

            if (species == null || !player.active || player.dead)
            {
                Projectile.Kill();
                return;
            }

            if (player.HasBuff(ModContent.BuffType<BeastMinionBuff>()))
            {
                Projectile.timeLeft = 2;
                player.GetModPlayer<BeastMinionPlayer>().BeastMinionActive = true;
            }

            if (Projectile.owner == Main.myPlayer && !Vitals(player))
            {
                return;
            }

            Projectile.minionSlots = species.Slots;
            ApplyBody();

            bool landed = Projectile.localAI[1] == 1f;
            bool blocked = Projectile.localAI[2] == 1f;
            Projectile.localAI[1] = 0f;
            Projectile.localAI[2] = 0f;

            NPC target = FindTarget(player);

            switch (species.Family)
            {
                case TameFamily.Walker:
                    WalkerAI(player, species, target, landed, blocked);
                    break;

                case TameFamily.Shooter:
                    ShooterAI(player, species, target);
                    break;

                default:
                    FlyerAI(player, species, target);
                    break;
            }

            Turn(species, target);
            Animate(species, landed);

            // Last: a blow can make it faint, and a fainted creature leaves (Kill).
            if (Projectile.owner == Main.myPlayer)
            {
                TakeBlows(player);
            }
        }

        // --- Its life (step 3) -------------------------------------------------------------------

        // Its owner's client: a creature released, or fainted, is not out. Its life share is copied
        // onto the minion (and sent) whenever it changes: a blow, a lash, a meal.
        private bool Vitals(Player player)
        {
            TamedCreature creature = player.GetModPlayer<BeastTamingPlayer>().FindCreature(CreatureId);

            if (creature == null || creature.Fainted)
            {
                Projectile.Kill();
                return false;
            }

            if (Math.Abs(creature.Health - health) > 0.001f)
            {
                health = creature.Health;
                Projectile.netUpdate = true;
            }

            return true;
        }

        private void TakeBlows(Player player)
        {
            if (hurtTimer > 0)
            {
                hurtTimer--;
                return;
            }

            int damage = IncomingBlow();

            if (damage <= 0)
            {
                return;
            }

            hurtTimer = TamingRules.HurtImmuneTicks;

            var taming = player.GetModPlayer<BeastTamingPlayer>();
            TamedCreature creature = taming.FindCreature(CreatureId);

            if (creature != null)
            {
                taming.Wound(creature, Projectile, damage);
            }
        }

        // The heaviest blow touching it this tick (0 = none): an enemy's body, as it hurts a
        // player, or a hostile shot, at twice its damage as the game counts it on a player. The
        // defence is the creature's own, off the NPC it was tamed from. A subdued creature (being
        // tamed) hurts no one.
        private int IncomingBlow()
        {
            Rectangle box = Projectile.Hitbox;
            int defense = ContentSamples.NpcsByNetId.TryGetValue(Look, out NPC sample) ? sample.defense : 0;
            int worst = 0;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.active || npc.friendly || npc.damage <= 0 || !npc.Hitbox.Intersects(box))
                {
                    continue;
                }

                if (npc.TryGetGlobalNPC(out TamingGlobalNPC taming) && taming.Subdued)
                {
                    continue;
                }

                worst = Math.Max(worst, TamingRules.BlowDamage(npc.damage, defense));
            }

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile shot = Main.projectile[i];

                if (!shot.active || !shot.hostile || shot.damage <= 0 || !shot.Colliding(shot.Hitbox, box))
                {
                    continue;
                }

                worst = Math.Max(worst, TamingRules.BlowDamage(shot.damage * TamingRules.HostileShotMultiplier, defense));
            }

            return worst;
        }

        public override void SendExtraAI(BinaryWriter writer) =>
            writer.Write((byte)Math.Round(Math.Clamp(health, 0f, 1f) * 255f));

        public override void ReceiveExtraAI(BinaryReader reader) =>
            health = reader.ReadByte() / 255f;

        // A small bar under it while it is hurt, the game's own (as enemies wear).
        public override void PostDraw(Color lightColor)
        {
            if (health <= 0f || health >= 0.999f)
            {
                return;
            }

            Main.instance.DrawHealthBar(Projectile.Center.X, Projectile.Bottom.Y + Projectile.gfxOffY,
                (int)Math.Ceiling(health * 100f), 100, 0.9f, 0.85f);
        }

        // Its hitbox is the creature's own (read off the game's sample of that NPC), once.
        private void ApplyBody()
        {
            if (Projectile.localAI[0] == 1f)
            {
                return;
            }

            Projectile.localAI[0] = 1f;

            if (ContentSamples.NpcsByNetId.TryGetValue(Look, out NPC sample))
            {
                Vector2 center = Projectile.Center;
                Projectile.width = Math.Clamp(sample.width, 14, 110);
                Projectile.height = Math.Clamp(sample.height, 14, 80);
                Projectile.Center = center;
            }

            Projectile.frame = Species.AnimStart;
        }

        // --- Moving -------------------------------------------------------------------------------

        private void FlyerAI(Player player, TameSpecies species, NPC target)
        {
            Projectile.tileCollide = false;

            float speed = species.Speed;

            // The shark swims through the air when it must, slower.
            if (species.Family == TameFamily.Swimmer && !InWater())
            {
                speed *= 0.6f;
            }

            if (target != null)
            {
                Steer(target.Center, speed * 1.2f, species.Inertia);
            }
            else
            {
                IdleInAir(player, speed, species.Inertia);
            }

            // Bats flutter.
            if (species.Rotation == TameRotation.Tilt && species.Speed >= 10f)
            {
                Projectile.velocity.Y += (float)Math.Sin((Main.GameUpdateCount + Projectile.identity * 17) * 0.25f) * 0.15f;
            }
        }

        private void ShooterAI(Player player, TameSpecies species, NPC target)
        {
            Projectile.tileCollide = false;

            if (target == null)
            {
                IdleInAir(player, species.Speed, species.Inertia);
                shootTimer = 0;
                return;
            }

            // Hold off above and to the side of its prey, and sting.
            Vector2 away = (Projectile.Center - target.Center).SafeNormalize(-Vector2.UnitY);
            Vector2 spot = target.Center + away * 150f + new Vector2(0f, -40f);

            Steer(spot, species.Speed, species.Inertia);

            if (Projectile.owner == Main.myPlayer && ++shootTimer >= 45 &&
                Collision.CanHitLine(Projectile.Center, 1, 1, target.Center, 1, 1))
            {
                shootTimer = 0;

                Vector2 velocity = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 11f;
                Projectile sting = Projectile.NewProjectileDirect(
                    Projectile.GetSource_FromThis(), Projectile.Center, velocity, ProjectileID.HornetStinger,
                    Projectile.damage, Projectile.knockBack, Projectile.owner);

                sting.DamageType = DamageClass.Summon;
            }
        }

        private void WalkerAI(Player player, TameSpecies species, NPC target, bool landed, bool blocked)
        {
            float toPlayer = Vector2.Distance(Projectile.Center, player.Center);

            // Left behind, stuck, or you went up a long way: it flies back to you.
            if (!FlyingHome && (toPlayer > 560f || stuckTimer > 90 || player.Center.Y < Projectile.Center.Y - 320f))
            {
                FlyingHome = true;
                stuckTimer = 0;
                Projectile.netUpdate = true;
            }

            if (FlyingHome)
            {
                Projectile.tileCollide = false;
                Steer(player.Center + new Vector2(-30f * player.direction, -20f), 12f, 10f);

                // It lands beside you once you stand on the ground and it is clear of the walls.
                if (toPlayer < 100f && player.velocity.Y == 0f &&
                    !Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height))
                {
                    FlyingHome = false;
                    Projectile.netUpdate = true;
                }

                if (Main.rand.NextBool(3))
                {
                    Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GoldFlame, 0f, 0f, 120, default, 0.8f);
                    dust.noGravity = true;
                    dust.velocity *= 0.3f;
                }

                return;
            }

            Projectile.tileCollide = true;
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.4f, 12f);

            float goalX = target != null
                ? target.Center.X
                : player.Center.X + (-30f - 26f * (Projectile.minionPos % 6)) * player.direction;
            float dx = goalX - Projectile.Center.X;

            // Through a platform when what it wants is below it.
            float goalBottom = target != null ? target.Bottom.Y : player.Bottom.Y;
            fallThrough = goalBottom > Projectile.Bottom.Y + 16f;

            if (species.Hops)
            {
                // A slime only moves by hopping: it waits on the ground, then springs.
                if (landed)
                {
                    Projectile.velocity.X *= 0.8f;

                    if (++hopTimer >= (target != null ? 18 : 36) && Math.Abs(dx) > 16f)
                    {
                        hopTimer = 0;
                        Projectile.velocity.Y = target != null ? -7.5f : -5.5f;
                        Projectile.velocity.X = Math.Sign(dx) * species.Speed;
                    }
                }
            }
            else
            {
                if (Math.Abs(dx) > 20f)
                {
                    float want = Math.Sign(dx) * species.Speed;
                    Projectile.velocity.X += Math.Clamp(want - Projectile.velocity.X, -0.35f, 0.35f);
                }
                else
                {
                    Projectile.velocity.X *= 0.8f;
                }

                Collision.StepUp(ref Projectile.position, ref Projectile.velocity, Projectile.width, Projectile.height,
                    ref Projectile.stepSpeed, ref Projectile.gfxOffY);

                // A wall, or its prey just above: jump.
                bool preyAbove = target != null && target.Bottom.Y < Projectile.Top.Y && Math.Abs(dx) < 160f;

                if (landed && (blocked || preyAbove))
                {
                    Projectile.velocity.Y = -8.5f;
                }
            }

            // Not getting anywhere on its own: counts towards flying home.
            stuckTimer = target == null && Math.Abs(dx) > 100f && Math.Abs(Projectile.velocity.X) < 0.5f && landed
                ? stuckTimer + 1
                : 0;
        }

        private bool InWater() =>
            Collision.WetCollision(Projectile.position, Projectile.width, Projectile.height);

        private void Steer(Vector2 to, float speed, float inertia)
        {
            Vector2 desired = (to - Projectile.Center).SafeNormalize(Vector2.Zero) * speed;
            Projectile.velocity = (Projectile.velocity * (inertia - 1f) + desired) / inertia;
        }

        private void IdleInAir(Player player, float speed, float inertia)
        {
            int slot = Projectile.minionPos;
            Vector2 idle = player.Center + new Vector2((-40f - 28f * (slot % 5)) * player.direction, -50f - 14f * (slot / 5));
            float distance = Vector2.Distance(Projectile.Center, idle);

            if (distance > 1600f)
            {
                Projectile.Center = idle;
                Projectile.velocity = Vector2.Zero;
                return;
            }

            if (distance > 40f)
            {
                Steer(idle, speed, inertia);
            }
            else
            {
                Projectile.velocity *= 0.9f;
            }
        }

        private NPC FindTarget(Player player)
        {
            // The player's whip or right-click target first.
            if (player.HasMinionAttackTargetNPC)
            {
                NPC chosen = Main.npc[player.MinionAttackTargetNPC];

                if (chosen.CanBeChasedBy() && Vector2.DistanceSquared(Projectile.Center, chosen.Center) < 900f * 900f)
                {
                    return chosen;
                }
            }

            NPC target = null;
            float best = 700f * 700f;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.CanBeChasedBy())
                {
                    continue;
                }

                float distance = Vector2.DistanceSquared(Projectile.Center, npc.Center);

                // It does not run off past 1000 px from you.
                if (distance < best && Vector2.DistanceSquared(player.Center, npc.Center) < 1000f * 1000f)
                {
                    best = distance;
                    target = npc;
                }
            }

            return target;
        }

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            fallThrough = this.fallThrough;
            return true;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (oldVelocity.Y > 0f && Projectile.velocity.Y != oldVelocity.Y)
            {
                Projectile.localAI[1] = 1f;
            }

            if (Projectile.velocity.X != oldVelocity.X)
            {
                Projectile.localAI[2] = 1f;
            }

            return false;
        }

        // --- Its hits -----------------------------------------------------------------------------

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Species?.Family == TameFamily.Swimmer && InWater())
            {
                modifiers.SourceDamage *= 1.25f;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) =>
            CreatureStruck(Projectile.owner, CreatureId, Species, target, damageDone);

        // What a creature's blow does, with its body or with a shot (TamedShotGlobalProjectile):
        // its species' wound or chill, and -- on its owner's client -- experience (step 2). A
        // dummy, a critter or a statue's spawn teaches it nothing.
        public static void CreatureStruck(int owner, int creatureId, TameSpecies species, NPC target, int damageDone)
        {
            if (species == null)
            {
                return;
            }

            if (species.HitBuff > 0)
            {
                target.AddBuff(species.HitBuff, species.HitBuffTicks);
            }

            if (species.Chills)
            {
                ElementalStatusGlobalNPC.Chill(target, deep: false, 120);
            }

            if (owner == Main.myPlayer && !target.immortal && !target.friendly &&
                target.lifeMax > 5 && target.type != NPCID.TargetDummy && !target.SpawnedFromStatue)
            {
                var taming = Main.player[owner].GetModPlayer<BeastTamingPlayer>();
                TamedCreature creature = taming.FindCreature(creatureId);

                if (creature != null)
                {
                    taming.GainExperience(creature, Math.Min(damageDone, target.lifeMax));
                }
            }
        }

        // --- Looking like itself ------------------------------------------------------------------

        private void Turn(TameSpecies species, NPC target)
        {
            if (species.Family == TameFamily.Shooter && target != null)
            {
                Projectile.spriteDirection = target.Center.X > Projectile.Center.X ? 1 : -1;
            }
            else if (Math.Abs(Projectile.velocity.X) > 0.2f)
            {
                Projectile.spriteDirection = Projectile.velocity.X > 0f ? 1 : -1;
            }

            float angle = (float)Math.Atan2(Projectile.velocity.Y, Projectile.velocity.X);
            bool moving = Projectile.velocity.LengthSquared() > 1f;

            switch (species.Rotation)
            {
                case TameRotation.Velocity:
                    // The sheet faces left: facing right it is flipped, so it turns by the angle itself.
                    if (moving)
                    {
                        Projectile.rotation = Projectile.spriteDirection == 1 ? angle : angle - MathHelper.Pi;
                    }

                    break;

                case TameRotation.VelocityDown:
                    if (moving)
                    {
                        Projectile.rotation = angle - MathHelper.PiOver2;
                    }

                    break;

                case TameRotation.Tilt:
                    Projectile.rotation = MathHelper.Clamp(Projectile.velocity.X * 0.04f, -0.35f, 0.35f);
                    break;

                default:
                    Projectile.rotation = 0f;
                    break;
            }
        }

        private void Animate(TameSpecies species, bool landed)
        {
            bool walker = species.Family == TameFamily.Walker && !FlyingHome;

            if (walker && !landed && species.AirFrame >= 0)
            {
                Projectile.frame = species.AirFrame;
                return;
            }

            if (walker && landed && Math.Abs(Projectile.velocity.X) < 0.3f && species.IdleFrame >= 0)
            {
                Projectile.frame = species.IdleFrame;
                return;
            }

            if (++Projectile.frameCounter >= species.AnimTicks)
            {
                Projectile.frameCounter = 0;
                Projectile.frame++;
            }

            if (Projectile.frame < species.AnimStart || Projectile.frame >= species.AnimStart + species.AnimFrames)
            {
                Projectile.frame = species.AnimStart;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            TameSpecies species = Species;

            if (species == null || !ContentSamples.NpcsByNetId.TryGetValue(Look, out NPC sample))
            {
                return false;
            }

            int npcType = sample.type;
            Main.instance.LoadNPC(npcType);

            Texture2D texture = TextureAssets.Npc[npcType].Value;
            int frames = Math.Max(1, Main.npcFrameCount[npcType]);
            int frameHeight = texture.Height / frames;
            int frame = Math.Clamp(Projectile.frame, 0, frames - 1);
            var source = new Rectangle(0, frame * frameHeight, texture.Width, frameHeight);

            Color color = lightColor;

            // A slime's sheet is grey: the game tints it with that slime's own colour.
            if (species.Translucent)
            {
                Color tint = sample.color;
                color = new Color(lightColor.R * tint.R / 255, lightColor.G * tint.G / 255, lightColor.B * tint.B / 255) * 0.85f;
            }

            // Walkers stand on their feet (the sheet's bottom on the hitbox's, as the game draws
            // NPCs); everything else is centred, so it turns about its middle.
            Vector2 position = species.Family == TameFamily.Walker && !FlyingHome
                ? new Vector2(Projectile.Center.X, Projectile.Bottom.Y + 4f + Projectile.gfxOffY - frameHeight / 2f)
                : Projectile.Center;

            SpriteEffects effects = Projectile.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            Main.EntitySpriteDraw(texture, position - Main.screenPosition, source, color, Projectile.rotation,
                new Vector2(texture.Width / 2f, frameHeight / 2f), Projectile.scale, effects, 0);

            return false;
        }
    }
}
