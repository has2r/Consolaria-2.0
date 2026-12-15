using Terraria.ModLoader;

namespace Consolaria.Content.Items.Kites.Custom;

sealed class ArchWyvernKite : BaseKiteItem {
    protected override int SetKiteProjectileType()
        => ModContent.ProjectileType<ArchWyvernKiteProjectile>();
}
