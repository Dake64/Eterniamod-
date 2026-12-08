using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Taming;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mythic;
using Eternia.Content.Taming;

namespace Eternia.Content.NPCs.Mythic
{
    // THE PHOENIX (D-053 step 5): a bird of fire, the Underworld after a mechanical boss. It hangs
    // in the air off its prey, throws fans of FLAMES, and the first time it dies it is REBORN in a
    // burst with half its life (CheckDead, the server; ai[3] = 1 once it has been). ai[0] = the
    // side it hovers on, ai[1] = the volley clock, ai[2] = volleys since it changed sides.
    // Tamed, its bite burns with hellfire, it is reborn once each time it is called, and in its
    // PRIMAL FORM it throws a ring of flames.
    public class Phoenix : MythicCreature
    {
        private const int VolleyTicks = 100;
        private const int FlameHit = 56;

        private bool wasReborn;

        protected override int FrameTicks => 5;
        protected override int MaterialType => ModContent.ItemType<PhoenixEmber>();

        public override void SetDefaults()
        {
            NPC.width = 44;
            NPC.height = 40;
            NPC.lifeMax = 1500;
            NPC.defense = 26;
            NPC.damage = 70;
            NPC.knockBackResist = 0.4f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.lavaImmune = true;
            NPC.value = 5000f;
            NPC.rarity = 2;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath4;
            NPC.aiStyle = -1;
            NPC.buffImmune[BuffID.OnFire] = true;
            NPC.buffImmune[BuffID.OnFire3] = true;
            CentreSheet(64);
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (!Main.hardMode || !NPC.downedMechBossAny || !spawnInfo.Player.ZoneUnderworldHeight ||
                spawnInfo.PlayerSafe || spawnInfo.Invasion)
            {
                return 0f;
            }

            return 0.06f;
        }

        public override void AI()
        {
            Lighting.AddLight(NPC.Center, 1f, 0.55f, 0.15f);

            // Every client sees the rebirth it was told of.
            if (NPC.ai[3] == 1f && !wasReborn)
            {
                wasReborn = true;
                Rebirth();
            }

            Player prey = Hunt();

            if (prey == null)
            {
                Leave();
                return;
            }

            if (NPC.ai[0] == 0f)
            {
                NPC.ai[0] = prey.Center.X > NPC.Center.X ? -1f : 1f;
            }

            float bob = (float)Math.Sin(Main.GameUpdateCount * 0.05f + NPC.whoAmI) * 30f;
            Fly(prey.Center + new Vector2(NPC.ai[0] * 180f, -140f + bob), 8f, 20f);
            Face(prey.Center.X);

            if (++NPC.ai[1] >= VolleyTicks && Server)
            {
                NPC.ai[1] = 0f;
                Vector2 aim = (prey.Center - NPC.Center).SafeNormalize(Vector2.UnitX) * 9f;

                for (int i = -1; i <= 1; i++)
                {
                    Shoot<PhoenixFlame>(NPC.Center, aim.RotatedBy(i * 0.22f), FlameHit);
                }

                if (++NPC.ai[2] >= 3f)
                {
                    NPC.ai[2] = 0f;
                    NPC.ai[0] = -NPC.ai[0];
                }

                NPC.netUpdate = true;
            }

            NPC.rotation = MathHelper.Clamp(NPC.velocity.X * 0.03f, -0.3f, 0.3f);
        }

        // The server: the first death is not the last.
        public override bool CheckDead()
        {
            if (NPC.ai[3] == 1f)
            {
                return true;
            }

            NPC.ai[3] = 1f;
            NPC.life = (int)(NPC.lifeMax * TamingRules.RebornLife);
            NPC.netUpdate = true;
            return false;
        }

        private void Rebirth()
        {
            if (Main.dedServ)
            {
                return;
            }

            SoundEngine.PlaySound(SoundID.Item74, NPC.Center);
            ParticleBursts.Flash(NPC.Center, new Color(255, 170, 60), 1, 5, 16);
            ParticleBursts.Ring(NPC.Center, new Color(255, 120, 30), 8f, 90f, 24, 3);
            ParticleBursts.Sparks(NPC.Center, new Color(255, 200, 90), 20, 7f, 26);
            CombatText.NewText(NPC.Hitbox, new Color(255, 160, 60), "REBORN!", true);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(BuffID.OnFire3, 180);
        }
    }
}
