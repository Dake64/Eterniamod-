using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Accessories;
using Eternia.Content.Items.Bosses.Loot;
using Eternia.Content.Items.Consumables;
using Eternia.Content.Items.Materials;
using Eternia.Content.Items.Weapons.Boss;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Bosses;

namespace Eternia.Content.NPCs.Bosses
{
    // PROTOTYPE-01, THE FAILED VESSEL. The first Eternia boss (Pre-Hardmode): an artificial
    // vessel built to hold the Eternal's soul, which could not bear it -- its body cracked, its
    // core went unstable, and it had to be chained (the owner's design document, D-056; the art is
    // in tools/gen_prototype.js). The whole fight lives in PrototypeBoss; this version keeps the
    // base life and damage, slows the whole machine down, and drops the pre-Hardmode salvage.
    // [AutoloadBossHead] is what makes tModLoader load "<Texture>_Head_Boss" and hand its index to
    // the game. Without it the head is never registered, and the vanilla boss bar refuses to draw
    // for a boss with no head (the owner: "no muestra barra de vida como los demas bosses"); the
    // map marker was missing for the same reason. The PNG was there all along.
    [AutoloadBossHead]
    public class Prototype01 : PrototypeBoss
    {
        // A crude first build should MOVE like one. At the shared speed it repositioned at 9-13
        // px/tick, dashed at 21 and lance-charged at 27 -- faster than a player in Hermes Boots
        // can react to with pre-Hardmode gear (the owner: "se mueve demasiado para ser
        // pre-hardmode"). At 0.75: hover 6.8 / 8.3 / 9.8, dash 13.5 / 15.8 / 19.5, lance
        // 16.5 / 20 / 25 by phase -- Eye of Cthulhu pace early, a real threat by phase 3.
        // Prototype-02 keeps its 1.15: it is the Hardmode rebuild.
        protected override float SpeedScale => 0.75f;

        // And hit like one. The shared numbers (42 contact, 64 in phase 3, bolts 18-28) sit at
        // or above the Wall of Flesh (50 contact, 22 lasers) while every other pre-Hardmode boss
        // lands 15-40 -- the owner: "tiene mucho daño a comparación de los demás". 01 is fought
        // between Skeletron and the Wall, so it hits like them: 34 contact, 48 in its last
        // phase, and three quarters of the shared bolt damage (slash 16, plasma 15, lance 13,
        // drone 18, vent 21). Life and defence are untouched: it is a long fight, not a lethal one.
        protected override int BaseContactDamage => 34;
        protected override int Phase3ContactDamage => 48;
        protected override float ProjectileDamageScale => 0.75f;

        // Its colours are the owner's: the bright core D77BFF, the energy 9B43EF. Broken, the bone
        // and metal sink toward a bruised violet rather than the old bronze's burnt red.
        protected override Color CoreColor => new Color(215, 123, 255);
        protected override Color TintBroken => new Color(185, 140, 205);

        // The art follows the owner's picture: a tall figure whose core burns high in the chest, so
        // the generator lifts the layout 32 art px (64 texture px) to centre the body in its frame.
        protected override float CoreLift => 64f;

        // Its body, measured round NPC.Center on its sheets: skull and flames to feet, -160..148 px
        // high, shoulders +-58 (the hands reach +-104 but are thin, the chains are not body).
        protected override int HitboxWidth => 120;
        protected override int HitboxHeight => 300;

        // It has no sword, only its claws: its rush rakes violet claw marks.
        protected override int SlashType => ModContent.ProjectileType<PrototypeClawSlash>();

        // What leaks out of it hunts you: wisps of its soul-fire, not drones.
        protected override int SeekerType => ModContent.ProjectileType<PrototypeSoulWisp>();

        // It is still chained, and it lashes its chains at you.
        protected override bool HasChains => true;

        // ------------------------------------------------------------------------------
        // ITS FORMS (D-070, 2026-12-18): it copies whoever wakes it. The class Soul of the player
        // who used the Corrupted Soul Core decides its form for the whole fight; in multiplayer,
        // the summoner's. ai[0] holds it (0 = the chained vessel, for no Soul or the Empty Soul;
        // 1 = the Warrior; 2 = the Mage; 3 = the Ranger; 4 = the Summoner). The server writes it as the
        // boss spawns and Terraria sends ai[0] with the boss, so every client draws and fights the
        // same form.
        public const float FormNone = 0f;
        public const float FormWarrior = 1f;
        public const float FormMage = 2f;
        public const float FormRanger = 3f;
        public const float FormSummoner = 4f;

        public override void OnSpawn(Terraria.DataStructures.IEntitySource source)
        {
            Player summoner = source is Terraria.DataStructures.EntitySource_BossSpawn { Target: Player player }
                ? player
                : null;

            if (summoner == null && NPC.target >= 0 && NPC.target < Main.maxPlayers && Main.player[NPC.target].active)
            {
                summoner = Main.player[NPC.target];
            }

            // Brought in some other way (a cheat mod's spawner, a debug command): the closest player
            // stands in for the summoner, so every way in gets its form and its entrance (2026-12-19).
            if (summoner == null)
            {
                NPC.TargetClosest(false);

                if (NPC.target >= 0 && NPC.target < Main.maxPlayers && Main.player[NPC.target].active)
                {
                    summoner = Main.player[NPC.target];
                }
            }

            // Its entrance (D-071) is the summoner's: they are its first target.
            if (summoner != null)
            {
                NPC.target = summoner.whoAmI;
            }

            Souls.SoulId soul = summoner?.GetModPlayer<Players.EterniaPlayer>().EffectiveSoul ?? Souls.SoulId.None;
            NPC.ai[0] = soul == Souls.SoulId.Warrior ? FormWarrior : soul == Souls.SoulId.Mage ? FormMage : soul == Souls.SoulId.Ranger ? FormRanger : soul == Souls.SoulId.Summoner ? FormSummoner : FormNone;
            NPC.netUpdate = true;

            // One line in the log per summoning: which form it took, from what Soul, and how it came.
            Mod.Logger.Info($"Prototype-01 spawned: form {NPC.ai[0]} (Soul {soul}), "
                + (source is Terraria.DataStructures.EntitySource_BossSpawn ? "from a summon item" : "from " + (source?.GetType().Name ?? "no source")));
        }

        private PrototypeForm form;
        private float formFor = -1f;

        protected override PrototypeForm Form
        {
            get
            {
                if (formFor != NPC.ai[0])
                {
                    formFor = NPC.ai[0];
                    form = NPC.ai[0] == FormWarrior ? new PrototypeWarriorForm(this)
                        : NPC.ai[0] == FormMage ? new PrototypeMageForm(this)
                        : NPC.ai[0] == FormRanger ? new PrototypeRangerForm(this)
                        : NPC.ai[0] == FormSummoner ? new PrototypeSummonerForm(this)
                        : new PrototypeChainedForm(this);
                }

                return form;
            }
        }

        // Its head on the map and the boss bar is its form's too (tools/prototype/icons.js; the chained
        // vessel's is the one [AutoloadBossHead] loads).
        private static readonly int[] headSlots = new int[5];

        public override void Load()
        {
            foreach (float kind in new[] { FormWarrior, FormMage, FormRanger, FormSummoner })
            {
                string name = kind == FormWarrior ? "Warrior" : kind == FormMage ? "Mage" : kind == FormRanger ? "Ranger" : "Summoner";
                headSlots[(int)kind] = Mod.AddBossHeadTexture($"{Texture}_{name}_Head_Boss");
            }
        }

        public override void BossHeadSlot(ref int index)
        {
            int kind = (int)NPC.ai[0];

            if (kind > 0 && kind < headSlots.Length)
            {
                index = headSlots[kind];
            }
        }

        // Its name says which form it took ("Prototype-01, Vessel of the Blade").
        public override void ModifyTypeName(ref string typeName)
        {
            if (NPC.ai[0] == FormWarrior)
            {
                typeName = this.GetLocalization("FormWarrior").Value;
            }
            else if (NPC.ai[0] == FormMage)
            {
                typeName = this.GetLocalization("FormMage").Value;
            }
            else if (NPC.ai[0] == FormRanger)
            {
                typeName = this.GetLocalization("FormRanger").Value;
            }
            else if (NPC.ai[0] == FormSummoner)
            {
                typeName = this.GetLocalization("FormSummoner").Value;
            }
        }

        // Phase 3: its chains SNAP. Links burst from both shackles and from where the four anchors
        // held it, with a ring of violet from each wrist and the clank of breaking iron.
        protected override void BreakApart(Vector2 soul)
        {
            Color iron = new Color(122, 108, 148);

            foreach (float side in new[] { -1f, 1f })
            {
                Vector2 shackle = side < 0f ? Rig.FreeWrist : Rig.Wrist;
                ParticleBursts.Sparks(shackle, iron, 18, 9f, 34);
                ParticleBursts.Sparks(shackle, CoreColor, 12, 7f, 26);
                ParticleBursts.Ring(shackle, CoreColor, 8f, 90f, 20, 2);

                for (int i = 0; i < 10; i++)
                {
                    Dust d = Dust.NewDustDirect(shackle - new Vector2(12f), 24, 24, DustID.Iron, side * 4f, -2f, 0, default, 1.3f);
                    d.velocity += Main.rand.NextVector2Circular(3f, 3f);
                }
            }

            SoundEngine.PlaySound(SoundID.Unlock with { Pitch = -0.5f, Volume = 1f }, Core);
            SoundEngine.PlaySound(SoundID.NPCHit4 with { Pitch = -0.3f }, Core);
        }
        // ------------------------------------------------------------------------------
        // ITS DEATH: THE SOUL BURNS ITS WAY OUT. The vessel that could not hold the Eternal's soul
        // does not shatter -- it is burnt up from inside. It seizes, shaking, its lights stuttering,
        // and what is left of its chains drops away; then violet fire eats it from the feet up, a
        // ragged burning edge climbing the body, until only its core hangs in the air, flickering
        // faster and faster -- and bursts, its soul rising free.
        protected override int DeathTicks => 150;
        private const int BurnStart = RigHolds;
        private const int BurnEnd = 128;
        private const int ChainsDrop = 28;

        // Its frame's pixels, read once as it starts to die (the frame holds still meanwhile): where
        // the burning edge has body to burn, and where the embers rise from. Only clients draw.
        private Color[] deathPixels;
        private int[] colTop;
        private int deathW;
        private int deathFrameH;
        private int artTop;
        private int artBottom;

        private void ReadDeathPixels(Texture2D body, Rectangle src)
        {
            if (deathPixels != null)
            {
                return;
            }

            deathW = src.Width;
            deathFrameH = src.Height;
            deathPixels = new Color[deathW * deathFrameH];
            body.GetData(0, src, deathPixels, 0, deathPixels.Length);

            // The topmost drawn row of each column of art pixels, and the body's top and bottom.
            colTop = new int[deathW / 2];
            artTop = deathFrameH;
            artBottom = 0;

            for (int c = 0; c < colTop.Length; c++)
            {
                colTop[c] = int.MaxValue;

                for (int r = 0; r < deathFrameH; r += 2)
                {
                    if (deathPixels[r * deathW + 2 * c].A > 0)
                    {
                        colTop[c] = System.Math.Min(colTop[c], r);
                        artTop = System.Math.Min(artTop, r);
                        artBottom = System.Math.Max(artBottom, r);
                    }
                }
            }
        }

        private bool Drawn(int x, int r) =>
            x >= 0 && x < deathW && r >= 0 && r < deathFrameH && deathPixels[r * deathW + x].A > 0;

        // The burning edge: the row of the frame above which a column of art pixels still stands,
        // t ticks into its death. It climbs from under its feet to over its head, ragged and
        // flickering, and stays on the 2x2 grid of the art.
        private int CutRow(int col, int t)
        {
            float burn = MathHelper.Clamp((t - BurnStart) / (float)(BurnEnd - BurnStart), 0f, 1f);
            float edge = MathHelper.Lerp(artBottom + 30f, artTop - 30f, burn);
            // Tongues of fire: two waves along the edge, one of them licking upward as it burns,
            // and a step of grit between neighbouring columns.
            float jag = 7f * (float)System.Math.Sin(col * 0.37f + 1.3f)
                + 4f * (float)System.Math.Sin(col * 0.91f + t * 0.12f)
                + 2f * ((col * 73 + 17) % 5 - 2);
            return (int)System.Math.Floor((edge + jag) / 2f) * 2;
        }

        // A pixel of the frame, where it stands in the world (the sprite turns to face the player).
        private Vector2 FrameToWorld(int x, int r)
        {
            Vector2 origin = new Vector2(deathW / 2f, deathFrameH / 2f);
            int sx = NPC.spriteDirection == 1 ? deathW - 2 - x : x;
            return NPC.Center + new Vector2(0f, NPC.gfxOffY) - origin + new Vector2(sx + 1f, r + 1f);
        }

        protected override void DeathFx(int t)
        {
            Vector2 soul = Core + new Vector2(0f, -6f);

            if (t == 0)
            {
                SoundEngine.PlaySound(SoundID.Roar with { Pitch = -0.7f }, Core);
                SoundEngine.PlaySound(SoundID.Item74 with { Pitch = -0.5f }, Core);
            }

            // It seizes: spurts of violet fire from its flames.
            if (t < BurnStart && t % 4 == 0)
            {
                EmberSpot(out Vector2 offset, out _);
                ParticleBursts.Sparks(soul + offset * 2f, CoreColor, 5, 4f, 18);
            }

            // What is left of its chains drops away.
            if (t == ChainsDrop)
            {
                SoundEngine.PlaySound(SoundID.Unlock with { Pitch = -0.3f }, Core);

                foreach (float side in new[] { -1f, 1f })
                {
                    Vector2 shackle = side < 0f ? Rig.FreeWrist : Rig.Wrist;
                    ParticleBursts.Sparks(shackle, new Color(122, 108, 148), 10, 5f, 24);

                    for (int i = 0; i < 12; i++)
                    {
                        Dust.NewDustDirect(shackle - new Vector2(14f), 28, 28, DustID.Iron, side * 1.5f, 1f, 0, default, 1.3f);
                    }
                }
            }

            // It burns from the feet up: embers and ash rise off the burning edge.
            if (t >= BurnStart && t < BurnEnd && deathPixels != null)
            {
                if ((t - BurnStart) % 16 == 0)
                {
                    SoundEngine.PlaySound(SoundID.Item20 with { Pitch = Main.rand.NextFloat(-0.4f, -0.1f), Volume = 0.7f }, Core);
                }

                for (int i = 0; i < 8; i++)
                {
                    int c = Main.rand.Next(colTop.Length);
                    int r = CutRow(c, t) - 2;

                    if (!Drawn(2 * c, r))
                    {
                        continue;
                    }

                    Vector2 at = FrameToWorld(2 * c, r);
                    Vector2 velocity = new Vector2(Main.rand.NextFloat(-0.5f, 0.5f), -Main.rand.NextFloat(1f, 2.8f));
                    Color color = Main.rand.NextBool(3) ? new Color(255, 225, 255) : CoreColor;
                    ParticleSystem.Spawn(new PixelParticle(at, velocity, color, Main.rand.Next(26, 50)) { Drag = 0.96f });

                    if (Main.rand.NextBool(4))
                    {
                        ParticleSystem.Spawn(new SmokeParticle(at, velocity * 0.4f, DeathSmoke, Main.rand.Next(40, 70)));
                    }
                }
            }

            // Only its core is left, and its light is drawn back into it before it bursts.
            if (t == BurnEnd)
            {
                SoundEngine.PlaySound(SoundID.Item29 with { Pitch = -0.6f }, Core);
            }

            if (t >= BurnEnd)
            {
                for (int i = 0; i < 3; i++)
                {
                    Vector2 at = soul + Main.rand.NextVector2CircularEdge(70f, 70f);
                    ParticleSystem.Spawn(new PixelParticle(at, (soul - at) * 0.07f, CoreColor, 14) { Drag = 1f });
                }
            }
        }

        protected override void DrawDeath(SpriteBatch spriteBatch, Texture2D body, Texture2D glow, Rectangle src,
            Vector2 origin, Vector2 pos, Color tint, SpriteEffects fx, int t)
        {
            ReadDeathPixels(body, src);

            float seize = MathHelper.Clamp(t / (float)BurnStart, 0f, 1f);
            float shake = t < BurnEnd ? 1f + 2.5f * seize : 0.5f;
            pos += Main.rand.NextVector2Circular(shake, shake);

            Color charred = Color.Lerp(tint, new Color(70, 45, 95), 0.55f * seize);
            float power = (1f + 1.2f * seize) * (Main.rand.NextFloat() < 0.25f * seize ? 0.35f : 1f);

            if (t < BurnStart)
            {
                // The pieces, easing into the stance of the sheet, which comes up over them in the last ticks.
                DrawDyingPieces(spriteBatch, charred, power);
                float over = MathHelper.Clamp((t - (BurnStart - 10)) / 10f, 0f, 1f);

                if (over > 0f)
                {
                    spriteBatch.Draw(body, pos, src, charred * over, 0f, origin, 1f, fx, 0f);
                    DrawLights(spriteBatch, glow, src, origin, pos, fx, power * over);
                }
            }
            else
            {
                // Column by column of art pixels, each standing up to its burning edge, the last
                // pixels above the edge glowing hot.
                bool flipped = fx == SpriteEffects.FlipHorizontally;
                Vector2 topLeft = pos - origin;
                topLeft = new Vector2((float)System.Math.Floor(topLeft.X), (float)System.Math.Floor(topLeft.Y));
                Texture2D pixel = TextureAssets.MagicPixel.Value;
                Rectangle one = new Rectangle(0, 0, 1, 1);

                for (int c = 0; c < colTop.Length; c++)
                {
                    int h = System.Math.Min(CutRow(c, t), deathFrameH);

                    if (h <= colTop[c])
                    {
                        continue;
                    }

                    Vector2 at = topLeft + new Vector2(flipped ? deathW - 2 - 2 * c : 2 * c, 0f);
                    Rectangle strip = new Rectangle(src.X + 2 * c, src.Y, 2, h);
                    spriteBatch.Draw(body, at, strip, charred);
                    spriteBatch.Draw(glow, at, strip, Additive(Color.White, 0.7f * power));

                    for (int r = h - 2, k = 0; k < 3; r -= 2, k++)
                    {
                        if (Drawn(2 * c, r))
                        {
                            Color edge = k == 0 ? Additive(new Color(255, 230, 255), 1f) : Additive(CoreColor, 0.9f - 0.3f * k);
                            spriteBatch.Draw(pixel, at + new Vector2(0f, r), one, edge, 0f, Vector2.Zero, 2f, SpriteEffects.None, 0f);
                        }
                    }
                }
            }

            // The core is the last of it: brighter as the body burns, then stuttering faster and
            // faster until it bursts.
            float core = 1f + 0.6f * MathHelper.Clamp((t - BurnStart) / (float)(BurnEnd - BurnStart), 0f, 1f);

            if (t >= BurnEnd)
            {
                float k = t - BurnEnd;
                core = 1.2f + 0.8f * (float)System.Math.Sin(k * k * 0.06f);
            }

            DrawCore(spriteBatch, pos, core);
        }

        // The burst: its soul rises free in a column of violet light, and ash falls.
        protected override void DeathBurst(Vector2 soul)
        {
            SoundEngine.PlaySound(SoundID.Item74 with { Pitch = -0.2f }, soul);

            for (int i = 0; i < 40; i++)
            {
                Vector2 at = soul + Main.rand.NextVector2Circular(10f, 10f);
                Vector2 velocity = new Vector2(Main.rand.NextFloat(-0.7f, 0.7f), -Main.rand.NextFloat(2f, 7f));
                Color color = Main.rand.NextBool(3) ? Color.White : CoreColor;
                ParticleSystem.Spawn(new PixelParticle(at, velocity, color, Main.rand.Next(50, 90)) { Drag = 0.985f });
            }

            for (int i = 0; i < 16; i++)
            {
                Vector2 at = soul + Main.rand.NextVector2Circular(40f, 70f);
                ParticleSystem.Spawn(new SmokeParticle(at, new Vector2(Main.rand.NextFloat(-0.4f, 0.4f), Main.rand.NextFloat(0.2f, 0.8f)), DeathSmoke, Main.rand.Next(60, 100)));
            }
        }

        protected override int ChipDust() => Main.rand.NextBool() ? DustID.Bone : DustID.Iron;
        protected override Color DeathSmoke => new Color(48, 36, 66);

        // Its embers rise off the body wherever it is: the skeleton's crown, shoulders, claws and knees.
        protected override void EmberSpot(out Vector2 offset, out Vector2 velocity)
        {
            offset = (Rig.RandomSpot() - (Core + new Vector2(0f, -6f))) / (ArtScale * 2f);
            velocity = new Vector2(Main.rand.NextFloat(-0.3f, 0.3f), -Main.rand.NextFloat(0.5f, 1.3f));
        }

        public override int BagType => ModContent.ItemType<Prototype01Bag>();
        public override int MaskType => ModContent.ItemType<Prototype01Mask>();
        public override int TrophyType => ModContent.ItemType<Prototype01Trophy>();
        public override int RelicType => ModContent.ItemType<Prototype01Relic>();

        public override IItemDropRule[] Spoils() => new IItemDropRule[]
        {
            ItemDropRule.Common(ModContent.ItemType<PrototypeCore>(), 1, 8, 15),
            ItemDropRule.Common(ModContent.ItemType<SoulAlloy>(), 1, 2, 4),
            ItemDropRule.Common(ModContent.ItemType<SoulforgedSabre>()),

            // Every kill drops the module (in Expert, one in every player's bag); only the FIRST
            // one a character absorbs does anything (once per character, see the item). Extra
            // copies are for other players, or coin.
            ItemDropRule.Common(ModContent.ItemType<PrototypeLearningModule>()),
        };

        // Each form's own piece (D-070), on top of the usual spoils: one for every player who fought
        // it, in every mode, dropped on the player (the Treasure Bag cannot know which form it was,
        // so the piece comes beside it). The Warrior's is the Chainbound Pauldron, the Mage's the Crown
        // Shard, the Ranger's the Chainstring, the Summoner's the Whipclaw.
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            base.ModifyNPCLoot(npcLoot);

            npcLoot.Add(new DropPerPlayerOnThePlayer(ModContent.ItemType<ChainboundPauldron>(), 1, 1, 1,
                new PrototypeFormDropCondition(FormWarrior, "PrototypeWarriorForm")));
            npcLoot.Add(new DropPerPlayerOnThePlayer(ModContent.ItemType<CrownShard>(), 1, 1, 1,
                new PrototypeFormDropCondition(FormMage, "PrototypeMageForm")));
            npcLoot.Add(new DropPerPlayerOnThePlayer(ModContent.ItemType<Chainstring>(), 1, 1, 1,
                new PrototypeFormDropCondition(FormRanger, "PrototypeRangerForm")));
            npcLoot.Add(new DropPerPlayerOnThePlayer(ModContent.ItemType<Whipclaw>(), 1, 1, 1,
                new PrototypeFormDropCondition(FormSummoner, "PrototypeSummonerForm")));
        }
    }
}
