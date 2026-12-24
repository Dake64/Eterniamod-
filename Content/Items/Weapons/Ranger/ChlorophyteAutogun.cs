using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Ranger
{    // RIFLE, before Plantera (chlorophyte). A semi-automatic chlorophyte rifle: when its bullet does a
    // weak point's verb, the point bursts into spores that poison every foe within six tiles. 0.93x the
    // Megashark (GunDps; the spores are a status, not counted).
    public class ChlorophyteAutogun : GunnerGun
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/GunslingerGuns.js.
        public override Vector2 HeldGrip => new Vector2(21f, 19f);

        public override Vector2 HeldMuzzle => new Vector2(66f, 11f);

        public override float HeldRecoil => 0.12f;

        public override float HeldKickback => 3.0f;

        public override bool HeldTwoHanded => true;

        // Its own round (D-065); it keeps the ammo's effect: the ammo's bullet wears it.
        public override int Round => ModContent.ProjectileType<SporeRound>();

        public const float SporeRadius = 96f;
        public const int SporeTicks = 240;

        public override GunFamily Family => GunFamily.Rifle;

        public override void SetDefaults()
        {
            SetGunDefaults(86, 20, ItemRarityID.Lime, shootSpeed: 16f, knockBack: 4f);
            Item.width = 66;
            Item.height = 28;
        }

        public override void OnWeakPoint(Player player, NPC target, WeakVerb verb)
        {
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!npc.friendly && npc.lifeMax > 5 && Vector2.Distance(npc.Center, target.Center) <= SporeRadius)
                {
                    npc.AddBuff(BuffID.Poisoned, SporeTicks);
                }
            }

            Particles.ParticleBursts.Puff(target.Center, new Color(110, 220, 110), 10, 40);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.ChlorophyteBar, 16)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}