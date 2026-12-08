using Microsoft.Xna.Framework;

using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Mythic;

namespace Eternia.Content.NPCs.Mythic
{
    // The mod's mythic creatures in the wild (D-053 step 5, docs/beast-tamer-taming.md section 4):
    // the Griffin, the Manticore, the Phoenix, the Hydra and the Star Dragon. They appear for every
    // player in their biome and stage; whoever does not tame them hunts them for their material.
    // Only a Beast Tamer can tame one (TameSpeciesRegistry: TamerOnly), the usual way: weaken it,
    // carry its DELICACY, lash it with a whip, feed it (TamingGlobalNPC works on them as on any
    // vanilla creature: while subdued it has no AI at all). None is a boss.
    //
    // The sheet (tools/gen_mythics.ps1, 2x2, facing LEFT like vanilla's) holds MoveFrames frames
    // to move and, under them, as many again: the tamed creature's PRIMAL look (TameSpecies.
    // PrimalLook). The wild one only ever shows the first set.
    //
    // Multiplayer (D-037): the server decides -- states change and shots are fired only there, and
    // NPC.ai travels with the NPC; every client moves and draws it.
    public abstract class MythicCreature : ModNPC
    {
        public const int MoveFrames = 4;

        protected abstract int FrameTicks { get; }
        protected abstract int MaterialType { get; }
        protected virtual int MaterialMin => 1;
        protected virtual int MaterialMax => 3;

        // A flyer's sheet is centred on its hitbox (vanilla stands every sheet on the hitbox's
        // bottom); a walker stands on its feet.
        protected virtual bool Flies => true;

        protected bool Server => Main.netMode != NetmodeID.MultiplayerClient;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = MoveFrames * 2;
        }

        // Sets the body; call it last in SetDefaults, once width and height are known.
        protected void CentreSheet(int frameHeight)
        {
            if (Flies)
            {
                DrawOffsetY = (frameHeight - NPC.height) / 2f - 4f;
            }
        }

        public override void FindFrame(int frameHeight)
        {
            NPC.spriteDirection = NPC.direction;

            if (++NPC.frameCounter >= FrameTicks)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;
            }

            if (NPC.frame.Y >= frameHeight * MoveFrames || NPC.frame.Y < 0)
            {
                NPC.frame.Y = 0;
            }
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(MaterialType, 1, MaterialMin, MaterialMax));
        }

        // The player it hunts (null when there is none left to hunt).
        protected Player Hunt()
        {
            NPC.TargetClosest(false);
            Player player = Main.player[NPC.target];

            return player.active && !player.dead ? player : null;
        }

        // No one left: it flies off.
        protected void Leave()
        {
            NPC.velocity.Y -= 0.15f;
            NPC.velocity.X *= 0.98f;
        }

        protected void Fly(Vector2 to, float speed, float inertia)
        {
            Vector2 want = (to - NPC.Center).SafeNormalize(Vector2.Zero) * speed;
            NPC.velocity = (NPC.velocity * (inertia - 1f) + want) / inertia;
        }

        protected void Face(float towardX)
        {
            NPC.direction = towardX > NPC.Center.X ? 1 : -1;
        }

        // One shot, fired by the server. hit = what it should take off a player: a hostile shot
        // hurts a player for twice its own damage (vanilla's Projectile.Damage, read off
        // tModLoader.dll), so it carries half -- the way vanilla's own enemies fire
        // (NPC.GetAttackDamage_ForProjectiles: the normal and the expert value).
        protected void Shoot<T>(Vector2 from, Vector2 velocity, int hit) where T : MythicShot
        {
            if (!Server)
            {
                return;
            }

            int damage = NPC.GetAttackDamage_ForProjectiles(hit / 2f, hit * 0.4f);
            MythicShot.Fire(NPC.GetSource_FromAI(), from, velocity, ModContent.ProjectileType<T>(), damage, 2f, wild: true);
        }
    }
}
