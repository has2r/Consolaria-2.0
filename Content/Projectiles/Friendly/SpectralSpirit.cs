using Consolaria.Content.Dusts;
using Consolaria.Content.Items.Armor.Magic;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using System;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using static Mono.CompilerServices.SymbolWriter.CodeBlockEntry;

namespace Consolaria.Content.Projectiles.Friendly {
    public class SpectralSpirit : ModProjectile {
        public override string Texture => "Consolaria/Assets/Textures/Empty";

        private float rot;
        private float distance;
        private int cycle;
        private bool cycleSwitch;

        private bool useCycleColor = true;

        public override void SetStaticDefaults() {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 8;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }

        public override void SetDefaults() {
            int width = 8; int height = width;
            Projectile.Size = new Vector2(width, height);

            Projectile.friendly = true;
            Projectile.penetrate = -1;

            Projectile.aiStyle = -1;

            Projectile.tileCollide = false;
            Projectile.extraUpdates = 1;

            Projectile.scale = 0.5f;
            Projectile.timeLeft = 1800;
        }

        public override void AI() {
            Player player = Main.player[Projectile.owner];

            if (Projectile.localAI[2] == 0f) {
                Projectile.localAI[2] = 1f;

                cycle = (Projectile.identity % 3) * 26;
            }

            bool flag = player.statMana < player.statManaMax2 * 0.75f;
            Projectile.localAI[1] = Helper.Approach(Projectile.localAI[1], flag.ToInt(), 0.125f);
            if (!flag && Projectile.localAI[1] <= 0f) {
                Projectile.Kill();
                return;
            }

            if (!player.GetModPlayer<SpectralPlayer>().spectralGuard) {
                Projectile.Kill();
                return;
            }

            if (Projectile.timeLeft < 21) {
                Projectile.timeLeft = 21;
            }

            rot += 0.025f;
            if (rot >= Math.PI * 2f) rot -= (float)Math.PI * 2f;

            if (Projectile.timeLeft < 20 && distance > 0) distance -= 10;
            else if (distance < player.GetModPlayer<SpectralPlayer>().absorptionRadius) distance += 5;

            float distance2 = player.GetModPlayer<SpectralPlayer>().absorptionRadius;
            distance2 *= DistanceFactor2();
            Projectile.position = player.GetPlayerCorePoint() + new Vector2(0, distance2).RotatedBy(rot + Math.PI * 2 / 3 * Projectile.ai[0])
                /*+ Offset(0, 1)*/;

            if (!cycleSwitch) cycle++;
            else cycle--;
            if (cycle >= 80) cycleSwitch = true;
            if (cycle <= 0) cycleSwitch = false;

            //if (Main.netMode != NetmodeID.Server) {
            //    if (Main.rand.NextBool(5)) {
            //        int dust = Dust.NewDust(Projectile.position, 1, 1, DustID.RainbowMk2, 0, 0, 120, new Color(240 - cycle * 2, 225 - cycle * 2, cycle * 3, 50), 0.8f);
            //        Main.dust[dust].position = Projectile.Center;
            //        Main.dust[dust].velocity *= 0.25f;
            //        Main.dust[dust].noLightEmittence = true;
            //        Main.dust[dust].noGravity = true;
            //    }
            //}

            int count = (int)(3 - 2 * DistanceFactor3());
            for (int k = 0; k < count; k++) {
                if (!Main.rand.NextBool(5)) {
                    continue;
                }
                Dust dust22 = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, ModContent.DustType<GemDiamond>(), 0f, 0f, 100, new Color(240 - cycle * 2, 225 - cycle * 2, cycle * 3, 50), 
                    0.625f + 0.5f * Main.rand.NextFloat());
                dust22.noGravity = true;
                dust22.velocity = Vector2.Zero;
                dust22.position = Projectile.Center;
                dust22.customData = player;
                dust22.rotation = Main.rand.NextFloat(MathHelper.TwoPi);
                dust22.scale *= DistanceFactor2();
            }

            if (!player.active || player.dead) {
                Projectile.Kill();
            }
        }

        public override void OnKill(int timeLeft) {
            Player player = Projectile.GetOwnerAsPlayer();

            int length = (int)(20 * DistanceFactor());
            for (int j = 0; j < length; j++) {
                Vector2 drawPos = player.GetPlayerCorePoint() + new Vector2(Projectile.width, Projectile.height) / 2f;

                float distance2 = player.GetModPlayer<SpectralPlayer>().absorptionRadius;
                distance2 *= DistanceFactor2();

                Vector2 drawPosNew = drawPos + new Vector2(0, distance2).RotatedBy(rot + Math.PI * 2 / 3 * Projectile.ai[0] - j * 0.025f);
                Vector2 drawPosOld = drawPos + new Vector2(0, distance2).RotatedBy(rot + Math.PI * 2 / 3 * Projectile.ai[0] - (j - 1) * 0.025f);

                int count = (int)(1);
                for (int k = 0; k < count; k++) {
                    //if (!Main.rand.NextBool(5)) {
                    //    continue;
                    //}
                    Dust dust22 = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, ModContent.DustType<GemDiamond>(), 0f, 0f, 100, new Color(240 - cycle * 2, 225 - cycle * 2, cycle * 3, 50),
                        (0.625f + 0.5f * Main.rand.NextFloat()) * (1f - j / (float)length));
                    dust22.position = Vector2.Lerp(drawPosNew, drawPosOld, Main.rand.NextFloat()) + Main.rand.NextVector2Circular(Projectile.width, Projectile.height) * 0.5f;
                    dust22.noGravity = true;
                    dust22.velocity = Vector2.Zero;
                    //dust22.position = Projectile.Center;
                    //dust22.customData = player;
                    dust22.rotation = Main.rand.NextFloat(MathHelper.TwoPi);
                    dust22.scale *= DistanceFactor2();
                }
            }
        }

        private Vector2 Offset(int k = 0, int length = 1) {
            return Vector2.UnitX.RotatedBy(MathF.Sin((Main.GlobalTimeWrappedHourly + (length - k) * 0.125f * 0.125f) * 10f)) * 5f;
        }

        private float DistanceFactor() {
            return Ease.CubeOut(distance / (float)Projectile.GetOwnerAsPlayer().GetModPlayer<SpectralPlayer>().absorptionRadius);
        }

        private float DistanceFactor2() {
            return Ease.SineOut(distance / (float)Projectile.GetOwnerAsPlayer().GetModPlayer<SpectralPlayer>().absorptionRadius);
        }

        private float DistanceFactor3() {
            return Ease.CubeIn(distance / (float)Projectile.GetOwnerAsPlayer().GetModPlayer<SpectralPlayer>().absorptionRadius);
        }

        public override void PostDraw(Color lightColor) {
            Player player = Main.player[Projectile.owner];
            SpriteBatch spriteBatch = Main.spriteBatch;
            Texture2D texture = (Texture2D)ModContent.Request<Texture2D>("Consolaria/Assets/Textures/Projectiles/LightTrail_1");
            Vector2 drawOrigin = new Vector2(texture.Width * 0.5f, texture.Height * 0.5f);
            SpriteEffects effects = (Projectile.spriteDirection == -1) ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            int length = (int)(40 * DistanceFactor());
            for (int k = 0; k < length; k++) {
                Vector2 drawPos = player.GetPlayerCorePoint() + new Vector2(Projectile.width, Projectile.height) / 2f - Main.screenPosition;

                float distance2 = player.GetModPlayer<SpectralPlayer>().absorptionRadius;
                distance2 *= DistanceFactor2();

                Vector2 drawPosNew = drawPos + new Vector2(0, distance2).RotatedBy(rot + Math.PI * 2 / 3 * Projectile.ai[0] - k * 0.025f);
                Vector2 drawPosOld = drawPos + new Vector2(0, distance2).RotatedBy(rot + Math.PI * 2 / 3 * Projectile.ai[0] - (k - 1) * 0.025f);
                //drawPosOld = Vector2.Lerp(drawPos, drawPosOld, DistanceFactor2());
                Color color;
                if (useCycleColor) color = new Color(240 - cycle * 2, 225 - cycle * 2, cycle * 3, 50);
                else color = new Color(240 - k * 4, 225 - k * 4, k * 6, 50);
                float rotation = (float)Math.Atan2(drawPosNew.Y - drawPosOld.Y, drawPosNew.X - drawPosOld.X);
                spriteBatch.Draw(texture, drawPosNew, null, color * 0.3f * 0.5f, rotation, drawOrigin, Projectile.scale * (length - k) / length * 2f, effects, 0f);
            }
        }

        public override bool? CanCutTiles()
           => false;

        public override bool? CanDamage()
            => false;
    }
}