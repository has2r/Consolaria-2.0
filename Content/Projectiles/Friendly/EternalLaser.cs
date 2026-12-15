using Consolaria.Common.Particles;
using Consolaria.Content.NPCs.Bosses.EternalHorror;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics;
using Terraria.Graphics.Renderers;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace Consolaria.Content.Projectiles.Friendly {
    public class EternalLaser_Remade : ModProjectile {
        public override string Texture => Helper.GetProjectileTexturePath<EternalLaser>();

        public override void SetStaticDefaults() {
            Projectile.SetTrail(2, 8);

            ProjectileID.Sets.MinionShot[Type] = true;
        }

        public override void SetDefaults() {
            Projectile.CloneDefaults(ProjectileID.EyeLaser);
            AIType = ProjectileID.PurpleLaser;

            Projectile.DamageType = DamageClass.Summon;
            Projectile.friendly = true;
            Projectile.hostile = false;

            Projectile.scale = 1f;
            Projectile.alpha = 255;

            Projectile.timeLeft = 240;

            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                Projectile.penetrate = 1;
            }
            else {
                Projectile.penetrate = -1;
            }

            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                Projectile.tileCollide = false;
            }

            Projectile.light = 0.1f;

            Projectile.SetSizeValues(10);

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI() {
            Lighting.AddLight(Projectile.Center, new Vector3(0.4f, 0.1f, 0.5f) * 1f);

            //if (EternalHorror.CanEternalHorrorExistInAWorld) {
            //    Projectile.SetTrail(0, 32);
            //    Projectile.ApplyTrailingMode2();
            //}
            //else {
            //    Projectile.SetTrail(2, 8);
            //}
            Projectile.SetTrail(0, 32);
            Projectile.ApplyTrailingMode2();

            //if (Projectile.timeLeft <= 870) Projectile.alpha = 0;
            //if (Main.netMode != NetmodeID.Server) {
            //    if (Main.rand.NextBool(8))
            //        Dust.NewDust(new Vector2(Projectile.position.X, Projectile.position.Y), Projectile.width, Projectile.height, DustID.Shadowflame, -Projectile.velocity.X * 0.4f, -Projectile.velocity.Y * 0.4f, 120, default, 0.6f);
            //}

            int num = Main.rand.NextBool(3) ? DustID.CorruptTorch : DustID.DemonTorch;

            bool flag = false;

            int num2 = 1;

            for (int i = 0; i < num2; i++) {
                if (!flag || Main.rand.Next(5) == 0) {
                    if (Main.rand.NextBool()) {
                        continue;
                    }

                    int num3 = Dust.NewDust(new Vector2(Projectile.position.X, Projectile.position.Y), Projectile.width, Projectile.height, num, Projectile.velocity.X, Projectile.velocity.Y, 50, default(Color), 1.2f);
                    Main.dust[num3].noGravity = true;
                    Main.dust[num3].velocity *= 0.3f;

                    Main.dust[num3].velocity += Projectile.velocity * 0.25f;
                }
            }
            if (Projectile.localAI[0] == 0f) {
                //soundDelay = -1;
                //LegacySoundStyle legacySoundStyle = SoundID.StackableItem8ForRubyStaff;
                //if (type == 1120) {
                //    legacySoundStyle = SoundID.Item72;
                //}
                //SoundEngine.PlaySound(legacySoundStyle, position);
                for (float num4 = 0f; num4 < (float)Math.PI * 4f; num4 += (float)Math.PI / 2f) {
                    if (Main.rand.NextBool()) {
                        continue;
                    }

                    int num5 = Dust.NewDust(new Vector2(Projectile.position.X, Projectile.position.Y), Projectile.width, Projectile.height, num, Projectile.velocity.X, Projectile.velocity.Y, 50, default(Color), 1.2f);
                    Main.dust[num5].noGravity = true;
                    Main.dust[num5].velocity = ((float)Math.PI / 4f + num4).ToRotationVector2() * Main.rand.NextFloat() * 3f + Projectile.velocity * 0.3f * Main.rand.NextFloat();

                    Main.dust[num5].scale *= 1.25f;
                    Main.dust[num5].velocity += Projectile.velocity * 0.25f;
                }
            }

            Projectile.localAI[0]++;
            //if (Projectile.localAI[0] % 10 == 0) {
            //    MakeMovementSparkle();
            //}
        }

        private void MakeMovementSparkle() {
            if (Main.dedServ) {
                return;
            }

            Color colorTint = new Color(100, 85, 200);

            Vector2 position = Projectile.Center;
            Vector2 velocity = -Projectile.velocity;
            FadingParticle fadingParticle = ParticlePools.FadingParticlePool.RequestParticle();
            fadingParticle.SetBasicInfo(TextureAssets.Star[0], null, velocity, position);
            float num = 25f;
            fadingParticle.SetTypeInfo(num);
            fadingParticle.AccelerationPerFrame = velocity / num;
            fadingParticle.ColorTint = colorTint;
            fadingParticle.FadeInNormalizedTime = 0.5f;
            fadingParticle.FadeOutNormalizedTime = 0.5f;
            fadingParticle.Rotation = Main.rand.NextFloat() * ((float)Math.PI * 2f);
            fadingParticle.Scale = Vector2.One * (0.5f + 0.5f * Main.rand.NextFloat());
            Main.ParticleSystem_World_OverPlayers.Add(fadingParticle);
            FadingParticle fadingParticle2 = fadingParticle;
            fadingParticle = ParticlePools.FadingParticlePool.RequestParticle();
            fadingParticle.SetBasicInfo(TextureAssets.Star[0], null, velocity, position);
            fadingParticle.SetTypeInfo(num);
            fadingParticle.AccelerationPerFrame = velocity / num;
            fadingParticle.ColorTint = colorTint;
            fadingParticle.ColorTint.A = 30;
            fadingParticle.FadeInNormalizedTime = 0.5f;
            fadingParticle.FadeOutNormalizedTime = 0.5f;
            fadingParticle.Rotation = fadingParticle2.Rotation;
            fadingParticle.Scale = fadingParticle2.Scale * 0.5f;
            Main.ParticleSystem_World_OverPlayers.Add(fadingParticle);
        }

        public override Color? GetAlpha(Color lightColor)
            => Color.White;

        public override bool PreDraw(ref Color lightColor) {
            GemStaffShotDrawer gemStaffShotDrawer = default(GemStaffShotDrawer);
            Microsoft.Xna.Framework.Color color4 = Microsoft.Xna.Framework.Color.Violet;
            Microsoft.Xna.Framework.Color trailColor = Microsoft.Xna.Framework.Color.Purple;
            Microsoft.Xna.Framework.Color trailColor2 = Microsoft.Xna.Framework.Color.White;
            float intensity = 1f;

            Color color = new Color(100, 85, 200);
            color4 = color;
            trailColor = color;
            trailColor = color4;
            trailColor2 = color4;
            //trailColor2.A /= 2;
            //trailColor.A /= 2;
            //color4.A /= 2;
            intensity = 3f;
            //trailColor2 = Microsoft.Xna.Framework.Color.Orange;

            Main.spriteBatch.DrawWithSnapshot(() => {
                gemStaffShotDrawer.Draw(Projectile, "RainbowRod", color4, trailColor, trailColor2, intensity);
            }, sortMode: SpriteSortMode.Immediate);

            color = Projectile.GetAlpha(lightColor) * Projectile.Opacity;
            //Projectile.QuickDrawShadowTrails(color, 0.5f, 0, MathHelper.PiOver2 );
            Vector2 origin = Projectile.GetTexture().Bounds.TopCenter();
            Projectile.QuickDraw(color.MultiplyAlpha(0.5f), origin: origin);

            Helper.DrawPrettyStarSparkle(1f, SpriteEffects.None, Projectile.Center - Main.screenPosition, trailColor2, trailColor, 2f, 0f, 1f, 1f, 0f, 0f, Vector2.One * 0.125f, Vector2.One);

            return false;
        }

        public struct GemStaffShotDrawer {
            private static VertexStrip _vertexStrip = new VertexStrip();

            private Color _trailColor1;

            private Color _trailColor2;

            private Color _trailColor3;

            public void Draw(Projectile proj, string gameShaderName, Color trailColor1, Color trailColor2, Color trailColor3, float intensity = 2f) {
                MiscShaderData miscShaderData = GameShaders.Misc[gameShaderName];
                _trailColor1 = trailColor1;
                _trailColor2 = trailColor2;
                _trailColor3 = trailColor3;
                miscShaderData.UseSaturation(-2.8f);
                miscShaderData.UseOpacity(intensity);
                miscShaderData.Apply();
                _vertexStrip.PrepareStripWithProceduralPadding(proj.oldPos, proj.oldRot, StripColors, StripWidth, -Main.screenPosition + proj.Size / 2f);
                _vertexStrip.DrawTrail();
                Main.pixelShader.CurrentTechnique.Passes[0].Apply();
            }

            private Color StripColors(float progressOnStrip) {
                Color value = Color.Lerp(_trailColor1, _trailColor2, progressOnStrip);
                return Color.Lerp(_trailColor3, value, Utils.GetLerpValue(-0.2f, 0.5f, progressOnStrip, clamped: true)) * (1f - Utils.GetLerpValue(0f, 0.98f, progressOnStrip));
            }

            private float StripWidth(float progressOnStrip) {
                return 8f;
            }
        }
    }

    public class EternalLaser : ModProjectile {
        public override void SetStaticDefaults() {
            ProjectileID.Sets.MinionShot[Type] = true;
        }

        public override void SetDefaults() {
            Projectile.CloneDefaults(ProjectileID.EyeLaser);
            AIType = ProjectileID.PurpleLaser;

            Projectile.DamageType = DamageClass.Summon;
            Projectile.friendly = true;
            Projectile.hostile = false;

            Projectile.scale = 1f;
            Projectile.alpha = 255;

            Projectile.timeLeft = 900;
            Projectile.penetrate = 1;

            Projectile.light = 0.1f;
        }

        public override void AI() {
            Lighting.AddLight(Projectile.Center, new Vector3(0.4f, 0.1f, 0.5f) * 1f);

            if (Projectile.timeLeft <= 870) Projectile.alpha = 0;
            if (Main.netMode != NetmodeID.Server) {
                if (Main.rand.NextBool(8))
                    Dust.NewDust(new Vector2(Projectile.position.X, Projectile.position.Y), Projectile.width, Projectile.height, DustID.Shadowflame, -Projectile.velocity.X * 0.4f, -Projectile.velocity.Y * 0.4f, 120, default, 0.6f);
            }
        }

        public override Color? GetAlpha(Color lightColor)
            => Color.White;
    }
}