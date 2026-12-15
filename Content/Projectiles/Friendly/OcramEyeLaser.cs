using Consolaria.Content.NPCs.Bosses.EternalHorror;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using System;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace Consolaria.Content.Projectiles.Friendly {
    public class OcramEyeLaser : ModProjectile {
        public override void SetStaticDefaults() {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 16;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }

        public override void SetDefaults() {
            Projectile.CloneDefaults(ProjectileID.EyeLaser);
            AIType = ProjectileID.EyeLaser;

            Projectile.width = Projectile.height = 6;

            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = EternalHorror.CanEternalHorrorExistInAWorld ? false : true;

            Projectile.scale = 1f;
            Projectile.alpha = 255;

            Projectile.timeLeft = 900;
            Projectile.penetrate = -1;

            Projectile.light = 0.1f;
            Projectile.extraUpdates = 3;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;

            Projectile.SetSizeValues(10);
        }

        public override void AI() {
            Projectile.SetTrail(0, 16);

            if (Main.netMode != NetmodeID.Server) {
                if (Projectile.timeLeft <= 895) {
                    {
                        float num = 50f;
                        float num11 = Projectile.rotation + Main.rand.NextFloatDirection() * ((float)Math.PI / 2f) * 0.7f;
                        Color value = Color.Purple;
                        Color value2 = Color.MediumPurple;
                        Lighting.AddLight(Projectile.Center, value2.ToVector3());
                        if (Main.rand.NextFloat() * 2f < Projectile.Opacity && Main.rand.NextBool(5) && Main.rand.NextBool()) {
                            Vector2 vector8 = Projectile.velocity;
                            Color value3 = Color.Lerp(value2, value, Utils.Remap(num, 0f, 0.6f, 0f, 1f));
                            value3 = Color.Lerp(value3, Color.White, Utils.Remap(num, 0.6f, 0.8f, 0f, 0.5f));
                            Dust dust5 = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(Projectile.width, Projectile.height) / 2f, 278, vector8 * 1f, 100, Color.Lerp(value3, Color.White, Main.rand.NextFloat() * 0.3f), 0.4f);
                            dust5.fadeIn = 0.4f + Main.rand.NextFloat() * 0.15f;
                            dust5.noGravity = true;

                            dust5.scale *= 1.25f;
                        }
                    }
                    if (Main.rand.NextBool(10) && !Main.rand.NextBool(3)) {
                        int dust = Dust.NewDust(new Vector2(Projectile.position.X, Projectile.position.Y), Projectile.width, Projectile.height, Main.rand.NextBool(3) ? DustID.Shadowflame : DustID.CorruptTorch, 0, 0, 100, default, 1.1f);
                        Main.dust[dust].velocity = -Projectile.velocity * 0.3f * Main.rand.NextFloat();
                        Main.dust[dust].scale *= Main.rand.NextFloat(0.75f, 1f);
                        Main.dust[dust].fadeIn = Main.rand.NextFloat(0f, 0.5f);

                        Main.dust[dust].noGravity = true;

                        if (Main.dust[dust].type != DustID.CorruptTorch) {
                            Main.dust[dust].scale *= 1.25f;
                        }
                    }
                }
            }
            if (Projectile.timeLeft <= 890) Projectile.alpha = 50;
            if (!EternalHorror.CanEternalHorrorExistInAWorld) {
                Lighting.AddLight(Projectile.Center, new Vector3(0.4f, 0.1f, 0.5f) * 1f);
            }
            else {
                Lighting.AddLight(Projectile.Center, new Color(175, 85, 255).ToVector3() * 1f);
            }
        }

        public override bool PreDraw(ref Color lightColor) {
            SpriteBatch spriteBatch = Main.spriteBatch;
            Texture2D texture = (Texture2D)ModContent.Request<Texture2D>("Consolaria/Assets/Textures/Projectiles/LightTrail_1");
            Vector2 drawOrigin = new Vector2(texture.Width * 0.5f, texture.Height * 0.5f);
            SpriteEffects effects = (Projectile.spriteDirection == -1) ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            for (int k = 0; k < Projectile.oldPos.Length - 1; k++) {
                Vector2 drawPos = Projectile.oldPos[k] + new Vector2(Projectile.width, Projectile.height) / 2f + Vector2.UnitY * Projectile.gfxOffY - Main.screenPosition;
                Color color = new Color(100 - k * 5, 30, 80 + k * 4, 40 + k * 4);
                float rotation = (float)Math.Atan2(Projectile.oldPos[k].Y - Projectile.oldPos[k + 1].Y, Projectile.oldPos[k].X - Projectile.oldPos[k + 1].X);
                float colorFactor = EternalHorror.CanEternalHorrorExistInAWorld ? MathHelper.Lerp(0.75f, 0.875f, 0.5f) : 0.75f;
                spriteBatch.Draw(texture, drawPos, null, color, rotation, drawOrigin, (Projectile.scale - k / (float)Projectile.oldPos.Length) * colorFactor, effects, 0f);
                spriteBatch.Draw(texture, drawPos - Projectile.oldPos[k] * 0.5f + Projectile.oldPos[k + 1] * 0.5f, null, color, rotation, drawOrigin, (Projectile.scale - k / (float)Projectile.oldPos.Length) * colorFactor, effects, 0f);
            }
            return true;
        }

        public override void OnKill(int timeLeft) {
            if (Main.netMode != NetmodeID.Server) {
                for (int i = 0; i < 4; i++) {
                    int num506 = Dust.NewDust(new Vector2(Projectile.position.X, Projectile.position.Y), Projectile.width, Projectile.height, DustID.Shadowflame, Projectile.velocity.X, Projectile.velocity.Y, 100, default, 1.5f);
                    Main.dust[num506].noGravity = true;
                    Dust.NewDust(new Vector2(Projectile.position.X, Projectile.position.Y), Projectile.width, Projectile.height, DustID.Shadowflame, Projectile.velocity.X, Projectile.velocity.Y, 100, default, 1.1f);
                }
            }
        }

        public override Color? GetAlpha(Color lightColor)
            => !EternalHorror.CanEternalHorrorExistInAWorld ? new Color(255, 255, 255, 200) : (Color.Lerp(new Color(255, 255, 255, 0), new Color(175, 85, 255, 0), Helper.Wave(0f, 1f, 30f, Projectile.identity)) * Helper.Wave(0.75f, 1.25f, 30f, Projectile.identity + 1f));
    }
}