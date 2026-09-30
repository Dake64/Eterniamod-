using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.Globals
{
    // The marks two curse signatures leave on a foe (2026-09-30, CurseSignatures):
    //   HEX (the Initiate's Grimoire): up to five hexes, 5 s from the last; your curse spells strike
    //     a hexed foe 3% harder a hex (CurseSpellGlobalProjectile reads it) -- only the hexer's.
    //   SENTENCE (the Scepter of the End): the first hit starts 3 s; every Scepter hit meanwhile
    //     stores a share of its damage; when the time is up the stored damage strikes the foe.
    // Hits land on the client that owns the projectile, so the marks live there; the sentence's
    // blow is struck from there too (SimpleStrikeNPC carries it to the server).
    public class CurseMarkGlobalNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        public int HexStacks;
        public int HexTicks;
        public int HexOwner = -1;

        public int SentenceTicks;
        public float SentenceStored;
        public int SentenceOwner = -1;

        public static void AddHex(NPC npc, int owner)
        {
            if (!npc.TryGetGlobalNPC(out CurseMarkGlobalNPC mark))
            {
                return;
            }

            if (mark.HexOwner != owner)
            {
                mark.HexStacks = 0;
                mark.HexOwner = owner;
            }

            mark.HexStacks = System.Math.Min(CurseSignatures.HexMax, mark.HexStacks + 1);
            mark.HexTicks = CurseSignatures.HexTicks;
        }

        // What a curse spell of `owner` gains against this foe.
        public float HexBonusFor(int owner)
        {
            return HexStacks > 0 && HexOwner == owner ? HexStacks * CurseSignatures.HexShare : 0f;
        }

        public static void AddSentence(NPC npc, int owner, float stored)
        {
            if (!npc.TryGetGlobalNPC(out CurseMarkGlobalNPC mark))
            {
                return;
            }

            if (mark.SentenceTicks <= 0 || mark.SentenceOwner != owner)
            {
                mark.SentenceTicks = CurseSignatures.SentenceTicks;
                mark.SentenceStored = 0f;
                mark.SentenceOwner = owner;
            }

            mark.SentenceStored += stored;
        }

        public override void PostAI(NPC npc)
        {
            if (HexTicks > 0 && --HexTicks == 0)
            {
                HexStacks = 0;
                HexOwner = -1;
            }

            if (HexStacks > 0 && Main.netMode != NetmodeID.Server && Main.rand.NextBool(12))
            {
                // A ring of hexes over the foe, one mote per hex.
                for (int i = 0; i < HexStacks; i++)
                {
                    float angle = Main.GlobalTimeWrappedHourly * 3f + MathHelper.TwoPi * i / HexStacks;
                    Vector2 at = npc.Top + new Vector2(0f, -14f) + angle.ToRotationVector2() * new Vector2(14f, 5f);
                    Dust d = Dust.NewDustPerfect(at, DustID.PurpleTorch, Vector2.Zero, 0, default, 0.9f);
                    d.noGravity = true;
                }
            }

            if (SentenceTicks <= 0)
            {
                return;
            }

            SentenceTicks--;

            if (Main.netMode != NetmodeID.Server && SentenceTicks % 15 == 0)
            {
                // The sentence closes in: a crimson ring that tightens as the time runs out.
                float radius = 18f + 30f * SentenceTicks / (float)CurseSignatures.SentenceTicks;

                for (int i = 0; i < 10; i++)
                {
                    Vector2 at = npc.Center + (MathHelper.TwoPi * i / 10f).ToRotationVector2() * radius;
                    Dust d = Dust.NewDustPerfect(at, DustID.RedTorch, Vector2.Zero, 0, default, 1.1f);
                    d.noGravity = true;
                }
            }

            if (SentenceTicks > 0)
            {
                return;
            }

            int damage = (int)SentenceStored;
            int owner = SentenceOwner;
            SentenceStored = 0f;
            SentenceOwner = -1;

            if (damage <= 0 || owner != Main.myPlayer || Main.netMode == NetmodeID.Server || !npc.active || npc.dontTakeDamage)
            {
                return;
            }

            npc.SimpleStrikeNPC(damage, Main.player[owner].Center.X < npc.Center.X ? 1 : -1, false, 0f, DamageClass.Magic);
            Main.player[owner].GetModPlayer<CursedMagePlayer>().TitheFor(npc);

            for (int i = 0; i < 24; i++)
            {
                Dust d = Dust.NewDustPerfect(npc.Center, DustID.RedTorch, Main.rand.NextVector2Circular(6f, 6f), 0, default, 1.5f);
                d.noGravity = true;
            }
        }
    }
}
