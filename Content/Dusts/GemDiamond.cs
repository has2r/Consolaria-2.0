using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace Consolaria.Content.Dusts;

sealed class GemDiamond : ModDust {
    public override Color? GetAlpha(Dust dust, Color lightColor) => new Color(255, 255, 255, 0).MultiplyRGBA(dust.color);

    public override bool Update(Dust dust) {
        dust.BasicDust();

        if (dust.customData != null && dust.customData is Player) {
            Player player = (Player)dust.customData;
            dust.position += player.position - player.oldPosition;
        }
        else if (dust.customData != null && dust.customData is Projectile) {
            Projectile projectile = (Projectile)dust.customData;
            if (projectile.active)
                dust.position += projectile.position - projectile.oldPosition;
        }

        return false;
    }
}
