using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Bows
{
    // The Woodland Longbow's own arrow (D-065): a long ash arrow with green fletching that sheds a
    // leaf now and then -- the longer it flies, the more it has shed (its gift is distance). It ends
    // in a scatter of leaves. Keeps the ammo's effect: the ammo's arrow wears it.
    public class WoodlandArrow : BowArrow
    {
        private static readonly Color Leaf = new(110, 200, 80);

        protected override Color Hue => Leaf;
        protected override float Length => 80f;
        protected override float HaloOpacity => 0.1f;

        public override void Fly(Projectile p, int age, bool heavy, Color ammo)
        {
            base.Fly(p, age, heavy, ammo);

            if (!Main.dedServ && age > 0 && age % 14 == 0)
            {
                ParticleSystem.Spawn(new PixelParticle(p.Center, new Vector2(Main.rand.NextFloat(-0.5f, 0.5f), 0.4f), Leaf, 40));
            }
        }

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            ShotFx.Shards(p.Center, Leaf, 3, 1.5f, 0.06f, 40, glowing: false);
        }
    }
}
