using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Globals;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Progression;

namespace Eternia.Content.Projectiles.Mage
{
    // THE SAGE'S ELEMENT (D-077, 2026-12-24): a ball of one of the four, in its own matter. It leaves its element
    // on the foe it strikes; when the next to strike it is of another, the two react (ReactionBurst), and
    // what comes of it depends on the pair.
    public class SageOrb : StaffSpell
    {
        protected override int Lasts => 110;

        protected override int Size => 14;

        public override bool Steered => false;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.tileCollide = true;
        }

        protected override void Begins()
        {
            Projectile.penetrate = Element == Progression.ElementalAttunement.Wind ? 2 : 1;
        }

        protected override void Lives()
        {
            Color light = SpellArt.Tones(Element)[1];
            Lighting.AddLight(Projectile.Center, light.ToVector3() * 0.6f);

            if (!Main.dedServ && Age % 2 == 0)
            {
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center + Main.rand.NextVector2Circular(6f, 6f), -Projectile.velocity * 0.08f, SpellArt.Tones(Element)[Main.rand.Next(1, 3)], 18, Main.rand.NextBool(3) ? 2 : 1));
            }
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            int with = target.GetGlobalNPC<ElementalReactionNPC>().Meets(Element);

            if (with >= 0 && Mine)
            {
                Spawn<ReactionBurst>(target.Center, Vector2.Zero, ElementalSageScepter.ReactionShare, ReactionBurst.Of(Element, with));
            }
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item10 with { Volume = 0.4f, Pitch = 0.3f }, Projectile.Center);
            ShotFx.Shards(Projectile.Center, SpellArt.Tones(Element)[1], 8, 3f, 0.08f, 24);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            SpellArt.Orb(Projectile.Center, 9f, Element, Age, Projectile.velocity);
            return false;
        }
    }
}
