using Microsoft.Xna.Framework;
using ReLogic.Content;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.ItemDropRules;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Bosses;

namespace Eternia.Content.NPCs.Bosses
{
    // Shared brain for the Prototype line -- the failed Soul vessels. A three-phase weapon-module
    // machine (sword / plasma / lance / drones / core-vent) whose Soul core is exposed more as it
    // breaks. Each version (01 pre-HM, 02 Hardmode, and a future Omega) is a thin subclass that
    // only tunes numbers and loot through the virtual hooks below; the whole fight lives here so it
    // never has to be copy-pasted.
    //
    // Art: each version has its own body, drawn 1:1, with the Soul core burning in a socket cut
    // into its chest. The designs come from the numbers below rather than being invented next to
    // them -- 01 has no drones and does not vent, so it is the crude asymmetric first attempt with
    // one arm snapped off; 02 spawns drones and vents in phase 2, so it has real vent stacks and
    // drone pods. The socket sits at the sprite centre plus (0,-6), which is where DrawCore puts
    // the glow.
    //
    // This used to borrow the vanilla GOLEM sprite, tinted, with the class Soul gem stuck over the
    // chest -- and BossHeadTexture pointed at that gem too, so the map marker was a gem as well.
    //
    // THE GUNSLINGER'S WINDOW (2026-10-07, the Gunslinger pass; docs/gunslinger-weak-points.md §7):
    // the Core Vent opens the Soul core from its first tick until the ring of bolts. A Gunslinger's
    // bullet in the open core CUTS THE VENT -- no shockwave, no ring -- and the machine stands still a
    // second; every vent cut in the fight leaves the next window a quarter shorter (down to 40%): it
    // learns to cover itself. From the Moon Lord, the hit as the ring touches the core is a
    // COUNTERSHOT. The vent gained 24 ticks of warning for it -- for every class. Under half its life
    // the core itself is a weak point too (Shatter). The window's ticks ride in NPC.ai[2] (synced, and
    // counted down on every machine: a client's copy of the action is not the server's) and the cuts
    // in NPC.ai[3].
    public abstract class PrototypeBoss : ModNPC, IWeakPointBoss
    {
        // The socket: the soul, Core + (0,-6), as a fraction of the half-height
        // (WeakPointProfiles.WorldPosition scales a spot by the hitbox, which is centred on the body).
        private WeakSpot[] weakSpots;

        private float SocketY => -(CoreLift + 6f) / (HitboxHeight / 2f);

        public WeakSpot[] WeakSpots => weakSpots ??= new[]
        {
            new WeakSpot(WeakVerb.Interrupt, 0f, SocketY, 22f, SpotWhen.Always, 1, -1, 0, true),
            new WeakSpot(WeakVerb.Shatter, 0f, SocketY, 20f, SpotWhen.Wounded, 1, -1, 0, false),
        };

        // The vent's warning, its bolts and its end (VentTelegraph ticks later than before).
        private const int VentFirstWave = 20 + WeakPointRules.VentTelegraph;
        private const int VentRing = 32 + WeakPointRules.VentTelegraph;
        private const int VentSecondWave = 44 + WeakPointRules.VentTelegraph;
        private const int VentEnd = 64 + WeakPointRules.VentTelegraph;

        private int stallTimer;

        public bool WindowOpen(int spot, out int ticksLeft)
        {
            ticksLeft = spot == 0 ? (int)NPC.ai[2] : 0;
            return ticksLeft > 0;
        }

        // The vent is cut (on the server, or a single player's machine).
        public void OnWindowHit(int spot, bool countershot)
        {
            if (spot != 0 || action != Action.CoreVent || NPC.ai[2] <= 0f)
            {
                return;
            }

            NPC.ai[2] = 0f;
            NPC.ai[3]++;
            stallTimer = countershot ? WeakPointRules.VentStall * 3 / 2 : WeakPointRules.VentStall;
            NPC.velocity *= 0.2f;
            BeginReposition();
            NPC.netUpdate = true;

            SoundEngine.PlaySound(SoundID.NPCDeath14 with { Volume = 0.6f, Pitch = 0.6f }, Core);
        }
        // --- Per-version tuning -------------------------------------------------------------
        protected virtual int BaseLife => 6000;
        protected virtual int BaseContactDamage => 42;
        protected virtual int Phase3ContactDamage => 64;
        protected virtual int BaseDefense => 20;
        protected virtual int GoldValue => 8;

        // Multiplies every attack's projectile damage and the boss's movement/dash speed.
        protected virtual float ProjectileDamageScale => 1f;
        protected virtual float SpeedScale => 1f;

        // Extra drones per DroneSpawn, and whether the core already vents in phase 2 (Prototype-02+).
        protected virtual int ExtraDrones => 0;
        protected virtual bool VentsInPhase2 => false;

        // The body's colour is in its pixels (tools/gen_prototype.js for 01, gen_prototype02.js for 02). These tints were for the grey
        // placeholder; multiplying the painted body by a blue-grey turned it olive. Healthy draws
        // it as painted; as it breaks it darkens toward each Prototype's own broken colour.
        protected virtual Color TintHealthy => Color.White;
        protected virtual Color TintBroken => new Color(205, 120, 105);
        protected virtual Color CoreColor => new Color(120, 220, 255);

        // How big the body is drawn: its generator lays each one out in units around its
        // soul and scales them (01 at 1, 02 by 1.15); one unit is ArtScale * 2 pixels. The embers
        // are placed in those units, so they leave the parts of the body the sprite shows.
        protected virtual float ArtScale => 1f;

        // How far above the middle of its body its core sits in the art, beyond the 6 px every
        // Prototype shares (texture px). The generator centres each body in its frame and the
        // frame is drawn centred on NPC.Center, so the hitbox -- always centred on NPC.Center --
        // covers the body from head to feet. Everything the fight is built round (where it moves
        // to, aims and shoots from, its light, its bursts, the weak spots, the soul at
        // Core + (0, -6)) is the CORE. Until 2026-12-11 the frame was drawn with the core on
        // NPC.Center, and a 92x112 hitbox round it left the legs and the head unhittable.
        protected virtual float CoreLift => 0f;

        public Vector2 Core => NPC.Center + new Vector2(0f, -CoreLift);

        // Its hitbox, what can be struck: the body from head to feet, not its chains or wing tips
        // (measured on its sheets; each boss sets its own).
        protected virtual int HitboxWidth => 120;
        protected virtual int HitboxHeight => 300;

        // What hurts on contact is smaller: the old box round the core, its chest and hips
        // (ModifyCollisionData). Brushing a dangling foot or the hem of a cape should not hurt like
        // ramming its chest, and the fight's contact keeps the reach it was balanced with.
        private const int ContactWidth = 92;
        private const int ContactHeight = 112;

        // Which colour its shots burn (PrototypeShotColors): it rides in every shot's ai[2].
        protected virtual float ShotColour => PrototypeShotColors.Failed;

        // What its rush leaves behind: 02's sword arcs; 01, which has only claws, overrides it.
        protected virtual int SlashType => ModContent.ProjectileType<PrototypeEnergySlash>();

        // What it throws out to hunt you (PrototypeSeeker): 02's wing blades; 01 overrides it.
        protected virtual int SeekerType => ModContent.ProjectileType<PrototypeDrone>();

        // Whether it lashes its chains at you (PrototypeChainLash): only 01 is still chained.
        protected virtual bool HasChains => false;

        // Where one ember leaves the body, in layout units from the soul, and how it drifts: each
        // Prototype sheds its own (01, violet flames rising; 02, gold dust falling).
        protected abstract void EmberSpot(out Vector2 offset, out Vector2 velocity);

        // The moment phase 3 begins, on top of the burst every Prototype throws: 01's chains snap,
        // 02's halo and gold crack (each boss its own; drawn by every client, nothing on a server).
        protected abstract void BreakApart(Vector2 soul);

        // ITS DEATH, its own (2026-12-11). The killing blow does not end it at once: CheckDead holds
        // it at 1 life and starts the DEATH CLOCK in NPC.ai[1] (synced, and counted on every
        // machine). For DeathTicks it dies its own way -- DeathFx once for every tick on each
        // client, DrawDeath in place of its body, DeathBurst at the end -- and then the server (or
        // single player) strikes the real blow, which drops the loot, marks the kill and reaches
        // every client like any kill.
        protected virtual int DeathTicks => 150;
        protected abstract void DeathFx(int t);
        protected abstract void DrawDeath(SpriteBatch spriteBatch, Texture2D body, Texture2D glow, Rectangle src,
            Vector2 origin, Vector2 pos, Color tint, SpriteEffects fx, int t);
        protected abstract void DeathBurst(Vector2 soul);

        // Where it drifts while it dies (every machine moves it, so it is not left to DeathFx).
        protected virtual Vector2 DeathDrift => Vector2.Zero;

        // What breaks off it when it is hit, and the smoke it dies in.
        protected virtual int ChipDust() => Main.rand.NextBool() ? DustID.GoldCoin : DustID.Bone;
        protected virtual Color DeathSmoke => new Color(70, 60, 50);

        // THE LOOT (2026-12-11, D-059), laid out the way vanilla lays out a boss's (ExampleMod's
        // MinionBossBody; the Bestiary lists it in this order): outside Expert the spoils fall loose,
        // with the mask 1 in 7; in Expert and Master a Treasure Bag drops instead, one per player,
        // holding the same (PrototypeBag asks Spoils() for its own copy). The trophy drops 1 in 10
        // in every mode, the relic in Master alone. Spoils() makes NEW rules every call: a rule
        // belongs to one loot table.
        public const int TrophyChance = 10;
        public const int MaskChance = 7;
        public abstract IItemDropRule[] Spoils();
        public abstract int BagType { get; }
        public abstract int MaskType { get; }
        public abstract int TrophyType { get; }
        public abstract int RelicType { get; }

        // --- AI state (server-authoritative) ------------------------------------------------
        // The server picks every attack; the action, its step and its timer travel to every client
        // in SendExtraAI (2026-12-18, D-070). Until then each client rolled its own attack with its
        // own Main.rand, so its sounds, its pose and its predicted moves were another fight's.
        private enum Action
        {
            Intro,
            Reposition,
            SwordDash,
            PlasmaVolley,
            LanceCharge,
            DroneSpawn,
            CoreVent,
            ChainLash
        }

        // A form's own attacks (PrototypeForm) are numbered from here; the shared core vent keeps its own.
        public const int FormActionBase = 100;
        public const int CoreVentAction = (int)Action.CoreVent;

        // The shared attacks a form's score may use (the chained vessel's: PrototypeChainedForm).
        public const int RushAction = (int)Action.SwordDash;
        public const int VolleyAction = (int)Action.PlasmaVolley;
        public const int LanceAction = (int)Action.LanceCharge;
        public const int SeekersAction = (int)Action.DroneSpawn;
        public const int LashAction = (int)Action.ChainLash;

        // Which form it fights in (D-070): 01's is the class Soul of whoever woke it, 02's all four at once
        // (D-097). Null for the shared fight below, which no boss uses whole any more.
        protected virtual PrototypeForm Form => null;

        private Action action = Action.Intro;
        private int actionTimer;

        // A form's entrance (D-071, PrototypeForm.Arrive): the spot the summoner stood on when it
        // began and the side they faced, written as it begins and sent with the fight's state.
        private Vector2 introSpot;
        private int introSide = 1;

        // While a form makes its entrance (it neither strikes nor can be struck, and keeps the
        // summoner as its target).
        internal bool Arriving => action == Action.Intro && Form != null && !Dying;

        // How much of the body is on the screen: its rarity (EterniaGlobalNPC) shows no more than that.
        internal float BodyOpacity => Arriving ? Form.ArrivalOpacity : 1f;

        // Ticks until its entrance writes its name; 0 when it has none.
        internal int TicksToTitle => Arriving ? System.Math.Max(0, PrototypeForm.TitleTick - actionTimer) : 0;
        private int step;
        private int reps;
        private int phase = 1;
        private int invulnTimer;
        private float coreGlow;

        // The death clock (NPC.ai[1]: 0 alive, then 1 + the ticks it has been dying), the last tick
        // of it this machine has played, and whether this machine has seen the final burst.
        public bool Dying => NPC.ai[1] > 0f;
        private int deathFxTick = -1;
        private bool deathBurstPlayed;

        // Each body sheet is four frames of an idle (what 02 is drawn from, and 01 burns in): the vessel hovers, its
        // soul-flame, cloak and chains sway, its floating shards and hands drift out of step, its
        // lights pulse. FindFrame cycles them; phase 3 runs faster.
        public const int Frames = 4;

        // The afterimages remember this many ticks of position and turn.
        private const int TrailLength = 8;

        // Whoever woke it, and its first target: its entrance is theirs. Brought in some other way (a cheat mod's
        // spawner, a debug command), the closest player stands in for them, so every way in gets its fight
        // (2026-12-19; both Prototypes since D-097: with nobody to look at, 02 left before it had arrived).
        // Runs where it is spawned; the target travels with the boss.
        protected Player FindSummoner(IEntitySource source)
        {
            Player summoner = source is EntitySource_BossSpawn { Target: Player player } ? player : null;

            if (summoner == null && NPC.target >= 0 && NPC.target < Main.maxPlayers && Main.player[NPC.target].active)
            {
                summoner = Main.player[NPC.target];
            }

            if (summoner == null)
            {
                NPC.TargetClosest(false);

                if (NPC.target >= 0 && NPC.target < Main.maxPlayers && Main.player[NPC.target].active)
                {
                    summoner = Main.player[NPC.target];
                }
            }

            if (summoner != null)
            {
                NPC.target = summoner.whoAmI;
            }

            return summoner;
        }

        public override void OnSpawn(IEntitySource source)
        {
            FindSummoner(source);
            NPC.netUpdate = true;
        }

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = Frames;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            NPCID.Sets.MPAllowedEnemies[Type] = true;

            // TrailingMode 3 stores position and rotation every tick into oldPos/oldRot, which are
            // TrailCacheLength long (tModLoader.xml, NPCID.Sets). Vanilla draws nothing with them;
            // DrawAfterimages does.
            NPCID.Sets.TrailCacheLength[Type] = TrailLength;
            NPCID.Sets.TrailingMode[Type] = 3;
        }

        public override void FindFrame(int frameHeight)
        {
            if (Dying)
            {
                return;
            }

            int ticksPerFrame = phase >= 3 ? 5 : 8;

            NPC.frameCounter++;

            if (NPC.frameCounter >= ticksPerFrame)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y = (NPC.frame.Y + frameHeight) % (frameHeight * Frames);
            }
        }

        // No Texture override any more. Each Prototype autoloads its own body from beside
        // its source file, and its BossHeadTexture defaults to "<Texture>_Head_Boss" -- which is
        // exactly what the generator writes. But the default is only a NAME: tModLoader loads
        // and registers that head only for classes marked [AutoloadBossHead], and without the
        // registration the vanilla boss bar (which needs a head index) never draws. So each
        // concrete Prototype carries the attribute. Both used to point at the class Soul icon,
        // so the map marker and the boss bar showed a gem.

        public override void SetDefaults()
        {
            NPC.width = HitboxWidth;
            NPC.height = HitboxHeight;
            NPC.damage = BaseContactDamage;
            NPC.defense = BaseDefense;
            NPC.lifeMax = BaseLife;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.value = Item.buyPrice(gold: GoldValue);
            NPC.boss = true;
            NPC.npcSlots = 10f;
            NPC.aiStyle = -1;
            NPC.lavaImmune = true;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(TrophyType, TrophyChance));

            LeadingConditionRule classic = new LeadingConditionRule(new Conditions.NotExpert());
            classic.OnSuccess(ItemDropRule.Common(MaskType, MaskChance));
            foreach (IItemDropRule rule in Spoils())
            {
                classic.OnSuccess(rule);
            }

            npcLoot.Add(classic);
            npcLoot.Add(ItemDropRule.BossBag(BagType));
            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(RelicType));
        }

        // Contact damage comes from the box round its core alone (called on the server and clients).
        public override bool ModifyCollisionData(Rectangle victimHitbox, ref int immunityCooldownSlot,
            ref MultipliableFloat damageMultiplier, ref Rectangle npcHitbox)
        {
            npcHitbox = new Rectangle((int)Core.X - ContactWidth / 2, (int)Core.Y - ContactHeight / 2, ContactWidth, ContactHeight);
            return true;
        }

        // The world remembers the kill (OnKill runs on the authority alone): the flag Boss
        // Checklist reads, saved with the world and sent to every client.
        public override void OnKill() => Systems.EterniaDownedBosses.MarkBeaten(Type);

        // The killing blow starts its death instead of ending it (called on the server and on
        // clients). It dies for real only once the clock has run out, or -- on a client -- when the
        // server's final blow arrives (an InstantKill, HitEffect notes it).
        public override bool CheckDead()
        {
            if (NPC.ai[1] > DeathTicks || finalBlowArrived)
            {
                return true;
            }

            if (!Dying)
            {
                NPC.ai[1] = 1f;
                NPC.velocity *= 0.3f;

                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    NPC.netUpdate = true;
                }
            }

            NPC.life = 1;
            NPC.dontTakeDamage = true;
            NPC.damage = 0;
            return false;
        }

        private bool finalBlowArrived;

        // While it dies, its debuffs stop eating at it (no damage numbers over the death).
        public override void UpdateLifeRegen(ref int damage)
        {
            if (Dying)
            {
                NPC.lifeRegen = 0;
                damage = 0;
            }
        }

        // ==============================================================================
        // AI
        // ==============================================================================

        // What a form reads and drives of the fight (PrototypeForm). Only forms use these.
        internal PrototypeForm CurrentForm => Form;
        internal int Phase => phase;
        internal int ActionTimer => actionTimer;
        internal int CurrentAction => (int)action;
        internal int Step => step;
        internal int Reps { get => reps; set => reps = value; }
        internal float DamageScale => ProjectileDamageScale;
        internal float Speed => SpeedScale;
        internal float Colour => ShotColour;
        internal Color Light => CoreColor;
        internal float Glow => coreGlow;
        internal float Health => LifeFraction;
        internal void Next(int nextStep) => StepTo(nextStep);
        internal void Done() => BeginReposition();
        internal void Move(Vector2 target, float maxSpeed, float accel) => MoveToward(target, maxSpeed, accel);
        internal static int Damage(int baseDamage) => ScaledDamage(baseDamage);

        // Its body in pieces (D-079): its form's. Null for a boss drawn from one sheet. (Rig: the skeleton of
        // 01's vessels, with their wrists and shackles; null for 02, whose body is PrototypeWholeRig.)
        internal PrototypeBody Skeleton => Form?.Skeleton;
        internal PrototypeRig Rig => Form?.Rig;

        // How many ticks of its death the pieces last: then the sheet of the whole body takes over, burning.
        internal const int RigHolds = 40;

        // The second it stands changing phase, on every machine.
        internal bool Turning => invulnTimer > 0;

        public override void AI()
        {
            Think();

            PrototypeBody rig = Skeleton;
            rig?.Relax();

            if (rig != null)
            {
                Stand(rig);
            }

            // A body in pieces leans at the waist, not as a board.
            if (rig != null)
            {
                NPC.rotation = 0f;
            }

            Form?.Update();
            rig?.Tick();
        }

        // It stands on the ground (D-079). It flies and passes through everything, but where its feet would
        // sink into the floor under it, it is lifted until it is on them -- at the height its pose needs, so
        // it crouches, lunges and kneels ON the ground. Every machine works it out from the same tiles. A
        // body whose core is itself inside the rock (it is crossing a hill) is left alone.
        private void Stand(PrototypeBody rig)
        {
            if (Dying || Arriving)
            {
                return;
            }

            int i = (int)(Core.X / 16f);
            int top = (int)(Core.Y / 16f);

            if (!WorldGen.InWorld(i, top, 30) || WorldGen.SolidTile(i, top))
            {
                return;
            }

            float stance = Form.Stance;

            for (int j = top; j < top + 16; j++)
            {
                Tile tile = Framing.GetTileSafely(i, j);

                if (!WorldGen.SolidTile(i, j) && !(tile.HasTile && Main.tileSolidTop[tile.TileType]))
                {
                    continue;
                }

                // How far it may still drop before its feet touch (negative: they are under the floor).
                float room = j * 16f - stance - Core.Y;

                if (NPC.velocity.Y > room)
                {
                    NPC.velocity.Y = System.Math.Max(room, -9f);
                }

                rig.Grounded = room < 14f;
                return;
            }
        }

        private void Think()
        {
            if (Dying)
            {
                DoDeath();
                return;
            }

            // A form's entrance is the summoner's: it keeps them as its target until it ends.
            if (!Arriving)
            {
                NPC.TargetClosest();
            }

            Player player = Main.player[NPC.target];

            if (!player.active || player.dead)
            {
                Despawn();
                return;
            }

            if (Form == null || !Form.HoldsFacing)
            {
                NPC.spriteDirection = player.Center.X > Core.X ? 1 : -1;
            }
            NPC.rotation = MathHelper.Clamp(NPC.velocity.X * 0.02f, -0.25f, 0.25f);

            coreGlow = 0.3f + (1f - LifeFraction) * 0.7f;

            // Hidden while the ritual runs, it gives off no light and sheds nothing.
            if (!Arriving || Form.ArrivalOpacity > 0f)
            {
                Lighting.AddLight(Core, CoreColor.ToVector3() * (0.9f * coreGlow));
                SoulFx();
            }

            // The Core Vent's window, counted down on every machine; the core flares while it is open.
            if (NPC.ai[2] > 0f)
            {
                NPC.ai[2]--;
                VentFlare();
            }

            UpdatePhase(player);

            if (invulnTimer > 0)
            {
                invulnTimer--;
                NPC.dontTakeDamage = true;
                NPC.velocity *= 0.9f;
                actionTimer++;
                return;
            }

            // A cut vent: the machine stands still a moment.
            if (stallTimer > 0)
            {
                stallTimer--;
                NPC.velocity *= 0.85f;
                VentSparks();
                return;
            }

            NPC.dontTakeDamage = false;

            NPC.defense = phase == 1 ? BaseDefense : phase == 2 ? BaseDefense * 7 / 10 : BaseDefense * 3 / 10;
            NPC.damage = phase == 3 ? Phase3ContactDamage : BaseContactDamage;

            switch (action)
            {
                case Action.Intro: DoIntro(player); break;
                case Action.Reposition: DoReposition(player); break;
                case Action.SwordDash: DoSwordDash(player); break;
                case Action.PlasmaVolley: DoPlasmaVolley(player); break;
                case Action.LanceCharge: DoLanceCharge(player); break;
                case Action.DroneSpawn: DoDroneSpawn(player); break;
                case Action.CoreVent: DoCoreVent(player); break;
                case Action.ChainLash: DoChainLash(player); break;

                default:
                    if ((int)action == PrototypeForm.BreatherAction && Form != null)
                    {
                        Form.Breathe();
                    }
                    else if ((int)action >= FormActionBase && Form != null)
                    {
                        Form.Act((int)action - FormActionBase, player);
                    }
                    else
                    {
                        BeginReposition();
                    }

                    break;
            }

            actionTimer++;
        }

        private float LifeFraction =>
            NPC.lifeMax <= 0 ? 0f : MathHelper.Clamp(NPC.life / (float)NPC.lifeMax, 0f, 1f);

        private void UpdatePhase(Player player)
        {
            int newPhase =
                LifeFraction > 0.70f ? 1 :
                LifeFraction > 0.35f ? 2 : 3;

            if (newPhase > phase)
            {
                phase = newPhase;
                OnPhaseChange(player);
            }
        }

        private void OnPhaseChange(Player player)
        {
            invulnTimer = 60;
            action = Action.Reposition;
            actionTimer = 0;
            step = 0;
            NPC.netUpdate = true; // phase flip -- resync state for MP clients

            SoundEngine.PlaySound(SoundID.Roar, Core);
            SoundEngine.PlaySound(SoundID.Item122, Core);

            if (!Main.dedServ)
            {
                Main.instance.CameraModifiers.Add(
                    new PunchCameraModifier(
                        Core, Main.rand.NextVector2Unit(),
                        14f, 6f, 22, 1600f, "PrototypePhase"));
            }

            // The vessel cracks further open: a flash in the window, a ring of its light thrown out,
            // sparks, and motes rising. Its own particles, in its own colour (they do nothing on a
            // server).
            Vector2 soul = Core + new Vector2(0f, -6f);
            ParticleBursts.Flash(soul, CoreColor, 2, 8, 20);
            ParticleBursts.Ring(soul, CoreColor, 24f, 320f, 30, 3);
            ParticleBursts.Sparks(soul, CoreColor, 40, 12f, 30);
            ParticleBursts.Motes(soul, Color.White, 20, 50f, 50);

            if (phase == 3 && !Main.dedServ && (Form == null || !Form.BreakApart(soul)))
            {
                BreakApart(soul);
            }

            if (phase == 3 && Main.netMode != NetmodeID.MultiplayerClient)
            {
                Projectile.NewProjectile(
                    NPC.GetSource_FromAI(), Core, Vector2.Zero,
                    ModContent.ProjectileType<PrototypeShockwave>(),
                    ScaledDamage((int)(28 * ProjectileDamageScale)), 0f, Main.myPlayer, 0f, 0f, ShotColour);
            }
        }

        private void DoIntro(Player player)
        {
            // A form makes its own entrance (D-071); the shared fight keeps the old one.
            if (Form != null)
            {
                DoArrival(player);
                return;
            }

            MoveToward(player.Center + new Vector2(0f, -240f), 8f, 0.25f);

            if (actionTimer == 6)
            {
                SoundEngine.PlaySound(SoundID.Roar, Core);
            }

            if (actionTimer > 70)
            {
                BeginReposition();
            }
        }

        // The form's entrance (PrototypeForm.Arrive), on every machine: four seconds in which it
        // neither strikes nor can be struck, then the fight.
        private void DoArrival(Player summoner)
        {
            // Where the summoner stood as it began (the server's spot arrives with the fight's state
            // and replaces a client's own guess).
            if (actionTimer == 0 || introSpot == Vector2.Zero)
            {
                introSpot = summoner.Center;
                introSide = summoner.direction >= 0 ? 1 : -1;

                if (actionTimer == 0)
                {
                    Mod.Logger.Info($"{Name}: its entrance begins (form {NPC.ai[0]})");
                }

                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    NPC.netUpdate = true;
                }
            }

            NPC.dontTakeDamage = true;
            NPC.damage = 0;

            Form.Arrive(summoner, actionTimer, introSpot, introSide);

            if (actionTimer >= PrototypeForm.ArrivalTicks)
            {
                BeginReposition();
            }
        }

        private void DoReposition(Player player)
        {
            // A form waits where and as long as its class would (the Warrior stays close and short).
            if (Form != null && Form.Reposition(player, phase, out Vector2 spot, out float pace, out int wait))
            {
                MoveToward(spot, pace, 0.3f);

                // Inside a phrase the next attack comes at once; after a breather it takes its time (D-079).
                if (actionTimer > (Form.MidPhrase ? wait * 2 / 5 : wait))
                {
                    ChooseAttack();
                }

                return;
            }

            float side = Core.X < player.Center.X ? 1f : -1f;

            // Phase 1 keeps more distance and holds it longer between attacks, so the player gets
            // a beat to reposition instead of a machine that never leaves their side.
            Vector2 anchor = player.Center + new Vector2(side * (phase == 1 ? 360f : 300f), -180f);

            MoveToward(anchor, (phase == 3 ? 13f : phase == 2 ? 11f : 9f) * SpeedScale, 0.3f);

            int hover = phase == 3 ? 26 : phase == 2 ? 36 : 64;

            if (actionTimer > hover)
            {
                ChooseAttack();
            }
        }

        private void ChooseAttack()
        {
            // Only the server (or a single player) picks; a client waits for the pick to arrive in
            // SendExtraAI.
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            // A form plays its score (PrototypeForm.NextAttack): the next attack of the phrase, or the breather
            // that closes it.
            if (Form != null)
            {
                action = (Action)Form.NextAttack(phase);
                actionTimer = 0;
                step = 0;
                reps = 0;
                NPC.netUpdate = true;
                return;
            }

            System.Collections.Generic.List<Action> pool =
                new System.Collections.Generic.List<Action>
                {
                    Action.SwordDash, Action.PlasmaVolley, Action.LanceCharge
                };

            // Two of the three phase-1 attacks are charges THROUGH the player, so two thirds of
            // the fight was the boss on top of you (the owner: "se acerca demasiado al personaje
            // muchas veces"). A second volley entry makes phase 1 half ranged; phases 2 and 3
            // re-tilt toward the charges on purpose.
            // 01 is still chained: its second ranged attack is the chain lash, in every phase.
            if (phase == 1)
            {
                pool.Add(HasChains ? Action.ChainLash : Action.PlasmaVolley);
            }
            else if (HasChains)
            {
                pool.Add(Action.ChainLash);
            }

            if (phase >= 2)
            {
                pool.Add(Action.DroneSpawn);
                pool.Add(Action.SwordDash);
            }

            if (phase >= 3 || (phase >= 2 && VentsInPhase2))
            {
                pool.Add(Action.CoreVent);
            }

            if (phase >= 3)
            {
                pool.Add(Action.LanceCharge);
            }

            Action next;

            do
            {
                next = pool[Main.rand.Next(pool.Count)];
            }
            while (next == action && pool.Count > 1);

            action = next;
            actionTimer = 0;
            step = 0;
            reps = 0;
            NPC.netUpdate = true;
        }

        private void DoSwordDash(Player player)
        {
            int dashCount = phase == 3 ? 4 : phase == 2 ? 3 : 2;

            switch (step)
            {
                case 0:
                    // Wind up from a stand-off spot beside the player, not by drifting onto
                    // them: the creep toward player.Center meant the machine was already in
                    // your face before the dash even started.
                    float windSide = Core.X < player.Center.X ? -1f : 1f;
                    MoveToward(player.Center + new Vector2(windSide * 200f, -70f), 6f, 0.25f);
                    NPC.velocity *= 0.85f;

                    // Phase 1 is the phase you learn the fight in: a longer wind-up and a
                    // slower dash than the later phases. The owner's 2026-09-12 playtest --
                    // "se mueve demasiado para ser pre-hardmode" -- had 21 px/tick from the
                    // first swing, which is Duke Fishron territory.
                    if (actionTimer > (phase == 3 ? 10 : phase == 2 ? 16 : 22))
                    {
                        Vector2 dir = (player.Center - Core).SafeNormalize(Vector2.UnitX);
                        NPC.velocity = dir * (phase == 3 ? 26f : phase == 2 ? 21f : 18f) * SpeedScale;
                        NPC.netUpdate = true; // sharp velocity change -- sync it for MP clients
                        SoundEngine.PlaySound(SoundID.Item71, Core);
                        StepTo(1);
                    }

                    break;

                case 1:
                    if (actionTimer % 5 == 0 && Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        Projectile.NewProjectile(
                            NPC.GetSource_FromAI(), Core, NPC.velocity * 0.25f,
                            SlashType,
                            ScaledDamage((int)(22 * ProjectileDamageScale)), 4f, Main.myPlayer, 0f, 0f, ShotColour);
                    }

                    if (actionTimer > 16)
                    {
                        StepTo(2);
                    }

                    break;

                case 2:
                    NPC.velocity *= 0.9f;

                    if (actionTimer > 10)
                    {
                        reps++;

                        if (reps >= dashCount)
                        {
                            BeginReposition();
                        }
                        else
                        {
                            StepTo(0);
                        }
                    }

                    break;
            }
        }

        private void DoPlasmaVolley(Player player)
        {
            int volleys = phase == 3 ? 4 : 3;
            int shots = phase == 3 ? 7 : phase == 2 ? 5 : 3;
            int cadence = phase == 3 ? 16 : 22;

            float side = Core.X < player.Center.X ? 1f : -1f;
            MoveToward(player.Center + new Vector2(side * 320f, -120f), 7f * SpeedScale, 0.2f);

            if (actionTimer % cadence == cadence - 1)
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Vector2 baseDir = (player.Center - Core).SafeNormalize(Vector2.UnitY);
                    float spread = MathHelper.ToRadians(shots * 4f);

                    for (int i = 0; i < shots; i++)
                    {
                        float lerp = shots == 1 ? 0.5f : i / (float)(shots - 1);
                        float angle = MathHelper.Lerp(-spread, spread, lerp);
                        Vector2 vel = baseDir.RotatedBy(angle) * (phase == 3 ? 9f : 7.5f);

                        Projectile.NewProjectile(
                            NPC.GetSource_FromAI(), Core, vel,
                            ModContent.ProjectileType<PrototypePlasmaBolt>(),
                            ScaledDamage((int)(20 * ProjectileDamageScale)), 2f, Main.myPlayer, 0f, 0f, ShotColour);
                    }
                }

                SoundEngine.PlaySound(SoundID.Item33, Core);
                step++;

                if (step >= volleys)
                {
                    BeginReposition();
                }
            }
        }

        private void DoLanceCharge(Player player)
        {
            switch (step)
            {
                case 0:
                    Vector2 lineUp =
                        new Vector2(
                            Core.X < player.Center.X ? player.Center.X - 480f : player.Center.X + 480f,
                            player.Center.Y);

                    MoveToward(lineUp, 15f * SpeedScale, 0.5f);

                    if (actionTimer > (phase == 3 ? 22 : 30) ||
                        (System.Math.Abs(Core.Y - player.Center.Y) < 30f && actionTimer > 14))
                    {
                        float dir = player.Center.X > Core.X ? 1f : -1f;
                        NPC.velocity = new Vector2(dir * (phase == 3 ? 33f : phase == 2 ? 27f : 22f) * SpeedScale, 0f);
                        NPC.netUpdate = true; // sharp velocity change -- sync it for MP clients
                        SoundEngine.PlaySound(SoundID.Item122, Core);
                        StepTo(1);
                    }

                    break;

                case 1:
                    if (actionTimer % 4 == 0 && Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        for (int s = -1; s <= 1; s += 2)
                        {
                            Projectile.NewProjectile(
                                NPC.GetSource_FromAI(), Core, new Vector2(0f, s * 5f),
                                ModContent.ProjectileType<PrototypePlasmaBolt>(),
                                ScaledDamage((int)(18 * ProjectileDamageScale)), 1f, Main.myPlayer, 0f, 0f, ShotColour);
                        }
                    }

                    if (actionTimer > 34)
                    {
                        BeginReposition();
                    }

                    break;
            }
        }

        private void DoDroneSpawn(Player player)
        {
            MoveToward(player.Center + new Vector2(0f, -260f), 8f * SpeedScale, 0.25f);

            int droneCount = (phase == 3 ? 5 : 3) + ExtraDrones;

            if (actionTimer % 12 == 11 && step < droneCount)
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Vector2 vel = Main.rand.NextVector2Circular(4f, 4f);

                    Projectile.NewProjectile(
                        NPC.GetSource_FromAI(),
                        Core + Main.rand.NextVector2Circular(40f, 40f), vel,
                        SeekerType,
                        ScaledDamage((int)(24 * ProjectileDamageScale)), 2f, Main.myPlayer, 0f, 0f, ShotColour);
                }

                SoundEngine.PlaySound(SoundID.Item92, Core);
                step++;
            }

            if (step >= droneCount && actionTimer % 12 == 0)
            {
                BeginReposition();
            }
        }

        // The chain lash (01 only): it stands off, then lashes its chains along fixed lines --
        // one in phase 1, two in phase 2, three in phase 3 -- each warned by a flickering line
        // first (PrototypeChainLash). It hangs still while they fly, then moves on.
        private void DoChainLash(Player player)
        {
            const int throwAt = 24;

            if (actionTimer < throwAt)
            {
                // Back off to lashing range, beside and above the player, not on top of them.
                float side = Core.X < player.Center.X ? -1f : 1f;
                MoveToward(player.Center + new Vector2(side * 300f, -160f), 7f * SpeedScale, 0.25f);
                return;
            }

            NPC.velocity *= 0.85f;

            if (actionTimer == throwAt)
            {
                int lashes = phase == 3 ? 3 : phase == 2 ? 2 : 1;

                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    float aim = (player.Center - Core).ToRotation();
                    Vector2 shackle = PrototypeChainLash.AnchorOf(NPC, aim);
                    aim = (player.Center - shackle).ToRotation();

                    for (int i = 0; i < lashes; i++)
                    {
                        float spread = lashes == 1 ? 0f : MathHelper.Lerp(-0.32f, 0.32f, i / (float)(lashes - 1));

                        Projectile.NewProjectile(
                            NPC.GetSource_FromAI(), shackle, Vector2.Zero,
                            ModContent.ProjectileType<PrototypeChainLash>(),
                            ScaledDamage((int)(24 * ProjectileDamageScale)), 3f, Main.myPlayer, aim + spread, NPC.whoAmI, ShotColour);
                    }
                }

                SoundEngine.PlaySound(SoundID.Grab with { Pitch = -0.4f }, Core);
            }

            if (actionTimer > throwAt + PrototypeChainLash.Lifetime)
            {
                BeginReposition();
            }
        }

        private void DoCoreVent(Player player)
        {
            NPC.velocity *= 0.9f;

            // The core opens: the window runs until the ring, a quarter shorter for every vent cut. (The
            // first tick of an action reads 1: ChooseAttack sets 0 and the AI counts it up the same tick.)
            if (actionTimer == 1)
            {
                NPC.ai[2] = (int)((VentRing - 1) * WeakPointRules.VentWindowShare((int)NPC.ai[3]));
                NPC.netUpdate = true;
                SoundEngine.PlaySound(SoundID.Item13 with { Volume = 0.7f, Pitch = -0.3f }, Core);
            }

            if (actionTimer == VentFirstWave || actionTimer == VentSecondWave)
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Projectile.NewProjectile(
                        NPC.GetSource_FromAI(), Core, Vector2.Zero,
                        ModContent.ProjectileType<PrototypeShockwave>(),
                        ScaledDamage((int)(30 * ProjectileDamageScale)), 0f, Main.myPlayer, 0f, 0f, ShotColour);
                }

                SoundEngine.PlaySound(SoundID.Item14, Core);
            }

            if (actionTimer == VentRing && Main.netMode != NetmodeID.MultiplayerClient)
            {
                const int spokes = 14;

                for (int i = 0; i < spokes; i++)
                {
                    Vector2 vel = (MathHelper.TwoPi * i / spokes).ToRotationVector2() * 7f;

                    Projectile.NewProjectile(
                        NPC.GetSource_FromAI(), Core, vel,
                        ModContent.ProjectileType<PrototypePlasmaBolt>(),
                        ScaledDamage((int)(22 * ProjectileDamageScale)), 2f, Main.myPlayer, 0f, 0f, ShotColour);
                }
            }

            if (actionTimer > VentEnd)
            {
                BeginReposition();
            }
        }

        private void BeginReposition()
        {
            action = Action.Reposition;
            actionTimer = 0;
            step = 0;
            reps = 0;
            NPC.netUpdate = true;
        }

        private void StepTo(int next)
        {
            step = next;
            actionTimer = 0;
            NPC.netUpdate = true;
        }

        // The fight's state, from the server to every client (2026-12-18): the action, its step,
        // its timer and its repeats, then what the form's attacks need (a locked aim, a landing
        // spot) behind its length, so a client that has not met the form yet skips it cleanly.
        public override void SendExtraAI(System.IO.BinaryWriter writer)
        {
            writer.Write((int)action);
            writer.Write(actionTimer);
            writer.Write((byte)step);
            writer.Write((byte)reps);
            writer.Write(introSpot.X);
            writer.Write(introSpot.Y);
            writer.Write((sbyte)introSide);

            if (Form == null)
            {
                writer.Write((ushort)0);
                return;
            }

            using System.IO.MemoryStream buffer = new System.IO.MemoryStream();
            using (System.IO.BinaryWriter formWriter = new System.IO.BinaryWriter(buffer, System.Text.Encoding.UTF8, true))
            {
                Form.Send(formWriter);
            }

            writer.Write((ushort)buffer.Length);
            writer.Write(buffer.GetBuffer(), 0, (int)buffer.Length);
        }

        public override void ReceiveExtraAI(System.IO.BinaryReader reader)
        {
            action = (Action)reader.ReadInt32();
            actionTimer = reader.ReadInt32();
            step = reader.ReadByte();
            reps = reader.ReadByte();
            introSpot = new Vector2(reader.ReadSingle(), reader.ReadSingle());
            introSide = reader.ReadSByte() >= 0 ? 1 : -1;

            int length = reader.ReadUInt16();

            if (length == 0)
            {
                return;
            }

            byte[] bytes = reader.ReadBytes(length);

            if (Form != null)
            {
                using System.IO.BinaryReader formReader = new System.IO.BinaryReader(new System.IO.MemoryStream(bytes));
                Form.Receive(formReader);
            }
        }

        private void MoveToward(Vector2 target, float maxSpeed, float accel)
        {
            Vector2 delta = target - Core;

            if (delta.Length() > 12f)
            {
                Vector2 dir = delta.SafeNormalize(Vector2.Zero);
                NPC.velocity += dir * accel;

                if (NPC.velocity.Length() > maxSpeed)
                {
                    NPC.velocity = NPC.velocity.SafeNormalize(Vector2.Zero) * maxSpeed;
                }
            }
            else
            {
                NPC.velocity *= 0.88f;
            }
        }

        private static int ScaledDamage(int baseDamage)
        {
            float mult = Main.masterMode ? 1.5f : Main.expertMode ? 1.2f : 1f;
            return (int)(baseDamage * mult);
        }

        // The soul-fire it sheds, every tick on every client: embers leave the body where
        // EmberSpot says and stay where they were shed (so a charge leaves a wake), and motes leak
        // up out of the soul -- more of both as it breaks. Visual only.
        private void SoulFx()
        {
            if (Main.dedServ)
            {
                return;
            }

            float unit = ArtScale * 2f;
            Vector2 soul = Core + new Vector2(0f, -6f);

            if (Main.rand.NextFloat() < 0.35f + 0.4f * coreGlow)
            {
                EmberSpot(out Vector2 offset, out Vector2 velocity);
                Vector2 at = soul + offset * unit;
                ParticleSystem.Spawn(new PixelParticle(at, velocity, CoreColor, Main.rand.Next(30, 56)) { Drag = 0.97f });
            }

            if (Main.rand.NextFloat() < 0.08f + 0.2f * coreGlow)
            {
                Vector2 at = soul + Main.rand.NextVector2Circular(6f * unit, 8f * unit);
                Vector2 velocity = new Vector2(Main.rand.NextFloat(-0.3f, 0.3f), -Main.rand.NextFloat(0.5f, 1.3f));
                ParticleSystem.Spawn(new PixelParticle(at, velocity, Color.Lerp(CoreColor, Color.White, 0.4f), Main.rand.Next(25, 46)) { Drag = 0.98f });
            }
        }

        // The core flares while the vent's window is open -- the warning every class reads.
        private void VentFlare()
        {
            if (Main.dedServ || !Main.rand.NextBool(2))
            {
                return;
            }

            Vector2 core = Core + new Vector2(0f, -6f);
            Dust d = Dust.NewDustPerfect(core + Main.rand.NextVector2Circular(14f, 14f), DustID.BlueTorch,
                Main.rand.NextVector2Circular(2.5f, 2.5f), 60, CoreColor, 1.6f);
            d.noGravity = true;
        }

        // A cut vent spits sparks from the core while the machine stands.
        private void VentSparks()
        {
            if (Main.dedServ || !Main.rand.NextBool(3))
            {
                return;
            }

            Dust d = Dust.NewDustPerfect(Core + new Vector2(0f, -6f), DustID.Electric,
                Main.rand.NextVector2Circular(4f, 4f), 0, default, 1.1f);
            d.noGravity = true;
        }

        // Every tick of its death, on every machine: it stops, it stops hurting, it burns at full
        // strength; each client plays each tick of the boss's own death once (catching up a tick a
        // sync skipped), and at the end the server or single player strikes the real blow.
        private void DoDeath()
        {
            int t = (int)NPC.ai[1] - 1;
            NPC.ai[1] = t + 2;

            phase = 3;
            coreGlow = 1f;
            NPC.damage = 0;
            NPC.dontTakeDamage = true;
            NPC.velocity = Vector2.Lerp(NPC.velocity, DeathDrift, 0.1f);
            NPC.rotation *= 0.9f;
            Lighting.AddLight(Core, CoreColor.ToVector3() * 1.3f);

            if (!Main.dedServ)
            {
                if (t - deathFxTick > 20)
                {
                    deathFxTick = t - 1;
                }

                while (deathFxTick < System.Math.Min(t, DeathTicks - 1))
                {
                    deathFxTick++;
                    DeathFx(deathFxTick);
                }

                if (t >= DeathTicks && !deathBurstPlayed)
                {
                    deathBurstPlayed = true;
                    FinalBurst();
                }
            }

            if (t >= DeathTicks && Main.netMode != NetmodeID.MultiplayerClient)
            {
                NPC.dontTakeDamage = false;
                NPC.HitInfo hit = new NPC.HitInfo { Damage = NPC.life, InstantKill = true, HideCombatText = true };
                NPC.StrikeNPC(hit);

                if (Main.netMode == NetmodeID.Server)
                {
                    NetMessage.SendStrikeNPC(NPC, hit);
                }
            }
        }

        private void Despawn()
        {
            NPC.velocity.Y -= 0.3f;
            NPC.velocity.X *= 0.98f;
            NPC.EncourageDespawn(10);

            if (NPC.timeLeft > 20)
            {
                NPC.timeLeft = 20;
            }
        }

        // ==============================================================================
        // Draw -- the vessel, its afterimages, its glowing lights, and the Soul in its window
        // ==============================================================================

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            // Its own body, drawn 1:1, in pieces posed by its skeleton (PrototypeRig, D-079; PrototypeWholeRig,
            // D-097); the sheets are for its death and the Codex. This used to borrow the GOLEM'S sprite and scale it up,
            // so both Prototypes were a tinted Golem with a gem on the chest. In phase 3 it is
            // drawn from its PHASE 3 art: 01 unchained, 02's gold cracked.
            bool broken = phase == 3;

            // A form draws from its own sheets (D-070: "Prototype01_Warrior"); the shared fight from
            // the boss's. The form arrives with ai[0], so the sheets are fetched again if it changes.
            if (loadedSheet != SheetName)
            {
                loadedSheet = SheetName;
                bodyAsset = SheetName == Name ? null : ModContent.Request<Texture2D>(
                    "ETERNIA/Content/NPCs/Bosses/" + SheetName, AssetRequestMode.ImmediateLoad);
                glowAsset = brokenAsset = brokenGlowAsset = null;
            }

            if (broken)
            {
                brokenAsset ??= ModContent.Request<Texture2D>(
                    "ETERNIA/Content/NPCs/Bosses/" + SheetName + "_Phase3",
                    AssetRequestMode.ImmediateLoad);
                brokenGlowAsset ??= ModContent.Request<Texture2D>(
                    "ETERNIA/Content/NPCs/Bosses/" + SheetName + "_Phase3_Glow",
                    AssetRequestMode.ImmediateLoad);
            }

            Texture2D body = broken ? brokenAsset.Value : bodyAsset != null ? bodyAsset.Value : TextureAssets.Npc[Type].Value;

            int frames = System.Math.Max(1, Main.npcFrameCount[Type]);
            int frameHeight = body.Height / frames;
            Rectangle src = new Rectangle(0, NPC.frame.Y, body.Width, frameHeight);

            const float scale = 1f;
            Vector2 origin = new Vector2(body.Width / 2f, frameHeight / 2f);
            Vector2 pos = NPC.Center - screenPos + new Vector2(0f, NPC.gfxOffY);

            if (phase == 3)
            {
                pos += Main.rand.NextVector2Circular(2.2f, 2.2f);
            }

            SpriteEffects fx =
                NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            Color tint = Color.Lerp(TintHealthy, TintBroken, 1f - LifeFraction);
            float opacity = MathHelper.Clamp(NPC.Opacity, 0f, 1f);

            glowAsset ??= ModContent.Request<Texture2D>(
                "ETERNIA/Content/NPCs/Bosses/" + SheetName + "_Glow",
                AssetRequestMode.ImmediateLoad);

            Texture2D glow = broken ? brokenGlowAsset.Value : glowAsset.Value;

            drawnFrom = screenPos;

            if (Dying)
            {
                int t = System.Math.Max(0, (int)NPC.ai[1] - 1);
                DrawDeath(spriteBatch, body, glow, src, origin, pos, tint, fx, t);
                Form?.Draw(spriteBatch, screenPos, tint, opacity, t);
                return false;
            }

            // A form's entrance (D-071): the ritual or the arrival behind it, and the body only as
            // much as it has arrived (its Soul lights once it is mostly there).
            if (Arriving)
            {
                Form.DrawEntrance(spriteBatch, screenPos, Main.player[NPC.target], actionTimer, introSpot, introSide);
                opacity *= Form.ArrivalOpacity;

                if (opacity <= 0f)
                {
                    return false;
                }
            }

            if (Skeleton != null)
            {
                DrawInPieces(spriteBatch, screenPos, tint, opacity);
                return false;
            }

            DrawAfterimages(spriteBatch, body, glow, src, origin, screenPos, tint, fx, opacity);

            spriteBatch.Draw(body, pos, src, tint * opacity, NPC.rotation, origin, scale, fx, 0f);

            DrawGlow(spriteBatch, glow, src, origin, pos, fx, opacity);

            if (opacity >= 0.6f)
            {
                DrawCore(spriteBatch, pos);
            }

            Form?.Draw(spriteBatch, screenPos, tint, opacity, -1);

            return false;
        }

        // Where this frame is seen from (a death drawn from the pieces needs it).
        protected Vector2 drawnFrom;

        // How bright its lights burn now.
        private float LightPower => (0.55f + 0.45f * coreGlow) * (0.75f + 0.25f * (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 4f));

        // The body in pieces (D-079): the copies its speed leaves behind it, the body, the soul in its
        // chest, then the weapon and the arm that holds it.
        private void DrawInPieces(SpriteBatch spriteBatch, Vector2 screenPos, Color tint, float opacity)
        {
            PrototypeBody rig = Skeleton;
            rig.Begin(spriteBatch, screenPos, tint, opacity, LightPower);

            float rush = MathHelper.Clamp((NPC.velocity.Length() - 7f) / 9f, 0f, 1f) * opacity;

            for (int i = NPC.oldPos.Length - 1; rush > 0f && i >= 2; i -= 2)
            {
                if (NPC.oldPos[i] != Vector2.Zero)
                {
                    rig.DrawEcho(NPC.oldPos[i] - NPC.position, Additive(CoreColor, 0.3f * rush * (1f - i / (float)NPC.oldPos.Length)));
                }
            }

            Form?.DrawBonds(false, opacity);
            Form?.DrawBehind(spriteBatch, screenPos, tint, opacity);

            // Gone (a blink, the Long Night): only what it left behind is seen.
            if (opacity <= 0f)
            {
                return;
            }

            rig.DrawBody();

            if (opacity >= 0.6f)
            {
                DrawCore(spriteBatch, rig.Soul - screenPos + new Vector2(0f, CoreLift + 6f));
            }

            Form?.Draw(spriteBatch, screenPos, tint, opacity, -1);

            Form?.DrawBonds(true, opacity);
        }

        // The first ticks of its death: the pieces, charring, easing into the stance the burning sheet has.
        protected void DrawDyingPieces(SpriteBatch spriteBatch, Color tint, float power)
        {
            Skeleton.Begin(spriteBatch, drawnFrom, tint, 1f, power);
            Skeleton.DrawBody();
        }

        // The name its sheets go by: its own ("Prototype01"), or its form's ("Prototype01_Warrior").
        protected string SheetName => Form?.Sheet ?? Name;

        private string loadedSheet;
        private Asset<Texture2D> bodyAsset;

        // The sheet of its lights alone (its generator writes "<name>_Glow" beside the body:
        // the Soul, the eyes and their tears, the halo, the runes, the flame), frame for frame.
        private Asset<Texture2D> glowAsset;

        // Its phase 3 sheet and that sheet's lights, the same size and frames as the first.
        private Asset<Texture2D> brokenAsset;
        private Asset<Texture2D> brokenGlowAsset;

        // A colour drawn with no alpha ADDS its light to what is under it (the batch is
        // premultiplied alpha), so the glow brightens the scene instead of painting over it.
        protected static Color Additive(Color color, float strength)
        {
            Color c = color * strength;
            c.A = 0;
            return c;
        }

        // Fading copies of the vessel along its last few positions while it charges: its lights
        // streak in the Soul's colour at every step, and every other step leaves a faint echo of
        // the body (a copy each tick stacked into blinds). Hovering leaves none.
        private void DrawAfterimages(SpriteBatch spriteBatch, Texture2D body, Texture2D glow, Rectangle src,
            Vector2 origin, Vector2 screenPos, Color tint, SpriteEffects fx, float opacity)
        {
            float strength = MathHelper.Clamp((NPC.velocity.Length() - 5f) / 9f, 0f, 1f);

            if (strength <= 0f)
            {
                return;
            }

            Vector2 half = NPC.Size / 2f + new Vector2(0f, NPC.gfxOffY);

            for (int i = NPC.oldPos.Length - 1; i >= 1; i--)
            {
                if (NPC.oldPos[i] == Vector2.Zero)
                {
                    continue;
                }

                float fade = (1f - i / (float)NPC.oldPos.Length) * strength * opacity;
                Vector2 at = NPC.oldPos[i] + half - screenPos;
                float rotation = NPC.oldRot[i];

                if (i % 2 == 0)
                {
                    spriteBatch.Draw(body, at, src, tint * (0.28f * fade), rotation, origin, 1f, fx, 0f);
                }

                spriteBatch.Draw(glow, at, src, Additive(CoreColor, 0.9f * fade), rotation, origin, 1f, fx, 0f);
            }
        }

        // The lights over the body: a soft copy one art pixel out each way (the bloom), then the
        // lights themselves, all pulsing, and brighter as the vessel breaks open.
        private void DrawGlow(SpriteBatch spriteBatch, Texture2D glow, Rectangle src, Vector2 origin,
            Vector2 pos, SpriteEffects fx, float opacity)
        {
            float pulse = 0.75f + 0.25f * (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 4f);
            DrawLights(spriteBatch, glow, src, origin, pos, fx, (0.55f + 0.45f * coreGlow) * pulse * opacity);
        }

        // Its lights at a given power (1 = the brightest a living Prototype shines), with their bloom.
        protected void DrawLights(SpriteBatch spriteBatch, Texture2D glow, Rectangle src, Vector2 origin,
            Vector2 pos, SpriteEffects fx, float power)
        {
            for (int i = 0; i < 4; i++)
            {
                Vector2 step = i == 0 ? new Vector2(2f, 0f) : i == 1 ? new Vector2(-2f, 0f) : i == 2 ? new Vector2(0f, 2f) : new Vector2(0f, -2f);
                spriteBatch.Draw(glow, pos + step, src, Additive(Color.White, 0.25f * power), NPC.rotation, origin, 1f, fx, 0f);
            }

            spriteBatch.Draw(glow, pos, src, Additive(Color.White, 0.7f * power), NPC.rotation, origin, 1f, fx, 0f);
        }

        // The Soul burning in the chest cavity. Its own sprite now: this used to reuse
        // TextureAssets.Npc[Type], which was the Soul gem back when that was also the body.
        // With a real body there, reusing it would have stamped a second boss over the first.
        private static Asset<Texture2D> coreGlowAsset;

        private void DrawCore(SpriteBatch spriteBatch, Vector2 pos)
        {
            float pulse = 0.7f + 0.3f * (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 6f);
            DrawCore(spriteBatch, pos, coreGlow * pulse);
        }

        // The Soul at a given strength: 0 is out, 1 the brightest a living Prototype gets (a death
        // may push it past that).
        protected void DrawCore(SpriteBatch spriteBatch, Vector2 pos, float intensity)
        {
            coreGlowAsset ??= ModContent.Request<Texture2D>(
                "ETERNIA/Content/NPCs/Bosses/PrototypeCore",
                AssetRequestMode.ImmediateLoad);

            Texture2D glow = coreGlowAsset.Value;

            Vector2 coreOrigin = new Vector2(glow.Width / 2f, glow.Height / 2f);
            Vector2 corePos = pos + new Vector2(0f, -CoreLift - 6f);

            for (int i = 0; i < 6; i++)
            {
                float angle = MathHelper.TwoPi * i / 6f + Main.GlobalTimeWrappedHourly;
                Vector2 offset = angle.ToRotationVector2() * (4f + intensity * 8f);

                spriteBatch.Draw(
                    glow, corePos + offset, null, CoreColor * (0.35f * intensity),
                    0f, coreOrigin, 1.1f + intensity, SpriteEffects.None, 0f);
            }

            spriteBatch.Draw(
                glow, corePos, null, Color.White * (0.6f + 0.4f * intensity),
                0f, coreOrigin, 0.8f + intensity * 0.6f, SpriteEffects.None, 0f);
        }

        // A hit chips the vessel and lets a few sparks of its Soul out. HitEffect runs on every
        // machine; the particles do nothing on a server, and the shake is local. The server's final
        // blow (an InstantKill while it is dying) lets a client's CheckDead end it, and plays the
        // final burst there if that client's clock had not yet reached it.
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0 && Dying && hit.InstantKill)
            {
                finalBlowArrived = true;

                if (!Main.dedServ && !deathBurstPlayed)
                {
                    deathBurstPlayed = true;
                    FinalBurst();
                }
            }

            if (Main.dedServ || Dying)
            {
                return;
            }

            Vector2 hitAt = NPC.Center + Main.rand.NextVector2Circular(NPC.width * 0.4f, NPC.height * 0.4f);
            ParticleBursts.Sparks(hitAt, CoreColor, 4, 5f, 18);

            for (int i = 0; i < 4; i++)
            {
                Dust d = Dust.NewDustDirect(
                    NPC.position, NPC.width, NPC.height, ChipDust(),
                    hit.HitDirection * 2f, -1.5f, 0, default, 1f);

                d.noGravity = false;
            }

            // The killing blow: a crack of light as its death begins (the rest is its own).
            if (NPC.life <= 0)
            {
                Vector2 soul = Core + new Vector2(0f, -6f);
                ParticleBursts.Flash(soul, Color.White, 2, 7, 16);
                ParticleBursts.Ring(soul, CoreColor, 16f, 220f, 26, 2);
                Main.instance.CameraModifiers.Add(
                    new PunchCameraModifier(Core, Main.rand.NextVector2Unit(), 10f, 6f, 18, 1600f, "PrototypeDying"));
            }
        }

        // The end of every Prototype: a flash, two rings of light, a storm of sparks, its Soul
        // rising away in motes, smoke, flakes and a hard shake -- and then the boss's own ending.
        private void FinalBurst()
        {
            Vector2 soul = Core + new Vector2(0f, -6f);

            ParticleBursts.Flash(soul, Color.White, 3, 12, 26);
            ParticleBursts.Ring(soul, CoreColor, 30f, 460f, 44, 3);
            ParticleBursts.Ring(soul, Color.White, 10f, 260f, 30, 2);
            ParticleBursts.Sparks(soul, CoreColor, 70, 15f, 40);
            ParticleBursts.Motes(soul, CoreColor, 50, 90f, 80);
            ParticleBursts.Puff(soul, DeathSmoke, 14, 70);

            for (int i = 0; i < 40; i++)
            {
                Dust.NewDustPerfect(
                    soul, ChipDust(),
                    Main.rand.NextVector2Circular(9f, 9f), 0, default, 1.4f);
            }

            Main.instance.CameraModifiers.Add(
                new PunchCameraModifier(
                    Core, Main.rand.NextVector2Unit(),
                    20f, 6f, 30, 2000f, "PrototypeDeath"));

            DeathBurst(soul);
        }
    }
}
