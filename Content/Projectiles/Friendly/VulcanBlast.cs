using Consolaria.Content.NPCs.Bosses.EternalHorror;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using System;
using System.IO;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Consolaria.Content.Projectiles.Friendly {
    public class FlamethrowerShotCopy : ModProjectile {
        public override string Texture => "Consolaria/Assets/Textures/Empty";

        public override void SetDefaults() {
            Projectile.CloneDefaults(85);
            //AIType = 85;
        }

        public override void PostAI() {
            Projectile.localAI[0] += -0.5f;
        }

        public override bool PreDraw(ref Color lightColor) {
            Projectile proj = Projectile;
            Vector2 screenPosition = Main.screenPosition;

            bool flag = proj.ai[0] == 1f;

            Main.instance.LoadProjectile(85);

            flag = false;

            float num = 60f;
            float num2 = 12f;
            float fromMax = num + num2;
            Texture2D value = TextureAssets.Projectile[85].Value;
            Microsoft.Xna.Framework.Color transparent = Microsoft.Xna.Framework.Color.Transparent;
            Microsoft.Xna.Framework.Color color = new Microsoft.Xna.Framework.Color(255, 80, 20, 200);
            Microsoft.Xna.Framework.Color color2 = new Microsoft.Xna.Framework.Color(255, 255, 20, 70);
            Microsoft.Xna.Framework.Color color3 = Microsoft.Xna.Framework.Color.Lerp(new Microsoft.Xna.Framework.Color(255, 80, 20, 100), color2, 0.25f);
            Microsoft.Xna.Framework.Color color4 = new Microsoft.Xna.Framework.Color(80, 80, 80, 100);
            float num3 = 0.35f;
            float num4 = 0.7f;
            float num5 = 0.85f;
            float num6 = ((proj.localAI[0] > num - 10f) ? 0.175f : 0.2f);
            if (flag) {
                color = new Microsoft.Xna.Framework.Color(95, 120, 255, 200);
                color2 = new Microsoft.Xna.Framework.Color(50, 180, 255, 70);
                color3 = new Microsoft.Xna.Framework.Color(95, 160, 255, 100);
                color4 = new Microsoft.Xna.Framework.Color(33, 125, 202, 100);
            }

            int num7 = 3;
            int num8 = 2;
            int verticalFrames = 7;
            float num9 = Utils.Remap(proj.localAI[0], num, fromMax, 1f, 0f);
            float num10 = Math.Min(proj.localAI[0], 20f);
            float num11 = Utils.Remap(proj.localAI[0], 0f, fromMax, 0f, 1f);
            float num12 = Utils.Remap(num11, 0.2f, 0.5f, 0.25f, 1f);
            Microsoft.Xna.Framework.Rectangle rectangle = ((!flag) ? value.Frame(1, verticalFrames, 0, 3) : value.Frame(1, verticalFrames, 0, (int)Utils.Remap(num11, 0.5f, 1f, 3f, 5f)));
            if (!(num11 < 1f))
                return false;

            for (int i = 0; i < 2; i++) {
                for (float num13 = 1f; num13 >= 0f; num13 -= num6) {
                    transparent = ((num11 < 0.1f) ? Microsoft.Xna.Framework.Color.Lerp(Microsoft.Xna.Framework.Color.Transparent, color, Utils.GetLerpValue(0f, 0.1f, num11, clamped: true)) : ((num11 < 0.2f) ? Microsoft.Xna.Framework.Color.Lerp(color, color2, Utils.GetLerpValue(0.1f, 0.2f, num11, clamped: true)) : ((num11 < num3) ? color2 : ((num11 < num4) ? Microsoft.Xna.Framework.Color.Lerp(color2, color3, Utils.GetLerpValue(num3, num4, num11, clamped: true)) : ((num11 < num5) ? Microsoft.Xna.Framework.Color.Lerp(color3, color4, Utils.GetLerpValue(num4, num5, num11, clamped: true)) : ((!(num11 < 1f)) ? Microsoft.Xna.Framework.Color.Transparent : Microsoft.Xna.Framework.Color.Lerp(color4, Microsoft.Xna.Framework.Color.Transparent, Utils.GetLerpValue(num5, 1f, num11, clamped: true))))))));
                    float num14 = (1f - num13) * Utils.Remap(num11, 0f, 0.2f, 0f, 1f);
                    Vector2 vector = proj.Center - screenPosition + proj.velocity * (0f - num10) * num13;
                    Microsoft.Xna.Framework.Color color5 = transparent * num14;
                    Microsoft.Xna.Framework.Color color6 = color5;
                    if (!flag) {
                        color6.G /= 2;
                        color6.B /= 2;
                        color6.A = (byte)Math.Min((float)(int)color5.A + 80f * num14, 255f);
                        Utils.Remap(proj.localAI[0], 20f, fromMax, 0f, 1f);
                    }

                    float num15 = 1f / num6 * (num13 + 1f);
                    float num16 = proj.rotation + num13 * ((float)Math.PI / 2f) + Main.GlobalTimeWrappedHourly * num15 * 2f;
                    float num17 = proj.rotation - num13 * ((float)Math.PI / 2f) - Main.GlobalTimeWrappedHourly * num15 * 2f;
                    switch (i) {
                        case 0:
                            Main.EntitySpriteDraw(value, vector + proj.velocity * (0f - num10) * num6 * 0.5f, rectangle, color6 * num9 * 0.25f, num16 + (float)Math.PI / 4f, rectangle.Size() / 2f, num12, SpriteEffects.None);
                            Main.EntitySpriteDraw(value, vector, rectangle, color6 * num9, num17, rectangle.Size() / 2f, num12, SpriteEffects.None);
                            break;
                        case 1:
                            if (!flag) {
                                Main.EntitySpriteDraw(value, vector + proj.velocity * (0f - num10) * num6 * 0.2f, rectangle, color5 * num9 * 0.25f, num16 + (float)Math.PI / 2f, rectangle.Size() / 2f, num12 * 0.75f, SpriteEffects.None);
                                Main.EntitySpriteDraw(value, vector, rectangle, color5 * num9, num17 + (float)Math.PI / 2f, rectangle.Size() / 2f, num12 * 0.75f, SpriteEffects.None);
                            }
                            break;
                    }
                }
            }

            return false;
        }
    }

    public class VulcanBlast : ModProjectile {
        private Vector2 direction;
        private float glowRotation;
        private float glowAlpha;
        private float randRotation = Main.rand.NextFloat() * (float)Math.PI / 2;

        public override string Texture => "Consolaria/Assets/Textures/Empty";

        public override void SetDefaults() {
            Projectile.width = Projectile.height = 30;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.friendly = true;

            Projectile.tileCollide = false;

            Projectile.timeLeft = 30;
            Projectile.penetrate = -1;

            Projectile.rotation = Main.rand.NextFloat(0, (float)Math.PI * 2f);
            Projectile.alpha = 50;

            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 3;
        }

        public override void SendExtraAI(BinaryWriter writer) {
            writer.WriteVector2(direction);
        }

        public override void ReceiveExtraAI(BinaryReader reader) {
            direction = reader.ReadVector2();
        }

        public override void AI() {
            Player player = Main.player[Projectile.owner];
            if (Projectile.timeLeft == 30) {
                if (Projectile.IsOwnerLocal()) {
                    //if (!EternalHorror.CanEternalHorrorExistInAWorld) {
                        direction = new Vector2(0, -5).RotatedByRandom(Math.PI * 0.5f);
                    //}
                    //else {
                        //direction = Projectile.Center.DirectionTo(player.GetViableMousePosition()) * 5f;
                    //}
                    Projectile.netUpdate = true;
                }
            }
            if (Projectile.timeLeft % 7 == 0) {
                if (Projectile.IsOwnerLocal()) {
                    int fire = Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center - direction * 10f, direction, !EternalHorror.CanEternalHorrorExistInAWorld ? 85 : ModContent.ProjectileType<FlamethrowerShotCopy>(), Projectile.damage * 2, Projectile.knockBack, player.whoAmI);
                    Main.projectile[fire].tileCollide = false;
                }
            }

            glowRotation += 0.1f;
            if (glowRotation > Math.PI * 2f) glowRotation -= (float)Math.PI * 2f;

            if (Projectile.timeLeft > 20) glowAlpha += 0.1f;
            if (Projectile.timeLeft < 10) glowAlpha -= 0.1f;
        }

        public override bool PreDraw(ref Color lightColor) {
            SpriteBatch spriteBatch = Main.spriteBatch;

            Texture2D glow = TextureAssets.Extra[ExtrasID.ThePerfectGlow].Value;
            Vector2 position = Projectile.Center + Vector2.UnitY * Projectile.gfxOffY - Main.screenPosition; // + new Vector2(glow.Width, glow.Height) / 2f
            Vector2 glowOrigin = new Vector2(glow.Width / 2, glow.Height / 2);

            Color glowColor = Color.Orange * 1.8f;
            glowColor.A = 0;

            Color glowRed = Color.Red * 1.8f;
            glowRed.A = 0;

            float opacity = 0.75f;

            spriteBatch.Draw(glow, position, null, glowRed * 0.5f * glowAlpha * opacity, randRotation, glowOrigin, (Projectile.scale + glowAlpha) * 1f * opacity, default, 0f);
            spriteBatch.Draw(glow, position, null, glowRed * 0.5f * glowAlpha * opacity, randRotation + (float)Math.PI * 0.5f, glowOrigin, (Projectile.scale + glowAlpha) * 1f * opacity, default, 0f);
            spriteBatch.Draw(glow, position, null, glowColor * glowAlpha * opacity, glowRotation, glowOrigin, (Projectile.scale * 0.6f + glowAlpha) * 1f * opacity, default, 0f);
            spriteBatch.Draw(glow, position, null, glowColor * glowAlpha * opacity, glowRotation + (float)Math.PI * 0.5f, glowOrigin, (Projectile.scale * 0.6f + glowAlpha) * 1f * opacity, default, 0f);

            for (int i = 0; i < 1; i++) {
                Helper.DrawPrettyStarSparkle(glowAlpha, SpriteEffects.None, Projectile.Center - Main.screenPosition + new Vector2(Projectile.spriteDirection * 2, 0f).RotatedBy(Projectile.rotation),
                    Microsoft.Xna.Framework.Color.White, glowRed * 0.5f, glowAlpha, 0f, 1f, 1f, 1.2f, randRotation, Vector2.One * (Projectile.scale + glowAlpha), Vector2.One * (Projectile.scale + glowAlpha));
            }

            for (int i = 0; i < 1; i++) {
                Helper.DrawPrettyStarSparkle(glowAlpha, SpriteEffects.None, Projectile.Center - Main.screenPosition + new Vector2(Projectile.spriteDirection * 2, 0f).RotatedBy(Projectile.rotation),
                    Microsoft.Xna.Framework.Color.White, glowColor * 1f, glowAlpha, 0f, 1f, 1f, 1.2f, glowRotation, Vector2.One * (Projectile.scale * 0.6f + glowAlpha), Vector2.One * (Projectile.scale * 0.6f + glowAlpha));
            }

            return false;
        }

        public override bool? CanCutTiles()
            => false;
    }
}