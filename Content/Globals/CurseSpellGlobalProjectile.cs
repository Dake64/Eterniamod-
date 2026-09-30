using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.Globals
{
    // Remembers which projectiles a curse spell fired (CurseArsenal.IsCurseSpell: the mod's and the
    // vanilla ones), children included -- a Vilethorn's thorns, a Crimson Rod's rain, an Inferno
    // Fork's blast: vanilla spawns them from the projectile (GetSource_FromThis, a Parent source) --
    // so the Ritualist set (2026-09-30) can leave Shadowflame on whatever they hit, and a foe the
    // Initiate's Grimoire hexed takes more from them. Hits land on the owner's client, where the
    // projectile was spawned and tagged.
    public class CurseSpellGlobalProjectile : GlobalProjectile
    {
        public override bool InstancePerEntity => true;

        public bool FromCurseSpell;

        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            if (source is EntitySource_ItemUse use && CurseArsenal.IsCurseSpell(use.Item))
            {
                FromCurseSpell = true;
            }
            else if (source is EntitySource_Parent parent && parent.Entity is Projectile from
                && from.TryGetGlobalProjectile(out CurseSpellGlobalProjectile fromCurse) && fromCurse.FromCurseSpell)
            {
                FromCurseSpell = true;
            }
        }

        // HEX (the Initiate's Grimoire's signature): your curse spells strike a foe you hexed harder,
        // 3% a hex -- every curse spell, the vanilla ones and what the signatures leave behind too.
        public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (!FromCurseSpell || !target.TryGetGlobalNPC(out CurseMarkGlobalNPC mark))
            {
                return;
            }

            float hex = mark.HexBonusFor(projectile.owner);

            if (hex > 0f)
            {
                modifiers.SourceDamage *= 1f + hex;
            }
        }

        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (!FromCurseSpell || projectile.owner < 0 || projectile.owner >= Main.maxPlayers)
            {
                return;
            }

            if (Main.player[projectile.owner].GetModPlayer<CursedMagePlayer>().RitualShadowflame)
            {
                target.AddBuff(BuffID.ShadowFlame, CursedMagePlayer.RitualShadowflameTicks);
            }
        }
    }
}
