using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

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
    // in tools/gen_bosses.ps1). The whole fight lives in PrototypeBoss; this version keeps the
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

        // It has no sword, only its claws: its rush rakes violet claw marks.
        protected override int SlashType => ModContent.ProjectileType<PrototypeClawSlash>();

        // What leaks out of it hunts you: wisps of its soul-fire, not drones.
        protected override int SeekerType => ModContent.ProjectileType<PrototypeSoulWisp>();

        // It is still chained, and it lashes its chains at you.
        protected override bool HasChains => true;

        // Phase 3: its chains SNAP. Links burst from both shackles and from where the four anchors
        // held it, with a ring of violet from each wrist and the clank of breaking iron.
        protected override void BreakApart(Vector2 soul)
        {
            Color iron = new Color(122, 108, 148);

            foreach (float side in new[] { -1f, 1f })
            {
                Vector2 shackle = NPC.Center + new Vector2(side * PrototypeChainLash.Shackle.X, PrototypeChainLash.Shackle.Y);
                ParticleBursts.Sparks(shackle, iron, 18, 9f, 34);
                ParticleBursts.Sparks(shackle, CoreColor, 12, 7f, 26);
                ParticleBursts.Ring(shackle, CoreColor, 8f, 90f, 20, 2);

                for (int i = 0; i < 10; i++)
                {
                    Dust d = Dust.NewDustDirect(shackle - new Vector2(12f), 24, 24, DustID.Iron, side * 4f, -2f, 0, default, 1.3f);
                    d.velocity += Main.rand.NextVector2Circular(3f, 3f);
                }
            }

            SoundEngine.PlaySound(SoundID.Unlock with { Pitch = -0.5f, Volume = 1f }, NPC.Center);
            SoundEngine.PlaySound(SoundID.NPCHit4 with { Pitch = -0.3f }, NPC.Center);
        }
        protected override int ChipDust() => Main.rand.NextBool() ? DustID.Bone : DustID.Iron;
        protected override Color DeathSmoke => new Color(48, 36, 66);

        // The violet flames the sprite shows licking off its body (the same spots as the "spots"
        // list in tools/gen_bosses.ps1, in art pixels from the core): embers rise off them.
        private static readonly Vector2[] FlameSpots =
        {
            new Vector2(0f, -40f), new Vector2(-11f, -30f), new Vector2(11f, -33f),
            new Vector2(-20f, -22f), new Vector2(21f, -23f), new Vector2(-27f, -6f), new Vector2(28f, -4f),
            new Vector2(-37f, 17f), new Vector2(37f, 17f), new Vector2(-17f, 26f), new Vector2(17f, 25f),
            new Vector2(-19f, 55f), new Vector2(21f, 65f), new Vector2(-23f, 79f), new Vector2(25f, 83f),
            new Vector2(-11f, 94f), new Vector2(14f, 98f),
        };

        protected override void EmberSpot(out Vector2 offset, out Vector2 velocity)
        {
            offset = FlameSpots[Main.rand.Next(FlameSpots.Length)] + Main.rand.NextVector2Circular(2f, 2f);

            // The sprite turns to face the player; the flames turn with it.
            if (NPC.spriteDirection == 1)
            {
                offset.X = -offset.X;
            }

            velocity = new Vector2(Main.rand.NextFloat(-0.3f, 0.3f), -Main.rand.NextFloat(0.5f, 1.3f));
        }

        protected override void ConfigureLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<PrototypeCore>(), 1, 8, 15));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SoulAlloy>(), 1, 2, 4));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SoulforgedSabre>()));

            // Every kill drops the module; only the FIRST one a character absorbs does anything
            // (once per character, see the item). Extra copies are for other players, or coin.
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<PrototypeLearningModule>()));
        }
    }
}
