using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Eternia.Content.Items.Weapons.Promotion;
using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Souls;
using Eternia.Content.Taming;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Projectiles.Summoner
{
    // Every whip has its own sheet beside its class (tools/gen_whips.ps1), laid out the way
    // the vanilla whips are: five frames of 22x28 stacked -- the handle, three lengths of
    // lash from thick to thin, and the tip -- with the lash running DOWN the sheet. PreDraw
    // walks the control points and lays one frame along each, rotated to the next point.
    public abstract class BaseEterniaWhipProjectile : ModProjectile
    {
        private const int SheetFrames = 5;

        // Where the hand sits on the handle frame, and the point every other frame hangs
        // from: horizontally centred, 8 texture pixels down from the top of the frame.
        private static readonly Vector2 FrameOrigin = new Vector2(11f, 8f);

        protected abstract int SegmentCount { get; }

        // How far it lashes, in vanilla's measure: shootSpeed x useAnimation x 2 x this, in pixels, at full stretch. A short
        // use shortens it, so a quick whip needs more. D-088 says between which two marks each stage's whips stay
        // (WhipReachSourceSmokeTest), and SegmentCount goes with it: a joint every 13 pixels or so.
        protected abstract float RangeMultiplier { get; }

        protected abstract Color WhipColor { get; }

        protected abstract int TagDamage { get; }

        protected virtual string RequiredSubclass => null;

        // Whose it is, for the whip that swings it (SummonerWhip) to say.
        public string Subclass => RequiredSubclass;

        // THE TAMER WHIPS (D-053 step 3): the item that swung it says how much the lash heals
        // (TamingRules.WhipHeal; 0 for every combat whip). On its owner's client -- who keeps the
        // Stable -- every creature of theirs the lash passes over is healed, once a swing.
        private float tamerHeal;
        private List<int> healedCreatures;
        private static readonly List<Vector2> LashPoints = new List<Vector2>();

        public override void OnSpawn(IEntitySource source)
        {
            FullDamage = Projectile.damage;

            if (source is EntitySource_ItemUse use && use.Item != null)
            {
                // Mending Lash (the Beast branch): half again as much.
                tamerHeal = TamingRules.WhipHeal(use.Item.type) *
                    Main.player[Projectile.owner].GetModPlayer<BeastTamerPlayer>().WhipHealMult;
            }
        }

        public override void PostAI()
        {
            if (tamerHeal > 0f && Projectile.owner == Main.myPlayer && OwnerCanUseProjectile())
            {
                HealCreatures();
            }

            Moves();

            if (!Main.dedServ)
            {
                TipFx();
            }
        }

        // --- ITS OWN WAY TO FIGHT (D-077, 2026-12-25) -------------------------------------------------
        // Every whip flew vanilla's curve; now each bends it as it needs (Bend: through a rift, into the
        // foe it bit, mirrored in the other hand), and everything reads the bent one -- what it hits, what
        // it draws, what it heals. AtTheCrack is the moment its gesture happens, once, on its owner's
        // client: what it sends is in WhipMoves.

        // The lash as it lies this tick, bent. One list for every whip: read it before asking for another.
        protected List<Vector2> Lash()
        {
            LashPoints.Clear();
            Projectile.FillWhipControlPoints(Projectile, LashPoints);

            if (LashPoints.Count > 1)
            {
                Bend(LashPoints);
            }

            return LashPoints;
        }

        protected virtual void Bend(List<Vector2> points) { }

        // The lash is in two pieces: nothing joins this point to the next (-1: it is whole).
        protected virtual int BrokenAt => -1;

        // IT CRACKS WHERE IT REACHES (2026-12-25): the effect and the gesture used to come halfway through, with
        // vanilla's sound, while the lash is still curled over the hand: the burst was at the player's ear, and what
        // was thrown along the tip went backwards. It lies straight at two thirds; just before that is the crack.
        protected const float CracksAt = 0.64f;

        // What it throws forward it lets go of earlier, as the lash comes over the shoulder: at its full reach it is past
        // the foes already.
        protected const float ThrowsAt = 0.5f;

        // From 0, as it leaves the hand, to 1, back in it.
        protected float Swing
        {
            get
            {
                Projectile.GetWhipSettings(Projectile, out float timeToFlyOut, out _, out _);
                return timeToFlyOut <= 0f ? 1f : Projectile.ai[0] / timeToFlyOut;
            }
        }

        protected Player Owner => Main.player[Projectile.owner];

        protected bool Mine => Projectile.owner == Main.myPlayer;

        // What it was swung with, before the foes it goes through take their share off it.
        protected int FullDamage { get; private set; }

        private bool cracked;

        protected virtual void AtTheCrack(Vector2 tip, Vector2 along) { }

        // Every update of the lash, on every client, after vanilla has moved it.
        protected virtual void Flies() { }

        private void Moves()
        {
            Flies();

            if (cracked || Swing < CracksAt)
            {
                return;
            }

            cracked = true;

            if (Mine && OwnerCanUseProjectile())
            {
                List<Vector2> points = Lash();

                if (points.Count > 2)
                {
                    Vector2 tip = points[points.Count - 1];
                    AtTheCrack(tip, (tip - points[0]).SafeNormalize(Vector2.UnitX * Owner.direction));
                }
            }
        }

        // Is it the end of the lash that touches this box?
        protected bool TipTouches(Rectangle box, int points = 2)
        {
            List<Vector2> lash = Lash();
            box.Inflate(12, 12);

            for (int i = System.Math.Max(0, lash.Count - points); i < lash.Count; i++)
            {
                if (box.Contains((int)lash[i].X, (int)lash[i].Y))
                {
                    return true;
                }
            }

            return false;
        }

        // Something the lash sends (WhipMoves.WhipSpell), a share of the whole lash. On its owner's client.
        protected Projectile Send<T>(Vector2 at, Vector2 velocity, float share, float first = 0f, float state = 0f, float third = 0f) where T : ModProjectile
        {
            int made = Projectile.NewProjectile(Projectile.GetSource_FromThis(), at, velocity, ModContent.ProjectileType<T>(),
                System.Math.Max(1, (int)(FullDamage * share + 0.5f)), Projectile.knockBack, Projectile.owner, first, state, third);
            return made >= 0 && made < Main.maxProjectiles ? Main.projectile[made] : null;
        }

        // Vanilla's way of asking, over the bent lash.
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            List<Vector2> lash = Lash();

            for (int i = 0; i < lash.Count; i++)
            {
                if (Reaches(i) && new Rectangle((int)lash[i].X - projHitbox.Width / 2, (int)lash[i].Y - projHitbox.Height / 2, projHitbox.Width, projHitbox.Height).Intersects(targetHitbox))
                {
                    return true;
                }
            }

            return false;
        }

        // Does this point of it hit?
        protected virtual bool Reaches(int point) => true;

        // EVERY WHIP CRACKS ITS OWN WAY (D-065, 2026-12-13; the owner: "quiero q cada proyectil se
        // sienta unico como en calamity"). As the lash flies its tip leaves what the whip is made of
        // (TipTrail: embers, blood, leaves, petals, motes of energy); where it snaps, at
        // its full reach (CracksAt), it bursts (Crack). Each whip overrides
        // them; visual only, on every client, never on a server.
        private Vector2 lastTip;
        private bool snapped;

        protected virtual void TipTrail(Vector2 tip, Vector2 motion)
        {
            ParticleSystem.Spawn(new PixelParticle(tip, motion * 0.05f, WhipColor, 14));
        }

        protected virtual void Crack(Vector2 tip)
        {
            ParticleBursts.Flash(tip, WhipColor, 1, 2, 6);
            ParticleBursts.Sparks(tip, WhipColor, 4, 2.5f, 12);
        }

        private void TipFx()
        {
            Lash();

            if (LashPoints.Count < 2)
            {
                return;
            }

            Vector2 tip = LashPoints[LashPoints.Count - 1];
            Vector2 motion = lastTip == Vector2.Zero ? Vector2.Zero : tip - lastTip;
            lastTip = tip;

            if (!snapped && Swing >= CracksAt)
            {
                snapped = true;
                Crack(tip);
            }
            else if (motion.LengthSquared() > 16f && Projectile.ai[0] % 2f == 0f)
            {
                TipTrail(tip, motion);
            }
        }

        private void HealCreatures()
        {
            Lash();

            if (LashPoints.Count < 2)
            {
                return;
            }

            var taming = Main.player[Projectile.owner].GetModPlayer<BeastTamingPlayer>();
            int type = ModContent.ProjectileType<TamedCreatureMinion>();

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile minion = Main.projectile[i];

                if (!minion.active || minion.owner != Projectile.owner || minion.type != type)
                {
                    continue;
                }

                int id = (int)minion.ai[1];

                if ((healedCreatures != null && healedCreatures.Contains(id)) || !LashTouches(minion.Hitbox))
                {
                    continue;
                }

                TamedCreature creature = taming.FindCreature(id);

                if (creature == null || creature.Fainted || !creature.Wounded)
                {
                    continue;
                }

                taming.Heal(creature, tamerHeal, minion);
                (healedCreatures ??= new List<int>()).Add(id);
            }
        }

        // Does the lash, as it is this tick, cross this box? (Its points are about as far apart
        // as a segment is long; the box grows by half of one so none slips between two.)
        protected static bool LashTouches(Rectangle box)
        {
            box.Inflate(8, 8);

            foreach (Vector2 point in LashPoints)
            {
                if (box.Contains((int)point.X, (int)point.Y))
                {
                    return true;
                }
            }

            return false;
        }

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.IsAWhip[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.DefaultToWhip();
            Projectile.DamageType = DamageClass.SummonMeleeSpeed;
            Projectile.WhipSettings.Segments = SegmentCount;
            Projectile.WhipSettings.RangeMultiplier = RangeMultiplier;
        }

        public override bool? CanHitNPC(NPC target)
        {
            if (!OwnerCanUseProjectile())
            {
                Projectile.Kill();
                return false;
            }

            return null;
        }

        public override void OnHitNPC(
            NPC target,
            NPC.HitInfo hit,
            int damageDone)
        {
            if (!OwnerCanUseProjectile())
            {
                Projectile.Kill();
                return;
            }

            Player player =
                Main.player[Projectile.owner];

            player.MinionAttackTargetNPC =
                target.whoAmI;

            Projectile.damage =
                (int)(Projectile.damage * 0.72f);
        }

        public override bool PreDraw(
            ref Color lightColor)
        {
            DrawLash(Lash(), 1f, BrokenAt);
            return false;
        }

        // The whip's own sheet, laid along a line of points: the lash itself, and what a gesture leaves of it
        // (a cable plugged into a foe, a coil round one: WhipSpell.DrawWhip).
        protected void DrawLash(List<Vector2> controlPoints, float opacity, int brokenAt) =>
            DrawAlong(Projectile, Type, Texture, WhipColor, Glow(), controlPoints, opacity, brokenAt);

        public static void DrawAlong(Projectile projectile, int Type, string path, Color cord, Texture2D glow, List<Vector2> controlPoints, float opacity = 1f, int brokenAt = -1, int side = 0)
        {
            int pointCount =
                controlPoints.Count;

            if (pointCount < 2)
            {
                return;
            }

            // A thin cord in the whip's own colour under the sprites, never as thick as the lash (D-088): it
            // bridges the gaps the control points open when the lash is at full stretch.
            DrawCord(controlPoints, cord * opacity, brokenAt);

            Main.instance.LoadProjectile(Type);

            Texture2D texture =
                TextureAssets.Projectile[Type].Value;

            Rectangle frame =
                texture.Frame(1, SheetFrames, 0, 0);

            int frameHeight =
                frame.Height;

            // The sheet is drawn for a whip swung to the right; mirror it for the other way.
            SpriteEffects effects =
                (side == 0 ? projectile.spriteDirection : side) < 0
                    ? SpriteEffects.FlipHorizontally
                    : SpriteEffects.None;

            int segments =
                System.Math.Max(1, pointCount - 2);

            for (int i = 0; i < pointCount - 1; i++)
            {
                if (i == brokenAt)
                {
                    continue;
                }

                Rectangle source = frame;

                if (i == pointCount - 2)
                {
                    source.Y = frameHeight * 4;                     // the tip
                }
                else if (i > segments * 2 / 3)
                {
                    source.Y = frameHeight * 3;                     // thin lash
                }
                else if (i > segments / 3)
                {
                    source.Y = frameHeight * 2;                     // mid lash
                }
                else if (i > 0)
                {
                    source.Y = frameHeight;                         // thick lash
                }
                                                                    // i == 0: the handle

                Vector2 point =
                    controlPoints[i];

                Vector2 diff =
                    controlPoints[i + 1] - point;

                // The frames hang downward on the sheet, so "down" is turned to face the
                // next point along the whip.
                float rotation =
                    diff.ToRotation() - MathHelper.PiOver2;

                Color color =
                    Lighting.GetColor(point.ToTileCoordinates()) * opacity;

                Main.EntitySpriteDraw(
                    texture,
                    point - Main.screenPosition,
                    source,
                    color,
                    rotation,
                    FrameOrigin,
                    projectile.scale,
                    effects,
                    0);

                if (glow != null)
                {
                    Main.EntitySpriteDraw(
                        glow,
                        point - Main.screenPosition,
                        source,
                        Color.White * opacity,
                        rotation,
                        FrameOrigin,
                        projectile.scale,
                        effects,
                        0);
                }
            }
        }

        // A whip redrawn with its own light (D-069: tools/gen_weapons.js writes <Name>_Glow.png
        // beside its sheet, laid out the same) shines at full strength over its frames, in a cave
        // too -- the Thorn Lash's bead of venom.
        private static readonly Dictionary<int, Asset<Texture2D>> GlowOf = new Dictionary<int, Asset<Texture2D>>();

        private Texture2D Glow() => GlowFor(Type, Texture + "_Glow");

        private static Texture2D GlowFor(int whip, string path)
        {
            if (!GlowOf.TryGetValue(whip, out Asset<Texture2D> glow))
            {
                glow = ModContent.HasAsset(path) ? ModContent.Request<Texture2D>(path) : null;
                GlowOf[whip] = glow;
            }

            return glow?.Value;
        }

        // A whip of this kind, laid along these points by something else than its lash.
        public static void DrawWhip<T>(Projectile projectile, List<Vector2> points, float opacity = 1f, int side = 0) where T : BaseEterniaWhipProjectile
        {
            T whip = ModContent.GetInstance<T>();
            DrawAlong(projectile, whip.Type, whip.Texture, whip.WhipColor, GlowFor(whip.Type, whip.Texture + "_Glow"), points, opacity, -1, side);
        }

        public override void Unload() => GlowOf.Clear();

        // One pixel of MagicPixel: the texture is 1 wide and 1000 TALL, so drawn whole the cord hung to the
        // ground as a curtain (2026-12-26, the owner's screenshot; since July on every whip).
        private static readonly Rectangle OnePixel = new Rectangle(0, 0, 1, 1);

        private static void DrawCord(List<Vector2> controlPoints, Color cord, int brokenAt)
        {
            Texture2D pixel =
                TextureAssets.MagicPixel.Value;

            int pointCount =
                controlPoints.Count;

            for (int i = 0; i < pointCount - 1; i++)
            {
                if (i == brokenAt)
                {
                    continue;
                }

                Vector2 start =
                    controlPoints[i] - Main.screenPosition;

                Vector2 diff =
                    controlPoints[i + 1] - controlPoints[i];

                float progress =
                    i / (float)System.Math.Max(1, pointCount - 1);

                Color color =
                    Color.Lerp(
                        cord,
                        Color.White * (cord.A / 255f),
                        progress * 0.35f) * 0.8f;

                float thickness =
                    MathHelper.Lerp(
                        2f,
                        1f,
                        progress);

                Main.EntitySpriteDraw(
                    pixel,
                    start,
                    OnePixel,
                    color,
                    diff.ToRotation(),
                    new Vector2(0f, 0.5f),
                    new Vector2(diff.Length(), thickness),
                    SpriteEffects.None,
                    0);
            }
        }

        public override void ModifyHitNPC(
            NPC target,
            ref NPC.HitModifiers modifiers)
        {
            if (!OwnerCanUseProjectile())
            {
                Projectile.Kill();
                return;
            }

            if (TagDamage > 0)
            {
                modifiers.FlatBonusDamage += TagDamage;
            }
        }

        // Only a Summoner (of the whip's subclass, if it has one) can use the lash or what it throws.
        protected bool OwnerCanUseProjectile() => CanUse(Projectile.owner, RequiredSubclass);

        public static bool CanUse(int owner, string requiredSubclass)
        {
            if (owner < 0 ||
                owner >= Main.maxPlayers)
            {
                return false;
            }

            Player player =
                Main.player[owner];

            if (player == null ||
                !player.active ||
                player.dead)
            {
                return false;
            }

            var soul =
                player.GetModPlayer<EterniaPlayer>();

            if (!soul.HasClassSoulNow ||
                soul.ActiveSoul != SoulId.Summoner)
            {
                return false;
            }

            return string.IsNullOrEmpty(requiredSubclass) ||
                SubclassLockHelper.PlayerHasSubclass(
                    player,
                    requiredSubclass);
        }
    }
}
