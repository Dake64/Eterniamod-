using Microsoft.Xna.Framework;

using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Items.Weapons.Boss;
using Eternia.Content.Projectiles.Bosses;

namespace Eternia.Content.NPCs.Bosses
{
    // PROTOTYPE-02, THE VESSEL REPAIRED. The Failed Vessel rebuilt for Hardmode: every crack mended
    // with gold, crowned and haloed, its chains reforged into wings, a sword in one hand and an orb
    // of light in the other (the owner: "rediseña el 02 reparado y que se vea mas majestuoso",
    // D-057; the art is in tools/gen_bosses.ps1). Sturdier, faster, and its core already ruptures
    // in phase 2. Same brain as Prototype-01 (in PrototypeBoss); this version only turns the dials
    // up and drops Hardmode-tier salvage.
    [AutoloadBossHead]
    public class Prototype02 : PrototypeBoss
    {
        protected override int BaseLife => 24000;
        protected override int BaseContactDamage => 70;
        protected override int Phase3ContactDamage => 108;
        protected override int BaseDefense => 34;
        protected override int GoldValue => 20;

        protected override float ProjectileDamageScale => 1.7f;
        protected override float SpeedScale => 1.15f;
        protected override int ExtraDrones => 2;
        protected override bool VentsInPhase2 => true;

        // Its energy is gold, never 01's violet; broken, its gold and ivory tarnish toward bronze.
        protected override Color TintBroken => new Color(190, 140, 110);
        protected override Color CoreColor => new Color(255, 205, 95);

        // 01's layout at 1.15x, lifted the same 32 art px so the body is centred in its frame.
        protected override float ArtScale => 1.15f;
        protected override float CoreLift => 64f;

        // Its shots burn gold, like its core (PrototypeShotColors).
        protected override float ShotColour => PrototypeShotColors.Repaired;

        // Gold dust falls from where the sprite shines: the tips of its wing blades, its halo and
        // the orb in its raised hand (layout units from the core; see tools/gen_bosses.ps1).
        private static readonly Vector2[] GlitterSpots =
        {
            new Vector2(-59f, -21f), new Vector2(-56f, -40f), new Vector2(-38f, -48f), new Vector2(-21f, -45f),
            new Vector2(59f, -21f), new Vector2(56f, -40f), new Vector2(38f, -48f), new Vector2(21f, -45f),
            new Vector2(0f, -40f), new Vector2(-15f, -25f), new Vector2(15f, -25f), new Vector2(-11f, -36f),
            new Vector2(11f, -36f), new Vector2(-34.5f, -18f), new Vector2(-34.5f, -18f),
        };

        protected override void EmberSpot(out Vector2 offset, out Vector2 velocity)
        {
            offset = GlitterSpots[Main.rand.Next(GlitterSpots.Length)] + Main.rand.NextVector2Circular(2f, 2f);

            // The sprite turns to face the player; the orb's hand turns with it.
            if (NPC.spriteDirection == 1)
            {
                offset.X = -offset.X;
            }

            velocity = new Vector2(Main.rand.NextFloat(-0.25f, 0.25f), Main.rand.NextFloat(0.2f, 0.7f));
        }

        protected override void ConfigureLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<RefinedPrototypeCore>(), 1, 10, 18));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SoulAlloy>(), 1, 4, 7));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SoulforgedGreatsaber>()));
        }
    }
}
