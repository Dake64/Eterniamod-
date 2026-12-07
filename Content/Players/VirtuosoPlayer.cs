using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Eternia.Content.Globals;
using Eternia.Content.Progression;
using Eternia.Content.Souls;

namespace Eternia.Content.Players
{
    public class VirtuosoPlayer : ModPlayer
    {
        // =================================================
        // NOTES
        // =================================================

        public List<string> Notes = new();

        public int SelectedNote;

        private readonly string[] AvailableNotes =
        {
            "Do",
            "Re",
            "Mi"
        };

        // =================================================
        // BUFF TIMERS
        // =================================================

        public int DamageBuffTimer;

        public int SpeedBuffTimer;

        // =================================================
        // POST UPDATE
        // =================================================

        public override void PostUpdate()
        {
            if (!IsActiveVirtuoso())
            {
                Notes.Clear();

                SelectedNote = 0;

                DamageBuffTimer = 0;
                SpeedBuffTimer = 0;

                return;
            }

            // =============================================
            // TIMERS
            // =============================================

            if (DamageBuffTimer > 0)
            {
                DamageBuffTimer--;
            }

            if (SpeedBuffTimer > 0)
            {
                SpeedBuffTimer--;
            }
        }

        // =================================================
        // THE KEYS: the note key picks a note, the skill key plays the melody
        // =================================================

        // Read here, where only the owner reads keys. They were read in PostUpdate until
        // 2026-09-24 -- for every copy of every Virtuoso on the client, so your key changed the
        // others' notes and played their melodies on your screen.
        public override void ProcessTriggers(Terraria.GameInput.TriggersSet triggersSet)
        {
            if (!IsActiveVirtuoso())
            {
                return;
            }

            if (EterniaKeybinds.ChangeNote.JustPressed)
            {
                SelectedNote++;

                if (SelectedNote >= AvailableNotes.Length)
                {
                    SelectedNote = 0;
                }

                CombatText.NewText(
                    Player.Hitbox,
                    Color.Yellow,
                    AvailableNotes[SelectedNote]
                );
            }

            if (EterniaKeybinds.SkillKey.JustPressed)
            {
                PlayMelody();
            }
        }

        // =================================================
        // ON HIT ITEM
        // =================================================

        public override void OnHitNPCWithItem(
            Item item,
            NPC target,
            NPC.HitInfo hit,
            int damageDone)
        {
            AddCurrentNote();
        }

        // =================================================
        // ON HIT PROJECTILE
        // =================================================

        public override void OnHitNPCWithProj(
            Projectile proj,
            NPC target,
            NPC.HitInfo hit,
            int damageDone)
        {
            AddCurrentNote();
        }

        // =================================================
        // ADD CURRENT NOTE
        // =================================================

        private void AddCurrentNote()
        {
            if (!IsActiveVirtuoso())
            {
                return;
            }

            if (Notes.Count >= 3)
            {
                return;
            }

            string note =
                AvailableNotes[SelectedNote];

            Notes.Add(note);

            CombatText.NewText(
                Player.Hitbox,
                Color.Cyan,
                note
            );
        }

        // =================================================
        // PLAY MELODY
        // =================================================

        // A refrain holds longer as the world hardens: 10s -> 15s -> 20s. The Virtuoso spends
        // real time performing, so the reward for that time is what grows.
        private static int MelodyDuration()
        {
            return MechanicTier.Current() switch
            {
                >= MechanicTier.Perfected => 1200,
                >= MechanicTier.Deepened => 900,
                _ => 600,
            };
        }

        private void PlayMelody()
        {
            if (Notes.Count < 3)
            {
                return;
            }

            string melody =
                string.Join("-", Notes);

            // =============================================
            // DO RE MI
            // =============================================

            if (melody == "Do-Re-Mi")
            {
                DamageBuffTimer = MelodyDuration();

                // PERFECTED: the Virtuoso plays in harmony -- a single melody now carries
                // BOTH refrains, so you stop having to choose between war and speed.
                if (MechanicTier.Current() >= MechanicTier.Perfected)
                {
                    SpeedBuffTimer = DamageBuffTimer;
                }

                for (int i = 0; i < 15; i++)
                {
                    Dust.NewDust(
                        Player.position,
                        Player.width,
                        Player.height,
                        DustID.Torch
                    );
                }

                CombatText.NewText(
                    Player.Hitbox,
                    Color.Red,
                    "Melody of War"
                );
            }

            // =============================================
            // MI RE DO
            // =============================================

            else if (melody == "Mi-Re-Do")
            {
                SpeedBuffTimer = MelodyDuration();

                if (MechanicTier.Current() >= MechanicTier.Perfected)
                {
                    DamageBuffTimer = SpeedBuffTimer;
                }

                for (int i = 0; i < 15; i++)
                {
                    Dust.NewDust(
                        Player.position,
                        Player.width,
                        Player.height,
                        DustID.GemEmerald
                    );
                }

                CombatText.NewText(
                    Player.Hitbox,
                    Color.Green,
                    "Melody of Speed"
                );
            }

            // =============================================
            // RE MI RE
            // =============================================

            else if (melody == "Re-Mi-Re")
            {
                foreach (NPC npc in Main.npc)
                {
                    if (!npc.active || npc.friendly)
                    {
                        continue;
                    }

                    if (Vector2.Distance(
                        npc.Center,
                        Player.Center) <= 500f)
                    {
                        npc.AddBuff(
                            BuffID.Confused,
                            300
                        );

                        // The mod's own chill (40% less movement, bosses 15%): until 2026-12-06
                        // this was vanilla's Slow, a PLAYER debuff that did nothing to a foe.
                        ElementalStatusGlobalNPC.Chill(npc, deep: false, 300);
                    }
                }

                for (int i = 0; i < 20; i++)
                {
                    Dust.NewDust(
                        Player.position,
                        Player.width,
                        Player.height,
                        DustID.PurpleTorch
                    );
                }

                CombatText.NewText(
                    Player.Hitbox,
                    Color.Purple,
                    "Dissonance"
                );
            }

            else
            {
                CombatText.NewText(
                    Player.Hitbox,
                    Color.Gray,
                    "Failed Melody"
                );
            }

            Notes.Clear();
        }

        // =================================================
        // DAMAGE BUFF
        // =================================================

        public override void ModifyWeaponDamage(
            Item item,
            ref StatModifier damage)
        {
            if (!IsActiveVirtuoso())
            {
                return;
            }

            if (DamageBuffTimer > 0)
            {
                damage += 0.10f;
            }
        }

        // =================================================
        // SPEED BUFF
        // =================================================

        public override void PostUpdateRunSpeeds()
        {
            if (!IsActiveVirtuoso())
            {
                return;
            }

            if (SpeedBuffTimer > 0)
            {
                Player.moveSpeed += 0.20f;
            }
        }

        public bool IsActiveVirtuoso()
        {
            var soul =
                Player.GetModPlayer<EterniaPlayer>();

            return soul.HasClassSoulNow &&
                soul.EffectiveSoul == SoulId.Ranger &&
                Player.GetModPlayer<SubclassPlayer>().CurrentSubclass ==
                "Virtuoso";
        }

        // =================================================
        // GET CURRENT NOTE
        // =================================================

        public string GetCurrentNote()
        {
            return AvailableNotes[SelectedNote];
        }
    }
}
