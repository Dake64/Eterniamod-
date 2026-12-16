using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Items;
using Eternia.Content.Items.Weapons.Fighter;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles
{
    // EVERY FIST LANDS ITS OWN WAY (D-065, 2026-12-13; the owner: "quiero q cada proyectil se
    // sienta unico como en calamity"). The thirteen fists already threw their own hand
    // (<Name>_Punch.png) and shed their own dust, but every one of them LANDED the same: a spray
    // of torch dust. This sheet gives each fist the colour of its swoosh (the knuckle colour of
    // its hand in tools/gen_punches.ps1) and an impact of its own. Visual only, on the client
    // that sees it: it never touches a number. Inside the gates the gate's colour still bursts on
    // top (FighterPunchProjectile), so the power-up keeps showing.
    public static class PunchLook
    {
        public static Color Swoosh(IFistWeapon fist) => fist switch
        {
            TrainingGauntlet => new Color(248, 248, 255),
            PaddedFists => new Color(216, 200, 168),
            IronKnuckles => new Color(200, 204, 210),
            ProspectorsGauntlets => new Color(255, 224, 96),
            ThornfistGauntlets => new Color(200, 255, 96),
            BloodfeastGauntlets => new Color(255, 106, 114),
            MoltenKnuckles => new Color(255, 122, 32),
            MythrilBrawlers => new Color(160, 232, 255),
            NightfallGauntlets => new Color(255, 208, 64),
            HallowedKnuckles => new Color(255, 224, 112),
            PlaguebringerFists => new Color(138, 176, 64),
            LuminiteKnuckles => new Color(120, 224, 216),
            EternalFury => new Color(160, 96, 255),
            _ => new Color(230, 220, 200),
        };

        // at: where the knuckles met the target; direction: the punch's flight.
        public static void Impact(IFistWeapon fist, Vector2 at, Vector2 direction)
        {
            if (Main.dedServ)
            {
                return;
            }

            Color color = Swoosh(fist);

            switch (fist)
            {
                case TrainingGauntlet:
                    // A bare knuckle: a white pop and a little dust.
                    ParticleBursts.Flash(at, color, 1, 2, 6);
                    ParticleBursts.Puff(at, new Color(180, 180, 190), 2, 20);
                    break;

                case PaddedFists:
                    // Padded: a soft cushion of cloth dust, no flash.
                    ParticleBursts.Puff(at, color, 5, 28);
                    ParticleBursts.Ring(at, color, 4f, 16f, 12, 1);
                    break;

                case IronKnuckles:
                    // Iron on bone: hot metal sparks thrown on through the target.
                    ShotFx.Cone(at, direction, new Color(255, 200, 120), 6, 6f, 0.5f, 12);
                    ParticleBursts.Flash(at, color, 1, 2, 6);
                    break;

                case ProspectorsGauntlets:
                    // A prospector's luck: coins spill out and fall, one glints.
                    ShotFx.Shards(at, color, 5, 3f, 0.25f, 34);
                    ShotFx.Twinkle(at, new Color(255, 248, 200), 3, 14);
                    break;

                case ThornfistGauntlets:
                    // Thorns snap off into the target, dull green.
                    ShotFx.Shards(at, new Color(106, 154, 58), 6, 3f, 0.12f, 24, glowing: false);
                    ParticleBursts.Flash(at, color, 1, 2, 6);
                    break;

                case BloodfeastGauntlets:
                    // The feast: a splash of dark blood that falls.
                    ShotFx.Shards(at, new Color(176, 30, 45), 7, 3f, 0.22f, 28, glowing: false);
                    ParticleBursts.Flash(at, color, 1, 2, 6);
                    break;

                case MoltenKnuckles:
                    // Molten: a burst of heat, embers rising, a wisp of smoke.
                    ParticleBursts.Flash(at, color, 1, 3, 8);
                    ShotFx.Shards(at, new Color(255, 180, 70), 6, 2.5f, -0.05f, 26);
                    ParticleBursts.Puff(at, new Color(70, 50, 45), 2, 30);
                    break;

                case MythrilBrawlers:
                    // Frost: ice shatters, a cold glint.
                    ShotFx.Shards(at, color, 6, 3f, 0.18f, 24);
                    ShotFx.Twinkle(at, new Color(230, 250, 255), 3, 14, diagonal: true);
                    break;

                case NightfallGauntlets:
                    // Nightfall: a ring of dusk closes on the hit, ichor spatters.
                    ParticleBursts.Ring(at, new Color(90, 70, 140), 22f, 4f, 14, 2);
                    ShotFx.Shards(at, color, 4, 2.5f, 0.2f, 22);
                    break;

                case HallowedKnuckles:
                    // Hallowed: a cross of holy light and a bright ring.
                    ShotFx.Twinkle(at, new Color(255, 250, 220), 5, 16);
                    ParticleBursts.Ring(at, color, 3f, 22f, 14, 1);
                    break;

                case PlaguebringerFists:
                    // The plague: a sick cloud, bubbles drifting up out of it.
                    ParticleBursts.Puff(at, color, 4, 40);
                    ParticleBursts.Motes(at, new Color(216, 255, 144), 4, 8f, 34);
                    break;

                case LuminiteKnuckles:
                    // Luminite pulls: a ring that falls inward, arcs at its heart.
                    ParticleBursts.Ring(at, color, 28f, 3f, 14, 2);
                    ShotFx.Crackle(at, new Color(220, 255, 250), 3, 18f, 8);
                    break;

                case EternalFury:
                    // Fury: a violet blast, a wide ring and golden arcs.
                    ParticleBursts.Flash(at, color, 2, 4, 10);
                    ParticleBursts.Ring(at, color, 4f, 30f, 16, 2);
                    ShotFx.Crackle(at, new Color(208, 176, 96), 3, 24f, 8);
                    break;

                default:
                    // A fist this sheet does not know (a future one, a modded one).
                    ParticleBursts.Flash(at, color, 1, 2, 6);
                    ParticleBursts.Puff(at, color, 3, 24);
                    break;
            }
        }
    }
}