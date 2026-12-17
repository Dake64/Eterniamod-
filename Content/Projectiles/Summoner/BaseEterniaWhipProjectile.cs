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

        protected abstract float RangeMultiplier { get; }

        protected abstract Color WhipColor { get; }

        protected abstract int TagDamage { get; }

        protected virtual string RequiredSubclass => null;

        // THE TAMER WHIPS (D-053 step 3): the item that swung it says how much the lash heals
        // (TamingRules.WhipHeal; 0 for every combat whip). On its owner's client -- who keeps the
        // Stable -- every creature of theirs the lash passes over is healed, once a swing.
        private float tamerHeal;
        private List<int> healedCreatures;
        private static readonly List<Vector2> LashPoints = new List<Vector2>();

        public override void OnSpawn(IEntitySource source)
        {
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

            if (!Main.dedServ)
            {
                TipFx();
            }
        }

        // EVERY WHIP CRACKS ITS OWN WAY (D-065, 2026-12-13; the owner: "quiero q cada proyectil se
        // sienta unico como en calamity"). As the lash flies its tip leaves what the whip is made of
        // (TipTrail: embers, blood, leaves, petals, motes of energy); where it snaps -- halfway
        // through the swing, when vanilla plays the crack -- it bursts (Crack). Each whip overrides
        // them; visual only, on every client, never on a server.
        private Vector2 lastTip;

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
            LashPoints.Clear();
            Projectile.FillWhipControlPoints(Projectile, LashPoints);

            if (LashPoints.Count < 2)
            {
                return;
            }

            Vector2 tip = LashPoints[LashPoints.Count - 1];
            Vector2 motion = lastTip == Vector2.Zero ? Vector2.Zero : tip - lastTip;
            lastTip = tip;

            Projectile.GetWhipSettings(Projectile, out float timeToFlyOut, out _, out _);

            if ((int)Projectile.ai[0] == (int)(timeToFlyOut / 2f))
            {
                Crack(tip);
            }
            else if (motion.LengthSquared() > 16f && Projectile.ai[0] % 2f == 0f)
            {
                TipTrail(tip, motion);
            }
        }

        private void HealCreatures()
        {
            LashPoints.Clear();
            Projectile.FillWhipControlPoints(Projectile, LashPoints);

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
        private static bool LashTouches(Rectangle box)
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
            List<Vector2> controlPoints =
                new List<Vector2>();

            Projectile.FillWhipControlPoints(
                Projectile,
                controlPoints);

            int pointCount =
                controlPoints.Count;

            if (pointCount < 2)
            {
                return false;
            }

            // A thin cord in the whip's own colour under the sprites. It bridges the gaps
            // the control points open when the lash is at full stretch, and it is what kept
            // each whip recognisable while they were all drawn as bare lines.
            DrawCord(controlPoints);

            Main.instance.LoadProjectile(Type);

            Texture2D texture =
                TextureAssets.Projectile[Type].Value;

            Texture2D glow =
                Glow();

            Rectangle frame =
                texture.Frame(1, SheetFrames, 0, 0);

            int frameHeight =
                frame.Height;

            // The sheet is drawn for a whip swung to the right; mirror it for the other way.
            SpriteEffects effects =
                Projectile.spriteDirection < 0
                    ? SpriteEffects.FlipHorizontally
                    : SpriteEffects.None;

            int segments =
                System.Math.Max(1, pointCount - 2);

            for (int i = 0; i < pointCount - 1; i++)
            {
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
                    Lighting.GetColor(point.ToTileCoordinates());

                Main.EntitySpriteDraw(
                    texture,
                    point - Main.screenPosition,
                    source,
                    color,
                    rotation,
                    FrameOrigin,
                    Projectile.scale,
                    effects,
                    0);

                if (glow != null)
                {
                    Main.EntitySpriteDraw(
                        glow,
                        point - Main.screenPosition,
                        source,
                        Color.White,
                        rotation,
                        FrameOrigin,
                        Projectile.scale,
                        effects,
                        0);
                }
            }

            return false;
        }

        // A whip redrawn with its own light (D-069: tools/gen_weapons.js writes <Name>_Glow.png
        // beside its sheet, laid out the same) shines at full strength over its frames, in a cave
        // too -- the Thorn Lash's bead of venom.
        private static readonly Dictionary<int, Asset<Texture2D>> GlowOf = new Dictionary<int, Asset<Texture2D>>();

        private Texture2D Glow()
        {
            if (!GlowOf.TryGetValue(Type, out Asset<Texture2D> glow))
            {
                string path = Texture + "_Glow";
                glow = ModContent.HasAsset(path) ? ModContent.Request<Texture2D>(path) : null;
                GlowOf[Type] = glow;
            }

            return glow?.Value;
        }

        public override void Unload() => GlowOf.Clear();

        private void DrawCord(List<Vector2> controlPoints)
        {
            Texture2D pixel =
                TextureAssets.MagicPixel.Value;

            int pointCount =
                controlPoints.Count;

            for (int i = 0; i < pointCount - 1; i++)
            {
                Vector2 start =
                    controlPoints[i] - Main.screenPosition;

                Vector2 diff =
                    controlPoints[i + 1] - controlPoints[i];

                float progress =
                    i / (float)System.Math.Max(1, pointCount - 1);

                Color color =
                    Color.Lerp(
                        WhipColor,
                        Color.White,
                        progress * 0.35f) * 0.8f;

                float thickness =
                    MathHelper.Lerp(
                        3f,
                        1.5f,
                        progress);

                Main.EntitySpriteDraw(
                    pixel,
                    start,
                    null,
                    color,
                    diff.ToRotation(),
                    Vector2.Zero,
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
        protected bool OwnerCanUseProjectile()
        {
            if (Projectile.owner < 0 ||
                Projectile.owner >= Main.maxPlayers)
            {
                return false;
            }

            Player player =
                Main.player[Projectile.owner];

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

            return string.IsNullOrEmpty(RequiredSubclass) ||
                SubclassLockHelper.PlayerHasSubclass(
                    player,
                    RequiredSubclass);
        }
    }
}
