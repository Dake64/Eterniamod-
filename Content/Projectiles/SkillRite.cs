using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.UI;

namespace Eternia.Content.Projectiles
{
    // THE OPENING OF A CLASS SKILL, IN THE WORLD (D-086, 2026-12-26: "mejorar visualmente las habilidades
    // de las subclases"). It hurts nothing and touches nothing: a projectile only because the game already
    // shows those to everyone, so the others see it too. It stays on its owner and is drawn behind them
    // (RiteArt). What the owner's own screen does is RiteScreenUI's, and only theirs.
    //
    //   ai[0]     the RiteKind
    //   ai[1]     a number of that kind's (the Discharge's heat, the suit it assembles)
    //   ai[2]     another (1: the Discharge is an OVERLOAD)
    //   velocity  a direction, for the one that has it; it never moves
    public class SkillRite : ModProjectile
    {
        public override string Texture => "Terraria/Images/MagicPixel";

        private int age;
        private int closing;

        private RiteKind Kind => (RiteKind)(int)Projectile.ai[0];

        // From where the skill is used: the owner's client.
        public static void Perform(Player player, RiteKind kind, float value = 0f, float other = 0f, Vector2 way = default)
        {
            if (player.whoAmI != Main.myPlayer)
            {
                return;
            }

            Projectile.NewProjectile(
                player.GetSource_FromThis(), player.Center, way, ModContent.ProjectileType<SkillRite>(),
                0, 0f, player.whoAmI, (float)kind, value, other);

            RiteScreenUI.Fire(kind, value, other);
        }

        public override void SetStaticDefaults()
        {
            // The column of light is taller than the screen.
            ProjectileID.Sets.DrawScreenCheckFluff[Type] = 900;
        }

        public override void SetDefaults()
        {
            Projectile.width = 2;
            Projectile.height = 2;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 7200;   // it ends itself
        }

        public override bool ShouldUpdatePosition() => false;

        public override bool? CanDamage() => false;

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];

            if (!owner.active || owner.dead)
            {
                Projectile.Kill();
                return;
            }

            Projectile.Center = owner.MountedCenter;
            age++;

            // The crown is worn as long as the Ascension lasts, on every screen (AscensionTicks runs on
            // the copies too); then it goes out.
            bool worn = Kind == RiteKind.Ascension && closing == 0 &&
                owner.GetModPlayer<AdvancedSummonerPlayer>().Ascended;

            if (age >= RiteArt.LifeOf(Kind) && !worn && (Kind != RiteKind.Ascension || ++closing > RiteArt.CrownFades))
            {
                Projectile.Kill();
                return;
            }

            if (!Main.dedServ && age < 30)
            {
                Lighting.AddLight(Projectile.Center, RiteArt.LightOf(Kind, Projectile.ai[1], Projectile.ai[2]).ToVector3() * (1f - age / 30f));
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            RiteArt.Draw(Kind, Projectile.Center, age, closing, Projectile.ai[1], Projectile.ai[2], Projectile.velocity);
            return false;
        }
    }
}
