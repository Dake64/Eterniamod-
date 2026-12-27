using System.IO;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Projectiles;
using Eternia.Content.Projectiles.Bosses;

namespace Eternia.Content.NPCs.Bosses
{
    // ONE PROTOTYPE, FOUR BOSSES (D-070, 2026-12-18; docs/prototype01-forms.md). Prototype-01 takes
    // the shape of the class Soul of whoever wakes it -- it copies you -- and fights like that class:
    // its own body and phase 3 sheets, its own attacks and pattern, and whatever it draws over its
    // body (the Warrior's sword arm). What every form shares stays in PrototypeBoss: life, phases,
    // the core and its vent (the Gunslinger's window), the death and the loot.
    //
    // A form is a plain object the boss owns (one per NPC, made when the form is known). The boss
    // hands it the fight through a few hooks:
    //   * Sheet: the name its body sheets go by ("<Sheet>.png", "_Glow", "_Phase3", "_Phase3_Glow");
    //   * Score: its attacks in order, by phase -- phrases of its own attacks (numbered from 0) and the
    //     shared core vent, each phrase ending in a breather (D-079);
    //   * Act: one tick of one of its own attacks;
    //   * Rig: its body, in pieces hung from joints (PrototypeRig), and the pose each attack takes;
    //   * Update / Draw: its pose and what it draws over the body, every tick on every machine;
    //   * Send / Receive: what its attacks need every machine to agree on (a locked aim, a landing
    //     spot), travelling with the boss's own sync.
    //
    // Multiplayer (D-037): the server picks every attack and spawns every shot; the boss's action,
    // step and timer travel in its SendExtraAI, so every client runs the same attack the same way and
    // draws the same pose. A form never spawns a projectile on a client.
    public abstract class PrototypeForm
    {
        protected PrototypeForm(PrototypeBoss boss)
        {
            Boss = boss;
        }

        public PrototypeBoss Boss { get; }

        protected NPC NPC => Boss.NPC;

        // "Prototype01_Warrior": its sheets sit beside the boss's own in Content/NPCs/Bosses.
        public abstract string Sheet { get; }

        // Its body, in pieces hung from joints (D-079).
        public PrototypeRig Rig { get; protected set; }

        // The body the boss poses and draws: that skeleton, or one of its own (PrototypeWholeForm).
        public virtual PrototypeBody Skeleton => Rig;

        // ==========================================================================================
        // THE SCORE (D-079, 2026-12-25; the owner: "mejora el boss prototipo 1, en cuestion de patron
        // de ataques"). It used to pick each attack at random, so nothing led anywhere and there was
        // never a moment that was yours. Now every form plays PHRASES: two to four attacks in an order that
        // flows (each one starts where the last one left you), quick between them, and at the end of each
        // phrase a BREATHER, the same promise every time: it is spent, its core is bare, and it is your
        // turn. A phase plays its phrases round and round, from the first: a fight you can learn.
        // Only the server reads the score; the picked attack travels like any other.
        // ==========================================================================================

        // The phrases of a phase: its own attacks as FormAction(n), the shared vent as
        // PrototypeBoss.CoreVentAction. The breather after each is added by NextAttack.
        protected abstract int[][] Score(int phase);

        // What it does when an attack of its score has no room now (its pack is already full).
        protected virtual int Instead(int attack) => attack;

        private int scorePhase;
        private int phrase;
        private int beat;

        // In the middle of a phrase (the server's own count): the next attack comes sooner.
        public bool MidPhrase => beat > 0;

        public int NextAttack(int phase)
        {
            if (scorePhase != phase)
            {
                scorePhase = phase;
                phrase = beat = 0;
            }

            int[][] score = Score(phase);
            int[] now = score[phrase % score.Length];

            if (beat >= now.Length)
            {
                beat = 0;
                phrase++;
                return BreatherAction;
            }

            return Instead(now[beat++]);
        }

        // ---- the breather --------------------------------------------------------------------------
        // Phases 1 and 2: the chains that held it are still up there. They come down out of the sky, take
        // it by both wrists and hang it with its core bare and no defence, until it tears free. Phase 3:
        // there are no chains left; it doubles over, its own soul-fire pouring out of it.

        public const int BreatherAction = PrototypeBoss.FormActionBase + 99;

        private const int ChainsFall = 14;
        private const int ChainsGone = 16;

        private int HangTicks => Boss.Phase == 1 ? 112 : 92;
        private const int SpentTicks = 88;

        // How high over the floor its core stands (PrototypeBoss.Stand): what its legs need. Hung by its chains
        // its feet leave the ground; a form lowers it for a blow that skims the floor.
        public virtual float Stance => Bound ? Rig.FootDrop + 26f : Rig.FootDrop;

        protected bool Resting => Boss.CurrentAction == BreatherAction && !Boss.Dying;

        // Its wrists are in the chains.
        protected bool Bound => Resting && Boss.Phase < 3 && Boss.ActionTimer >= ChainsFall && Boss.ActionTimer < HangTicks;

        // A form with a breather of its own plays it here (t from 1) and says so.
        protected virtual bool OwnBreath(int t) => false;

        public void Breathe()
        {
            int t = Boss.ActionTimer;
            NPC.defense = 0;

            if (OwnBreath(t))
            {
                return;
            }

            if (Boss.Phase >= 3)
            {
                NPC.velocity *= 0.86f;

                if (t == 1)
                {
                    SoundEngine.PlaySound(SoundID.NPCHit54 with { Pitch = -0.7f, Volume = 0.9f }, Boss.Core);
                }

                if (!Main.dedServ && t % 3 == 0)
                {
                    Vector2 soul = Boss.Core + new Vector2(0f, -6f);
                    ParticleSystem.Spawn(new PixelParticle(soul + Main.rand.NextVector2Circular(12f, 12f),
                        new Vector2(Main.rand.NextFloat(-1.4f, 1.4f), -Main.rand.NextFloat(1f, 3f)), Boss.Light, Main.rand.Next(24, 46)) { Drag = 0.97f });
                }

                if (t >= SpentTicks)
                {
                    Boss.Done();
                }

                return;
            }

            NPC.velocity = t < ChainsFall ? NPC.velocity * 0.8f : new Vector2(0.7f * (float)System.Math.Sin(t * 0.08f), 0f);

            if (t == 1)
            {
                SoundEngine.PlaySound(SoundID.Item153 with { Pitch = -0.6f, Volume = 0.8f }, Boss.Core);
            }
            else if (t == ChainsFall)
            {
                SoundEngine.PlaySound(SoundID.Unlock with { Pitch = -0.6f }, Boss.Core);
                SoundEngine.PlaySound(SoundID.NPCHit4 with { Pitch = -0.4f }, Boss.Core);
                ShackleSparks(14, 6f);
            }
            else if (t > HangTicks - 34 && t < HangTicks && t % 11 == 0)
            {
                // It pulls: the links groan.
                SoundEngine.PlaySound(SoundID.NPCHit4 with { Pitch = -0.7f, Volume = 0.6f }, Boss.Core);
                ShackleSparks(5, 4f);
            }
            else if (t == HangTicks)
            {
                SoundEngine.PlaySound(SoundID.Unlock with { Pitch = -0.2f }, Boss.Core);
                SoundEngine.PlaySound(SoundID.Roar with { Pitch = -0.1f, Volume = 0.8f }, Boss.Core);
                ShackleSparks(26, 9f);

                if (!Main.dedServ)
                {
                    ShotFx.Punch(Boss.Core, 7f, 16);
                }
            }

            if (t >= HangTicks + ChainsGone)
            {
                Boss.Done();
            }
        }

        private void ShackleSparks(int count, float force)
        {
            if (Main.dedServ || Rig == null)
            {
                return;
            }

            Color iron = new Color(142, 128, 168);

            foreach (Vector2 at in new[] { Rig.Wrist, Rig.FreeWrist })
            {
                ParticleBursts.Sparks(at, iron, count, force, 26);
                ParticleBursts.Sparks(at, Boss.Light, count / 2, force * 0.7f, 20);
            }
        }

        // What every form's body does when it is not attacking: dying it lets go, changing phase it throws
        // itself open, in its breather it hangs or doubles over. False: the form poses it.
        protected bool SharedPose()
        {
            if (Boss.Dying)
            {
                Rig.Take(Rig.Rest, 0.12f);
                Rig.Shake = 1f + 2.5f * MathHelper.Clamp(NPC.ai[1] / PrototypeBoss.RigHolds, 0f, 1f);
                return true;
            }

            if (Boss.Turning)
            {
                Rig.Take(PrototypeRig.Open, 0.2f);
                Rig.Shake = 2.4f;
                Rig.HandAngle = FaceAngle(-24f);
                Rig.HandOut = 80f;
                return true;
            }

            if (!Resting)
            {
                return false;
            }

            int t = Boss.ActionTimer;

            if (Boss.Phase >= 3)
            {
                Rig.Take(PrototypeRig.Slump, t > SpentTicks - 14 ? 0.05f : 0.14f);
                Rig.Shake = 0.8f;
                return true;
            }

            if (t < HangTicks)
            {
                float pull = MathHelper.Clamp((t - (HangTicks - 34)) / 34f, 0f, 1f);
                Rig.Take(PrototypeRig.Hung, t < ChainsFall ? 0.1f : 0.3f);
                Rig.Shake = 3f * pull * pull;

                if (t >= ChainsFall)
                {
                    // Up and apart, in a hop as they take it; pulled down a little while it fights them.
                    Rig.HandAngle = FaceAngle(-62f + 16f * pull);
                    Rig.FreeAngle = FaceAngle(-118f - 16f * pull);
                    Rig.HandOut = Rig.FreeOut = 82f - 8f * pull;
                }
            }
            else
            {
                Rig.Take(PrototypeRig.Coil, 0.35f);
                Rig.HandAngle = FaceAngle(62f);
                Rig.FreeAngle = FaceAngle(118f);
                Rig.HandOut = Rig.FreeOut = 74f;
            }

            return true;
        }

        // Degrees in facing space (0 ahead, negative up) as an angle on the screen.
        protected float FaceAngle(float degrees)
        {
            float a = MathHelper.ToRadians(degrees);
            return NPC.spriteDirection == 1 ? a : MathHelper.Pi - a;
        }

        // The great chains of the breather, from out of the sky to its shackles: over = the near wrist's.
        public virtual void DrawBonds(bool over, float opacity)
        {
            if (!Resting || Boss.Phase >= 3 || Rig == null)
            {
                return;
            }

            int t = Boss.ActionTimer;
            float side = (NPC.spriteDirection == 1 ? 1f : -1f) * (over ? 1f : -1f);
            Vector2 wrist = over ? Rig.Wrist : Rig.FreeWrist;
            Vector2 sky = Boss.Core + new Vector2(side * 250f, -760f);
            float shade = over ? 1f : 0.72f;

            if (t < ChainsFall)
            {
                float k = t / (float)ChainsFall;
                Rig.DrawChain(sky, Vector2.Lerp(sky, wrist, k * k), 0f, 10f * (1f - k), shade);
            }
            else if (t < HangTicks)
            {
                float jolt = (float)System.Math.Exp(-(t - ChainsFall) / 7f);
                float pull = MathHelper.Clamp((t - (HangTicks - 34)) / 34f, 0f, 1f);
                Rig.DrawChain(sky, wrist, 0f, 9f * jolt + 3f * pull, shade);
            }
            else
            {
                // Torn: what is left of them whips back up.
                float k = (t - HangTicks) / (float)ChainsGone;
                Rig.DrawChain(sky, Vector2.Lerp(wrist, sky, 0.15f + 0.85f * k), 0f, 26f * (1f - k), shade);
            }
        }

        // One tick of its own attack number n (FormAction(n) - PrototypeBoss.FormActionBase).
        public abstract void Act(int attack, Player player);

        // Where it waits between attacks and for how long (the boss's own spot when it returns false).
        public virtual bool Reposition(Player player, int phase, out Vector2 anchor, out float speed, out int hover)
        {
            anchor = Vector2.Zero;
            speed = 0f;
            hover = 0;
            return false;
        }

        // While true, it keeps facing the way it faces (a swing must not jump to the other hand
        // because the player crossed under it).
        public virtual bool HoldsFacing => false;

        // Every tick on every machine, after the boss's own AI (and while it dies): its pose.
        public virtual void Update()
        {
        }

        // The moment phase 3 begins, on every client (true when the form played its own breaking).
        public virtual bool BreakApart(Vector2 soul) => false;

        // Drawn over the body, after its core: its weapon and the arm that holds it. dying is how far into
        // its death it is (-1 while it lives); past PrototypeBoss.RigHolds the arm is on the burning sheet.
        public virtual void Draw(SpriteBatch spriteBatch, Vector2 screenPos, Color tint, float opacity, int dying)
        {
        }

        // Drawn behind the body, before it.
        public virtual void DrawBehind(SpriteBatch spriteBatch, Vector2 screenPos, Color tint, float opacity)
        {
        }

        // Its weapon's cutting line, for a strike in progress (PrototypeBladeStrike); false if it has none.
        public virtual bool Blade(out Vector2 from, out Vector2 to, out float width)
        {
            from = to = Vector2.Zero;
            width = 0f;
            return false;
        }

        // The line of one of its blades, for a form that cuts with more than one at a time: which is the
        // tenths of the strike's ai[1] (PrototypeBladeStrike).
        public virtual bool Blade(int which, out Vector2 from, out Vector2 to, out float width) => Blade(out from, out to, out width);

        // What its orbs of light circle until they are thrown (PrototypeArcaneOrb); false: it has none.
        public virtual bool Focus(out Vector2 at)
        {
            at = Boss.Core;
            return false;
        }

        // Its beam, for a beam in progress (PrototypeArcaneBeam: the Mage's): where it starts, which
        // way it points (world radians) and how far it reaches; false while it does not burn.
        public virtual bool Beam(out Vector2 from, out float angle, out float length)
        {
            from = Vector2.Zero;
            angle = 0f;
            length = 0f;
            return false;
        }

        // ==========================================================================================
        // THE ENTRANCE (D-071, 2026-12-19; the owner: "cuando ocupes el invocador del prototipo 1
        // tenga una animacion especial dependiendo la soul que tengas para que se sienta unico").
        // Four seconds the summoner can move through: the boss neither strikes nor can be struck.
        //   * The RITUAL, the same for every form, in the summoner's Soul colour: the Corrupted Soul
        //     Core rises from their raised hand, their Soul pours into it, it flares and shoots up.
        //   * The form's own ARRIVAL (ArrivalCenter, ArrivalAlpha, ArrivalEffects, DrawArrival):
        //     the Warrior's falling sword, the Mage's pages, the Ranger's arrow, the Summoner's hounds.
        //   * Its NAME across the screen (PrototypeTitleUI), at TitleTick.
        // Everything is a function of the boss's timer and of the spot the summoner stood on when it
        // began (both synced with the boss), so every machine shows the same entrance.
        // ==========================================================================================

        public const int RitualTicks = 60;
        public const int ArrivalTicks = 240;
        public const int TitleTick = 170;

        // The summoner's Soul colour (SoulUI's): the ritual's light and the line under the name.
        public virtual Color SoulColour => Color.White;

        // How much of the body shows while it arrives (0: not at all, waiting hidden on the spot).
        public float ArrivalOpacity { get; private set; }

        // Where the body is at tick t of its own arrival (t = 0: the core has left the hand). By
        // default it fades in at its first waiting spot.
        protected virtual Vector2 ArrivalCenter(int t, Vector2 spot, int side) => spot + new Vector2(side * 300f, -160f);

        // How much of the body shows at tick t of its arrival.
        protected virtual float ArrivalAlpha(int t) => t / 40f;

        // Tick t of its arrival, on every machine: its sounds, and on clients its particles.
        protected virtual void ArrivalEffects(int t, Vector2 spot, int side)
        {
        }

        // What its arrival draws in the world at tick t, behind the body.
        protected virtual void DrawArrival(SpriteBatch spriteBatch, Vector2 screenPos, int t, Vector2 spot, int side)
        {
        }

        // One tick of the entrance (timer: the boss's, from 0), on every machine, from the boss's AI.
        public void Arrive(Player summoner, int timer, Vector2 spot, int side)
        {
            int t = timer - RitualTicks;
            Vector2 goal = t < 0 ? spot : ArrivalCenter(t, spot, side);
            ArrivalOpacity = t < 0 ? 0f : MathHelper.Clamp(ArrivalAlpha(t), 0f, 1f);

            // Exactly where the entrance puts it this tick: the game adds the velocity after the AI.
            // Hidden, it waits on the summoner's own spot, so it is drawn wherever they are seen.
            NPC.velocity = goal - NPC.Center;

            if (t < 0)
            {
                Ritual(summoner, timer);
            }
            else
            {
                ArrivalEffects(t, spot, side);
            }

            if (timer == TitleTick && !Main.dedServ)
            {
                UI.PrototypeTitleUI.Show(NPC, spot, SoulColour);
            }
        }

        // What the entrance draws this frame (from the boss's PreDraw), before the body.
        public void DrawEntrance(SpriteBatch spriteBatch, Vector2 screenPos, Player summoner, int timer, Vector2 spot, int side)
        {
            int t = timer - RitualTicks;

            if (t < 0)
            {
                DrawRitual(spriteBatch, screenPos, summoner, timer);
            }
            else
            {
                DrawArrival(spriteBatch, screenPos, t, spot, side);
            }
        }

        // ---- helpers for the arrivals --------------------------------------------------------------

        // A ring of light (an ellipse rx by ry round centre), drawn now, from PreDraw.
        protected static void LightRing(SpriteBatch spriteBatch, Vector2 screenPos, Vector2 centre, float rx, float ry,
            Color color, float opacity, int width = 1, int segments = 28, float turn = 0f)
        {
            if (rx < 2f || opacity <= 0f)
            {
                return;
            }

            Color light = ShotFx.Light(color);
            Vector2 last = centre + new Vector2(rx * (float)System.Math.Cos(turn), ry * (float)System.Math.Sin(turn));

            for (int i = 1; i <= segments; i++)
            {
                float a = turn + MathHelper.TwoPi * i / segments;
                Vector2 next = centre + new Vector2(rx * (float)System.Math.Cos(a), ry * (float)System.Math.Sin(a));
                ShotFx.Arc(spriteBatch, last, next, screenPos, light, 0f, 0, opacity, width);
                last = next;
            }
        }

        // The dark falls over everything drawn before the boss -- the sky, the ground, other creatures.
        protected static void Darken(SpriteBatch spriteBatch, float strength)
        {
            spriteBatch.Draw(TextureAssets.MagicPixel.Value,
                new Rectangle(-200, -200, Main.screenWidth + 400, Main.screenHeight + 400), Color.Black * strength);
        }

        protected static float EaseOutQuad(float k) => 1f - (1f - k) * (1f - k);

        // ---- the ritual ---------------------------------------------------------------------------

        // Where the core is: it rises from the raised hand over the head (0-20), hangs there while the
        // Soul pours in (to 48), then shoots up out of sight (48-60).
        private static Vector2 RitualCore(Player summoner, int timer)
        {
            Vector2 head = summoner.Top + new Vector2(0f, -10f);

            if (timer < 20)
            {
                float k = timer / 20f;
                return head + new Vector2(0f, -28f * (1f - (1f - k) * (1f - k)));
            }

            if (timer < 48)
            {
                return head + new Vector2(0f, -28f + 2f * (float)System.Math.Sin(timer * 0.3f));
            }

            float u = (timer - 48) / 12f;
            return head + new Vector2(0f, -28f - 700f * u * u);
        }

        private void Ritual(Player summoner, int timer)
        {
            Vector2 core = RitualCore(summoner, timer);

            if (timer == 2)
            {
                SoundEngine.PlaySound(SoundID.Item29 with { Pitch = -0.5f, Volume = 0.6f }, core);
            }
            else if (timer == 46)
            {
                SoundEngine.PlaySound(SoundID.Item4 with { Pitch = -0.4f, Volume = 0.7f }, core);
            }
            else if (timer == 48)
            {
                SoundEngine.PlaySound(SoundID.Item9 with { Pitch = -0.3f, Volume = 0.8f }, core);
            }

            if (Main.dedServ)
            {
                return;
            }

            // The Soul pours out of the summoner into the core.
            if (timer >= 6 && timer < 46 && timer % 2 == 0)
            {
                Vector2 from = summoner.Center + Main.rand.NextVector2Circular(14f, 22f);
                ParticleSystem.Spawn(new PixelParticle(from, (core - from) / 14f, SoulColour, 14) { Drag = 1f });
            }

            // Full: one flash (the entrance's only one before the arrival's own), and a ring.
            if (timer == 46)
            {
                ParticleBursts.Flash(core, SoulColour, 1, 3, 12);
                ParticleBursts.Ring(core, SoulColour, 4f, 46f, 16, 1);
            }

            // Its wake as it shoots up.
            if (timer >= 48)
            {
                ParticleSystem.Spawn(new PixelParticle(core, new Vector2(Main.rand.NextFloat(-0.6f, 0.6f), 1.5f), SoulColour, 22) { Drag = 0.95f });
            }
        }

        // What the summoner holds up: the item that woke it.
        protected virtual int RitualItem => ModContent.ItemType<Items.Bosses.CorruptedSoulCore>();

        private void DrawRitual(SpriteBatch spriteBatch, Vector2 screenPos, Player summoner, int timer)
        {
            int type = RitualItem;
            Main.instance.LoadItem(type);
            Texture2D texture = TextureAssets.Item[type].Value;

            Vector2 at = RitualCore(summoner, timer);
            float fill = MathHelper.Clamp((timer - 6) / 40f, 0f, 1f);
            float fade = timer < 48 ? MathHelper.Clamp(timer / 6f, 0f, 1f) : 1f - (timer - 48) / 12f;

            ShotFx.Halo(at, SoulColour, 1 + (int)(fill * 2f), (0.2f + 0.45f * fill) * fade);

            if (timer >= 48)
            {
                ShotFx.Arc(spriteBatch, at, at + new Vector2(0f, 40f + 20f * (timer - 48)), screenPos, ShotFx.Light(SoulColour), 0f, 0, fade, 2);
            }

            spriteBatch.Draw(texture, (at - screenPos).Floor(), null, Color.White * fade, 0f, texture.Size() / 2f, 1f, SpriteEffects.None, 0f);
            ShotFx.Halo(at, Color.Lerp(SoulColour, Color.White, 0.5f), 1, 0.35f * fill * fade);
        }

        public virtual void Send(BinaryWriter writer)
        {
        }

        public virtual void Receive(BinaryReader reader)
        {
        }

        public static int FormAction(int attack) => PrototypeBoss.FormActionBase + attack;

        // A line that warns where a blow will pass (harmless). Call it on the server only: the server
        // spawns it for everyone.
        protected void Warn(Vector2 from, float angle, float length, int ticks)
        {
            Projectile.NewProjectile(
                NPC.GetSource_FromAI(), from, Vector2.Zero,
                ModContent.ProjectileType<PrototypeWarningLine>(),
                0, ticks, Main.myPlayer, angle, length, Boss.Colour);
        }

        // The first solid ground under x, searched down from fromY (or a little under it if none).
        protected static float FindGround(float x, float fromY)
        {
            int i = (int)(x / 16f);
            int start = System.Math.Max(10, (int)(fromY / 16f));

            for (int j = start; j < start + 50 && j < Main.maxTilesY - 10; j++)
            {
                Tile tile = Framing.GetTileSafely(i, j);

                if (WorldGen.SolidTile(i, j) || (tile.HasTile && Main.tileSolidTop[tile.TileType]))
                {
                    return j * 16f;
                }
            }

            return fromY + 200f;
        }
    }
}
