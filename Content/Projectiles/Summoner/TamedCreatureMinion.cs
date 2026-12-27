using System;
using System.IO;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Buffs;
using Eternia.Content.Globals;
using Eternia.Content.NPCs;
using Eternia.Content.NPCs.Mythic;
using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Mythic;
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
    // PRIMAL FORM (step 4): the Beast Tamer's Class Skill turns it (BeastTamerPlayer). For a while
    // it is bigger, hits harder, runs faster, takes blows better and attacks the way its family
    // does: walkers POUNCE (a leap that lands in a shockwave, PrimalPounceWave), flyers SWOOP (a
    // straight dash through its prey), the Hornet fires a VOLLEY, the Shark bites in a FRENZY.
    // Its bites open the beast wound that fills Ferocity (CreatureStruck).
    // HARDMODE (step 5): a mythic creature may also SHOOT as it fights (its species' Shot: the
    // Manticore's spikes, the Phoenix's flames, the Hydra's venom, the Star Dragon's breath), a
    // fan of them in its PRIMAL FORM; the Griffin's swoop ends in a SKYFALL; the Phoenix is REBORN
    // once per call.
    // THE GREAT BEASTS (D-090): the mod's own five have sheets of their own (BeastSheet). The small one follows you; in its
    // PRIMAL FORM the creature is the wild beast again, at its full size. They gather themselves, strike and bite in frames
    // of their own, and shoot from the mouth (or the sting) that is drawn.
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

        // PRIMAL FORM (step 4): ticks left, set by the owner (BeginPrimal, from BeastTamerPlayer) and sent
        // with ExtraAI, so every client draws it. The rest is each client's own: when it turned (for
        // the burst), the family attack's clock, a swoop in flight, a pounce in the air, and the
        // body it had before it grew.
        public int PrimalTicks;
        private bool wasPrimal;
        private int attackTimer;
        private int swoopTimer;
        private bool pouncing;
        private int baseWidth;
        private int baseHeight;

        // Step 5: the clock of its own shots, and whether the Phoenix has been reborn this call.
        private int shotClock;
        private bool reborn;

        // Step 6: whether Will to Live (the Beast branch) has held it up this call.
        private bool heldOn;

        // A great beast's strike, on every screen: how long its jaws (or its sting) are still out.
        private int strikeTimer;

        // The sheet a great beast is drawn from now (null: a vanilla creature).
        private BeastSheet Sheet => Primal ? Species?.Wild : Species?.Small;

        public bool Primal => PrimalTicks > 0;

        // How much faster it moves: the form's pace, or its own.
        private float Pace => Primal ? PrimalFormRules.SpeedMult : 1f;

        public override string Texture => "Terraria/Images/NPC_" + NPCID.BlueSlime;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 1;
            Main.projPet[Type] = true;
            ProjectileID.Sets.MinionSacrificable[Type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Type] = true;

            // The afterimages of the PRIMAL FORM.
            ProjectileID.Sets.TrailCacheLength[Type] = 8;
            ProjectileID.Sets.TrailingMode[Type] = 2;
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
            Projectile.localNPCHitCooldown = TamingRules.ContactHitCooldown;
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
                player.GetModPlayer<BeastMinionPlayer>().Reported = true;
            }

            if (Projectile.owner == Main.myPlayer && !Vitals(player))
            {
                return;
            }

            Projectile.minionSlots = species.Slots;
            ApplyBody();

            if (PrimalTicks > 0)
            {
                PrimalTicks--;
            }

            UpdateForm(species);

            bool landed = Projectile.localAI[1] == 1f;
            bool blocked = Projectile.localAI[2] == 1f;
            Projectile.localAI[1] = 0f;
            Projectile.localAI[2] = 0f;

            NPC target = FindTarget(player);
            roams = false;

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

            CreatureShots(player, species, target);

            Turn(species, target);

            if (!AnimateBeast(species, target))
            {
                Animate(species, landed);
            }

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

            // At your side on the long whistle nothing reaches it (TamerWhistle).
            if (player.GetModPlayer<BeastTamingPlayer>().Heeling)
            {
                return;
            }

            int damage = IncomingBlow();

            if (damage <= 0)
            {
                return;
            }

            hurtTimer = TamingRules.HurtImmuneTicks;

            // The PRIMAL FORM is tougher: the blow is divided (by more with Ironhide Form).
            var tamer = player.GetModPlayer<BeastTamerPlayer>();

            if (Primal)
            {
                damage = Math.Max(1, (int)Math.Ceiling(damage / tamer.FormLifeMult));
            }

            var taming = player.GetModPlayer<BeastTamingPlayer>();
            TamedCreature creature = taming.FindCreature(CreatureId);

            if (creature == null)
            {
                return;
            }

            // The Phoenix (step 5): the first blow that would make it faint, each call, burns it up
            // and it is reborn with part of its life instead.
            if (Species is { Reborn: true } && !reborn && damage >= creature.Life(player))
            {
                reborn = true;
                creature.Health = TamingRules.RebornLife;
                health = creature.Health;
                Projectile.netUpdate = true;
                Rebirth();
                return;
            }

            // Will to Live (the Beast branch): once each call, the blow that would make it faint leaves it
            // at 1 life instead.
            if (tamer.WillToLive && !heldOn && damage >= creature.Life(player))
            {
                heldOn = true;
                creature.Health = Math.Min(creature.Health, 1f / creature.MaxLife(player));
                health = creature.Health;
                Projectile.netUpdate = true;
                CombatText.NewText(Projectile.Hitbox, new Color(255, 120, 90), $"{creature.Name} holds on!", true);
                SoundEngine.PlaySound(SoundID.NPCHit1 with { Volume = 0.5f, Pitch = -0.3f }, Projectile.Center);
                return;
            }

            taming.Wound(creature, Projectile, damage);
        }

        // The Phoenix's rebirth, as its owner sees it (the life it gets back rides ExtraAI).
        private void Rebirth()
        {
            Color fire = new Color(255, 150, 50);

            SoundEngine.PlaySound(SoundID.Item74 with { Volume = 0.7f }, Projectile.Center);
            ParticleBursts.Flash(Projectile.Center, fire, 1, 4, 14);
            ParticleBursts.Ring(Projectile.Center, fire, 6f, 70f, 22, 2);
            ParticleBursts.Sparks(Projectile.Center, new Color(255, 210, 100), 16, 6f, 22);
            CombatText.NewText(Projectile.Hitbox, fire, "REBORN!", true);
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

        // Its life share and the ticks left of its PRIMAL FORM.
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write((byte)Math.Round(Math.Clamp(health, 0f, 1f) * 255f));
            writer.Write((ushort)Math.Clamp(PrimalTicks, 0, ushort.MaxValue));
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            health = reader.ReadByte() / 255f;
            PrimalTicks = reader.ReadUInt16();
        }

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
                Projectile.width = Species.Small?.Width ?? Math.Clamp(sample.width, 14, 110);
                Projectile.height = Species.Small?.Height ?? Math.Clamp(sample.height, 14, 80);
                Projectile.Center = center;
            }

            baseWidth = Projectile.width;
            baseHeight = Projectile.height;
            Projectile.frame = Species.AnimStart;
        }

        // --- The PRIMAL FORM (step 4) -------------------------------------------------------------

        // The owner turns it (BeastTamerPlayer, on the Class Skill key); the ticks ride ExtraAI.
        public void BeginPrimal(int ticks)
        {
            PrimalTicks = ticks;
            attackTimer = 0;
            Projectile.netUpdate = true;
        }

        // Every client: the body grows or shrinks back (on its feet if it walks), the Shark bites
        // faster, and the moment it turns and the moment it ends are seen and heard.
        private void UpdateForm(TameSpecies species)
        {
            bool primal = Primal;
            // (a great beast does not stretch: it has the wild one's sheet for its form)
            float scale = primal && species.Wild == null ? PrimalFormRules.Scale : 1f;
            int width = primal && species.Wild != null ? species.Wild.Width : (int)(baseWidth * scale);
            int height = primal && species.Wild != null ? species.Wild.Height : (int)(baseHeight * scale);

            Projectile.scale = scale;

            if (baseWidth > 0 && (width != Projectile.width || height != Projectile.height))
            {
                bool onFeet = species.Family == TameFamily.Walker && !FlyingHome;
                Vector2 anchor = onFeet ? Projectile.Bottom : Projectile.Center;
                int oldWidth = Projectile.width;
                int oldHeight = Projectile.height;

                Projectile.width = width;
                Projectile.height = height;

                if (onFeet)
                {
                    Projectile.Bottom = anchor;

                    // A walker only grows where there is room: grown into a wall it would stick.
                    // It tries again next tick (it is drawn big either way).
                    if (width > oldWidth && species.Wild == null &&
                        Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height - 2))
                    {
                        Projectile.width = oldWidth;
                        Projectile.height = oldHeight;
                        Projectile.Bottom = anchor;
                    }
                }
                else
                {
                    Projectile.Center = anchor;
                }
            }

            Projectile.localNPCHitCooldown = primal && species.Family == TameFamily.Swimmer
                ? PrimalFormRules.FrenzyHitCooldown
                : TamingRules.ContactHitCooldown;

            if (!primal)
            {
                swoopTimer = 0;
                pouncing = false;
            }

            if (!Main.dedServ)
            {
                Color aura = AuraOf(species);

                if (primal && !wasPrimal)
                {
                    // It turns: a roar, a flash in its colour, sparks, and the word.
                    SoundEngine.PlaySound(SoundID.Roar with { Volume = 0.6f, Pitch = 0.2f }, Projectile.Center);
                    ParticleBursts.Flash(Projectile.Center, aura, 1, 4, 14);
                    ParticleBursts.Ring(Projectile.Center, aura, 6f, 70f, 22, 2);
                    ParticleBursts.Sparks(Projectile.Center, aura, 14, 6f, 22);
                    CombatText.NewText(Projectile.Hitbox, aura, "PRIMAL FORM!", true);
                }
                else if (!primal && wasPrimal)
                {
                    ParticleBursts.Puff(Projectile.Center, aura, 8, 40);
                }

                if (primal)
                {
                    // Its aura: embers of its colour rising off it, and its light.
                    if (Main.rand.NextBool(3))
                    {
                        ParticleBursts.Motes(Projectile.Center, aura, 1, Projectile.width * 0.5f, 30);
                    }

                    Lighting.AddLight(Projectile.Center, aura.ToVector3() * 0.5f);
                }
            }

            wasPrimal = primal;
        }

        // Its colour in the form: a slime glows in its own colour, the rest in their species'.
        private Color AuraOf(TameSpecies species)
        {
            if (species.Translucent && ContentSamples.NpcsByNetId.TryGetValue(Look, out NPC sample) &&
                sample.color != Color.Transparent)
            {
                return new Color(sample.color.R, sample.color.G, sample.color.B);
            }

            return species.AuraColor;
        }

        // --- With nothing to hunt (D-092) ------------------------------------------------------------
        //
        // What each is like while you stay somewhere: a bat never stops, a great flyer goes round in wide curves, a beast on
        // foot strolls, stops, looks about, and now and then jumps or stretches. It does not cross you: it is flesh.
        private static readonly SummonHabit Flutters = new() { Far = 170f, Low = 30f, High = 185f, Pace = 3.4f, Loose = 13f, Least = 2, Most = 30, Floats = 1f };
        private static readonly SummonHabit Hovers = new() { Far = 170f, Low = 20f, High = 165f, Pace = 2.2f, Loose = 22f, Least = 14, Most = 80, Floats = 0.8f };
        private static readonly SummonHabit Soars = new() { Far = 260f, Low = 60f, High = 215f, Pace = 3f, Loose = 40f, Least = 4, Most = 40, Floats = 0.9f };
        private static readonly SummonHabit Strolls = new() { OnFoot = true, Crosses = false, Far = 190f, High = 0f, Pace = 1.5f, Least = 40, Most = 170 };

        private const int StretchTicks = 34;

        private SummonErrand errand;
        private bool roams;

        private static SummonHabit HabitOf(TameSpecies species) =>
            species.Family == TameFamily.Walker ? Strolls : species.Small != null ? Soars : species.Family == TameFamily.Flyer && species.Speed >= 10f ? Flutters : Hovers;

        // --- Moving -------------------------------------------------------------------------------

        private void FlyerAI(Player player, TameSpecies species, NPC target)
        {
            Projectile.tileCollide = false;

            float speed = species.Speed * Pace;

            // The shark swims through the air when it must, slower.
            if (species.Family == TameFamily.Swimmer && !InWater())
            {
                speed *= 0.6f;
            }

            // SWOOP (a flyer in its PRIMAL FORM): every so often it stops circling and dashes
            // straight through its prey, and on, for a moment; nothing steers it while it does.
            if (swoopTimer > 0)
            {
                swoopTimer--;

                if (!Main.dedServ)
                {
                    Dust trail = Dust.NewDustPerfect(Projectile.Center, DustID.Blood, -Projectile.velocity * 0.2f, 0, default, 1.2f);
                    trail.noGravity = true;
                }

                // The Griffin's SKYFALL (step 5): its swoop ends in a shockwave where it strikes.
                if (swoopTimer == 0 && species.Skyfall)
                {
                    Shockwave(player, Projectile.Center, PrimalFormRules.SkyfallRadius);
                }

                return;
            }

            if (Primal && species.Family == TameFamily.Flyer && target != null &&
                ++attackTimer >= PrimalFormRules.SwoopTicks &&
                Vector2.DistanceSquared(Projectile.Center, target.Center) < 420f * 420f)
            {
                attackTimer = 0;
                swoopTimer = PrimalFormRules.SwoopDashTicks;
                Projectile.velocity = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) *
                    species.Speed * PrimalFormRules.SwoopSpeed;

                if (Projectile.owner == Main.myPlayer)
                {
                    Projectile.netUpdate = true;
                }

                SoundEngine.PlaySound(SoundID.Item1 with { Volume = 0.6f, Pitch = -0.3f }, Projectile.Center);
                return;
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
                IdleInAir(player, species.Speed * Pace, species.Inertia);
                shootTimer = 0;
                return;
            }

            // Hold off above and to the side of its prey, and sting.
            Vector2 away = (Projectile.Center - target.Center).SafeNormalize(-Vector2.UnitY);
            Vector2 spot = target.Center + away * 150f + new Vector2(0f, -40f);

            Steer(spot, species.Speed * Pace, species.Inertia);

            if (Projectile.owner == Main.myPlayer && ++shootTimer >= TamingRules.StingTicks &&
                Collision.CanHitLine(Projectile.Center, 1, 1, target.Center, 1, 1))
            {
                shootTimer = 0;

                Vector2 aim = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 11f;

                // VOLLEY (the PRIMAL FORM): a fan of stingers, each one a plain sting -- the fan is the
                // form's gift (step 9: a fan of form-strength shots made a shooter worth twice a biter).
                if (Primal)
                {
                    int damage = Projectile.damage;

                    for (int i = 0; i < PrimalFormRules.VolleyShots; i++)
                    {
                        float turn = MathHelper.Lerp(-PrimalFormRules.VolleySpread, PrimalFormRules.VolleySpread,
                            i / (float)(PrimalFormRules.VolleyShots - 1));
                        Sting(aim.RotatedBy(turn), damage);
                    }

                    SoundEngine.PlaySound(SoundID.Item17 with { Volume = 0.7f }, Projectile.Center);
                }
                else
                {
                    Sting(aim, Projectile.damage);
                }
            }
        }

        private void Sting(Vector2 velocity, int damage)
        {
            Projectile sting = Projectile.NewProjectileDirect(
                Projectile.GetSource_FromThis(), Projectile.Center, velocity, ProjectileID.HornetStinger,
                damage, Projectile.knockBack, Projectile.owner);

            sting.DamageType = DamageClass.Summon;
        }

        // A mythic creature's own shots (step 5), fired by its owner: one every ShotTicks (none, if it
        // has no plain shot), and in its PRIMAL FORM a fan of PrimalShots every PrimalShotTicks -- a
        // ring all round it when the fan goes the whole way round. A shot carries ShotDamage of the
        // creature's damage, in the form too: the fan is the form's gift, and its body hits with the
        // form's strength (step 9: fans of form-strength shots made a primal Hydra worth four of
        // itself, a primal Star Dragon six). Its hits do what its bite does.
        private void CreatureShots(Player player, TameSpecies species, NPC target)
        {
            if (species.Shot <= 0 || species.Family == TameFamily.Shooter)
            {
                return;
            }

            int every = Primal ? species.PrimalShotTicks : species.ShotTicks;

            if (target == null || every <= 0)
            {
                shotClock = 0;
                return;
            }

            if (++shotClock < every ||
                Vector2.DistanceSquared(Projectile.Center, target.Center) > 560f * 560f ||
                !Collision.CanHitLine(Projectile.Center, 1, 1, target.Center, 1, 1))
            {
                return;
            }

            shotClock = 0;

            // Every screen sees it strike; its owner's fires.
            strikeTimer = StrikeShown;

            if (Projectile.owner != Main.myPlayer)
            {
                return;
            }

            int facing = Projectile.spriteDirection == 1 ? 1 : -1;
            Vector2 mouth = Projectile.Center + (Sheet?.Point(shotsFired++, facing) ?? Vector2.Zero);

            // from the middle of it when the wall is nearer than its jaws
            if (Sheet == null || !Collision.CanHitLine(mouth, 1, 1, target.Center, 1, 1))
            {
                mouth = Projectile.Center;
            }

            Vector2 aim = (target.Center - mouth).SafeNormalize(Vector2.UnitX) * species.ShotSpeed;
            aim.Y -= species.ShotLift;

            int damage = Math.Max(1, (int)(Projectile.damage * species.ShotDamage));
            int count = Primal ? Math.Max(1, species.PrimalShots) : 1;
            bool ring = species.PrimalSpread >= MathHelper.TwoPi - 0.01f;

            for (int i = 0; i < count; i++)
            {
                float turn = count == 1 ? 0f
                    : ring ? MathHelper.TwoPi * i / count
                    : MathHelper.Lerp(-species.PrimalSpread / 2f, species.PrimalSpread / 2f, i / (float)(count - 1));

                MythicShot.Fire(Projectile.GetSource_FromThis(), ring ? Projectile.Center : mouth, aim.RotatedBy(turn), species.Shot,
                    damage, Projectile.knockBack * 0.5f, wild: false);
            }

            SoundEngine.PlaySound((count > 1 ? SoundID.Item45 : SoundID.Item17) with { Volume = 0.6f }, Projectile.Center);
        }

        // A hop at prey: up at 7.5 and down again at 0.4 a tick.
        private const float HopTicks = 36f;

        // The small one with no prey, up at 5.5: it comes down in its place, not on the other side of you.
        private const float StrollTicks = 27f;

        private void WalkerAI(Player player, TameSpecies species, NPC target, bool landed, bool blocked)
        {
            float toPlayer = Vector2.Distance(Projectile.Center, player.Center);

            // With no prey: wherever it strolls to while you stay, and its place behind you when you go.
            SummonCampPlayer camp = player.GetModPlayer<SummonCampPlayer>();
            float home = player.Center.X;
            roams = target == null && !FlyingHome && camp.Roam(Projectile, Projectile.Size, Strolls, out errand);

            if (target == null)
            {
                home = roams ? errand.To.X : camp.Place(Projectile, Projectile.Size, 0f, walks: true).X;
            }

            // Left behind, stuck, or you went up a long way: it flies back to you.
            if (!FlyingHome && (toPlayer > Math.Max(560f, camp.Tail + 60f) || stuckTimer > 90 || player.Center.Y < Projectile.Center.Y - 320f))
            {
                FlyingHome = true;
                stuckTimer = 0;
                pouncing = false;
                Projectile.netUpdate = true;
            }

            if (FlyingHome)
            {
                Projectile.tileCollide = false;
                Vector2 way = new Vector2(home, player.Center.Y - 20f);
                Steer(way, Math.Max(12f, player.velocity.Length() + 4f), 10f);

                // It lands behind you once you stand on the ground and it is clear of the walls.
                Rectangle feet = Feet;

                if (Vector2.DistanceSquared(Projectile.Center, way) < 80f * 80f && player.velocity.Y == 0f &&
                    !Collision.SolidCollision(feet.TopLeft(), feet.Width, feet.Height))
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
                : home;
            float dx = goalX - Projectile.Center.X;

            // Through a platform when what it wants is below it.
            float goalBottom = target != null ? target.Bottom.Y : player.Bottom.Y;
            fallThrough = goalBottom > Projectile.Bottom.Y + 16f;

            float speed = roams ? Math.Min(species.Speed, species.Hops ? 2.6f : Strolls.Pace) : species.Speed * Pace;

            // It strikes by touch: near enough is well inside its prey, not beside it. (A fixed 20 pixels left a fast one
            // standing a step short of a small foe, and it never struck again, until 2026-12-26.)
            float near = target != null ? Math.Max(4f, (target.width + Projectile.width) * 0.5f - 8f) : 8f;

            // POUNCE (a walker in its PRIMAL FORM): it lands from its leap in a shockwave...
            if (landed && pouncing)
            {
                pouncing = false;
                Shockwave(player, Projectile.Bottom - new Vector2(0f, 8f), PrimalFormRules.PounceRadius);
            }

            // ...and, on the ground near its prey, it leaps at it every so often.
            if (Primal && target != null && landed && Math.Abs(dx) < 260f &&
                ++attackTimer >= PrimalFormRules.PounceTicks)
            {
                attackTimer = 0;
                pouncing = true;
                hopTimer = 0;
                Projectile.velocity.Y = -9.5f;
                Projectile.velocity.X = MathHelper.Clamp(dx / 22f, -speed * 1.6f, speed * 1.6f);

                if (Projectile.owner == Main.myPlayer)
                {
                    Projectile.netUpdate = true;
                }

                SoundEngine.PlaySound(SoundID.Item1 with { Volume = 0.5f, Pitch = -0.5f }, Projectile.Center);
            }
            else if (species.Hops)
            {
                // A slime only moves by hopping: it waits on the ground, then springs. On prey the hop is measured to come
                // down on it (HopTicks in the air): always a full one, it flew over a foe that stood still, back and forth
                // for ever (2026-12-26).
                if (landed)
                {
                    Projectile.velocity.X *= 0.8f;

                    if (++hopTimer >= (target != null ? 18 : 36) && Math.Abs(dx) > (target != null ? near : 16f))
                    {
                        hopTimer = 0;
                        Projectile.velocity.Y = target != null ? -7.5f : roams ? -4.6f : -5.5f;
                        Projectile.velocity.X = target != null ? MathHelper.Clamp(dx / HopTicks, -speed, speed) : MathHelper.Clamp(dx / StrollTicks, -speed, speed);
                    }
                }
            }
            else
            {
                if (Math.Abs(dx) > near)
                {
                    // with no prey it slows as it comes to its place
                    float want = Math.Sign(dx) * (target != null ? speed : Math.Min(speed, 1f + Math.Abs(dx) * 0.1f));
                    Projectile.velocity.X += Math.Clamp(want - Projectile.velocity.X, -0.35f, 0.35f);
                }
                else
                {
                    Projectile.velocity.X *= 0.8f;
                }

                Rectangle feet = Feet;
                Vector2 step = Projectile.position + new Vector2((Projectile.width - feet.Width) / 2f, Projectile.height - feet.Height);
                Vector2 from = step;
                Collision.StepUp(ref step, ref Projectile.velocity, feet.Width, feet.Height, ref Projectile.stepSpeed, ref Projectile.gfxOffY);
                Projectile.position += step - from;

                // A wall, or its prey just above: jump.
                bool preyAbove = target != null && target.Bottom.Y < Projectile.Top.Y && Math.Abs(dx) < 160f;

                if (landed && (blocked || preyAbove))
                {
                    Projectile.velocity.Y = -8.5f;
                }

                // a small one jumps for joy; a great one stretches (AnimateBeast)
                if (roams && landed && species.Small == null && errand.Antic is 0 or 24)
                {
                    Projectile.velocity.Y = -4.2f;
                }
            }

            if (roams)
            {
                camp.Elbow(Projectile, Projectile.Size, 0.84f, 0.05f);
            }

            // Not getting anywhere on its own: counts towards flying home.
            // (A wall between it and its place, close by you, is no reason to fly.)
            stuckTimer = target == null && toPlayer > 200f && Math.Abs(dx) > 100f && Math.Abs(Projectile.velocity.X) < 0.5f && landed
                ? stuckTimer + 1
                : 0;
        }

        // The end of a POUNCE (or of the Griffin's SKYFALL): its owner's client makes the shockwave (a
        // projectile, so every client sees its ring and the hits are decided where they should be).
        private void Shockwave(Player player, Vector2 at, float radius)
        {
            if (Projectile.owner != Main.myPlayer)
            {
                return;
            }

            int damage = (int)(Projectile.damage * player.GetModPlayer<BeastTamerPlayer>().FormDamage);

            Projectile.NewProjectile(Projectile.GetSource_FromThis(), at,
                Vector2.Zero, ModContent.ProjectileType<PrimalPounceWave>(), damage, Projectile.knockBack + 3f,
                Projectile.owner, SpeciesIndex, CreatureId, radius);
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
            SummonCampPlayer camp = player.GetModPlayer<SummonCampPlayer>();
            SummonHabit habit = HabitOf(Species);
            roams = Vector2.DistanceSquared(Projectile.Center, player.Center) < 1600f * 1600f && camp.Roam(Projectile, Projectile.Size, habit, out errand);

            if (roams)
            {
                camp.Stroll(Projectile, Projectile.Size, habit, errand);
                return;
            }

            Vector2 idle = camp.Place(Projectile, Projectile.Size, 30f);

            if (Vector2.DistanceSquared(Projectile.Center, idle) > 1600f * 1600f)
            {
                Projectile.Center = idle;
                Projectile.velocity = Vector2.Zero;
                return;
            }

            // quick from far away, slowing as it arrives
            Vector2 way = (idle - Projectile.Center) * 0.2f;
            float top = Math.Max(speed, player.velocity.Length() + 4f);

            if (way.LengthSquared() > top * top)
            {
                way = Vector2.Normalize(way) * top;
            }

            Projectile.velocity = Vector2.Lerp(Projectile.velocity, way, 2.5f / inertia);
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

        // What of it the ground stops: all of a vanilla creature, the legs of a great beast (its head and its tail pass over
        // steps and walls, as the wild one's).
        private Rectangle Feet
        {
            get
            {
                int width = Species?.Small != null ? Math.Min(Projectile.width, 44) : Projectile.width;
                int height = Species?.Small != null ? Math.Min(Projectile.height, 48) : Projectile.height;
                return new Rectangle((int)Projectile.Center.X - width / 2, (int)Projectile.Bottom.Y - height, width, height);
            }
        }

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            fallThrough = this.fallThrough;

            if (Species?.Small != null)
            {
                Rectangle feet = Feet;
                width = feet.Width;
                height = feet.Height;
                hitboxCenterFrac = new Vector2(0.5f, 1f - Projectile.height / (2f * feet.Height));
            }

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

            // The PRIMAL FORM hits harder and knocks its prey back (BeastTamerPlayer.FormDamage).
            if (Primal)
            {
                var tamer = Main.player[Projectile.owner].GetModPlayer<BeastTamerPlayer>();
                modifiers.SourceDamage *= tamer.FormDamage;
                modifiers.Knockback.Flat += tamer.FormKnockback;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) =>
            CreatureStruck(Projectile.owner, CreatureId, Species, target, damageDone,
                frenzy: Primal && Species?.Family == TameFamily.Swimmer);

        // What a creature's blow does, with its body or with a shot (TamedShotGlobalProjectile) or
        // its shockwave (PrimalPounceWave): its species' wound or chill, and -- on its owner's
        // client -- experience (step 2) and, for a Beast Tamer, the BEAST WOUND that fills Ferocity
        // (step 4). A dummy, a critter or a statue's spawn teaches it nothing.
        public static void CreatureStruck(int owner, int creatureId, TameSpecies species, NPC target, int damageDone,
            bool frenzy = false)
        {
            if (species == null)
            {
                return;
            }

            if (owner == Main.myPlayer && !target.friendly &&
                Main.player[owner].GetModPlayer<BeastTamerPlayer>().IsActiveBeastTamer())
            {
                Bite(owner, target, frenzy);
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

        // A Beast Tamer's creature BITES: its blow opens the beast wound (BleedGlobalNPC, 6 a
        // second), or deepens the one its prey already bleeds from you, up to a ceiling. A FRENZY
        // (the Shark in its form) cuts twice as deep. Called on the owner's client only; the wound
        // reaches the server through OpenBeastWound. Nothing is sent when it is already as deep as
        // it gets.
        private static void Bite(int owner, NPC target, bool frenzy)
        {
            NPC body = target.realLife >= 0 && target.realLife < Main.maxNPCs && Main.npc[target.realLife].active
                ? Main.npc[target.realLife]
                : target;

            var bleed = body.GetGlobalNPC<BleedGlobalNPC>();
            int depth = frenzy ? PrimalFormRules.FrenzyWoundMult : 1;
            int open = bleed.BleedTimer > 0 && bleed.BeastWound && bleed.BleedOwner == owner ? bleed.BleedTimer : 0;
            int ticks = open > 0
                ? Math.Min(open + PrimalFormRules.WoundStepTicks * depth, PrimalFormRules.WoundMaxTicks * depth)
                : PrimalFormRules.WoundTicks * depth;

            if (ticks > open)
            {
                BleedGlobalNPC.OpenBeastWound(ModContent.GetInstance<ETERNIA.ETERNIA>(), target, owner, ticks);
            }
        }

        // --- Looking like itself ------------------------------------------------------------------

        private void Turn(TameSpecies species, NPC target)
        {
            if (species.Family == TameFamily.Shooter && target != null)
            {
                Projectile.spriteDirection = target.Center.X > Projectile.Center.X ? 1 : -1;
            }
            else if (roams && errand.Stays)
            {
                Projectile.spriteDirection = errand.Look;
            }
            else if (Math.Abs(Projectile.velocity.X) > 0.2f)
            {
                Projectile.spriteDirection = Projectile.velocity.X > 0f ? 1 : -1;
            }
            else if (target == null)
            {
                // waiting, it looks at you
                Projectile.spriteDirection = Main.player[Projectile.owner].Center.X < Projectile.Center.X ? -1 : 1;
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

        // How long a strike shows, and the last ticks before a shot, when it gathers itself.
        private const int StrikeShown = 16;
        private const int GatherShown = 14;
        private int shotsFired;

        // A great beast strikes when it shoots, swoops or pounces, and bites what it touches.
        private bool AnimateBeast(TameSpecies species, NPC target)
        {
            if (species.Small == null)
            {
                return false;
            }

            if (strikeTimer > 0)
            {
                strikeTimer--;
            }
            else if (target != null && Projectile.Hitbox.Intersects(target.Hitbox))
            {
                strikeTimer = TamingRules.ContactHitCooldown;
            }

            int every = species.Shot > 0 ? Primal ? species.PrimalShotTicks : species.ShotTicks : 0;

            if (swoopTimer > 0 || pouncing || strikeTimer > 0)
            {
                Projectile.frame = BeastSheet.StrikeFrame + strikeTimer / 8 % 2;
                return true;
            }

            // it stretches: on its feet, with nothing to hunt
            if (every > 0 && shotClock > every - GatherShown || roams && species.Family == TameFamily.Walker && errand.Antic is >= 0 and < StretchTicks)
            {
                Projectile.frame = BeastSheet.GatherFrame;
                return true;
            }

            return false;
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

            // (a stroll is half as fast as a run, and so are its legs)
            if (++Projectile.frameCounter >= species.AnimTicks * (roams && walker ? 2 : 1))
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

            // A vanilla sheet is loaded on demand; the mod's own creatures are loaded with the mod.
            if (npcType < NPCID.Count)
            {
                Main.instance.LoadNPC(npcType);
            }

            // A great beast: its own sheet, the small one or, in its PRIMAL FORM, the wild one's.
            BeastSheet sheet = Sheet;
            Texture2D texture = sheet?.Texture ?? TextureAssets.Npc[npcType].Value;
            int frames = sheet != null ? BeastSheet.Frames : Math.Max(1, Main.npcFrameCount[npcType]);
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

            float scale = Projectile.scale;

            // Walkers stand on their feet (the sheet's bottom on the hitbox's, as the game draws
            // NPCs); everything else is centred, so it turns about its middle.
            Vector2 position = species.Family == TameFamily.Walker && !FlyingHome
                ? new Vector2(Projectile.Center.X, Projectile.Bottom.Y + (4f - frameHeight / 2f) * scale + Projectile.gfxOffY)
                : Projectile.Center;

            if (sheet != null)
            {
                position = sheet.Middle(Projectile.Bottom) + new Vector2(0f, Projectile.gfxOffY);
            }

            SpriteEffects effects = Projectile.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            Vector2 origin = new Vector2(texture.Width / 2f, frameHeight / 2f);

            if (Primal)
            {
                DrawPrimal(texture, source, origin, position, effects, scale, AuraOf(species), ref color);
            }

            Main.EntitySpriteDraw(texture, position - Main.screenPosition, source, color, Projectile.rotation,
                origin, scale, effects, 0);

            return false;
        }

        // The PRIMAL FORM's look (step 4), under the creature itself: afterimages along its trail,
        // a pulsing outline in its colour (the sheet drawn four times, nudged, unlit and additive),
        // and the creature's own colour pulled toward it.
        private void DrawPrimal(Texture2D texture, Rectangle source, Vector2 origin, Vector2 position,
            SpriteEffects effects, float scale, Color aura, ref Color color)
        {
            Color glow = new Color(aura.R, aura.G, aura.B, 0);
            float pulse = 0.5f + 0.5f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 6f + Projectile.identity);
            Vector2 offset = position - Projectile.Center;
            int trail = ProjectileID.Sets.TrailCacheLength[Type];

            for (int i = trail - 1; i >= 1; i--)
            {
                if (Projectile.oldPos[i] == Vector2.Zero)
                {
                    continue;
                }

                Vector2 at = Projectile.oldPos[i] + Projectile.Size / 2f + offset;
                float fade = 0.35f * (1f - i / (float)trail);

                Main.EntitySpriteDraw(texture, at - Main.screenPosition, source, glow * fade, Projectile.oldRot[i],
                    origin, scale, effects, 0);
            }

            float reach = 2f * scale;
            Color outline = glow * (0.45f + 0.35f * pulse);

            for (int i = 0; i < 4; i++)
            {
                Vector2 nudge = new Vector2(i < 2 ? (i == 0 ? reach : -reach) : 0f, i >= 2 ? (i == 2 ? reach : -reach) : 0f);

                Main.EntitySpriteDraw(texture, position + nudge - Main.screenPosition, source, outline, Projectile.rotation,
                    origin, scale, effects, 0);
            }

            color = Color.Lerp(color, aura, 0.3f + 0.1f * pulse);
        }
    }
}
