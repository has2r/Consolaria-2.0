using Microsoft.Xna.Framework;

using Terraria;

namespace Consolaria.Content.Items.Kites.Custom;

public sealed class ArchWyvernKiteProjectile : BaseKiteProjectile {
    protected override KiteInfo SetKiteInfo()
        => new() {
            SegmentsCount = 11,
            SegmentsCountToDraw = 11,
            LengthBetweenBodySegments = 22f,
            BodyXPositionOffset = -12,
            HeadYPositionOffset = -6,
            LengthBetweenTailSegments = 10,
            TailLength = 16,
            WindResistance = 12
        };

    protected override float SetSegmentRotation()
        => Projectile.spriteDirection == 1 ? MathHelper.Pi / 2f : -MathHelper.Pi / 2f;

    protected override float SetHeadRotation()
        => MathHelper.Pi / 8f * (float)Projectile.spriteDirection;

    protected override Color SetLineColor() {
        float f = (float)((double)Main.GlobalTimeWrappedHourly * 5.0 % 5.0);
        Color color2 = Color.Lerp(new Color(184, 43, 43), new Color(255, 238, 0), 0.25f);
        return Color.Lerp(new Color(255, 145, 0), color2, f <= 0.5f ? f / 0.5f : (1f - (f - 0.5f) / 0.5f));
    }
}

