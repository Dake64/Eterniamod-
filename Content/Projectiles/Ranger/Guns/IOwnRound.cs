namespace Eternia.Content.Projectiles.Ranger.Guns
{
    // A gun that fires its own round (D-065). If it converts its ammo, every bullet becomes the round
    // and the ammo adds only its damage, knockback and speed (Calamity's way). If not, the ammo's own
    // bullet flies as vanilla made it -- the Chlorophyte seeks, the Explosive bursts, the Ichor
    // melts -- dressed in the round's look, with the ammo's colour as an accent (GunRoundLook).
    public interface IOwnRound
    {
        // The round's projectile type (a GunRound).
        int Round { get; }

        bool ConvertsAmmo { get; }
    }
}
