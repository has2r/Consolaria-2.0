using Consolaria.Content.NPCs.Bosses.EternalHorror;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Consolaria.Content.Projectiles.Friendly {
    public class ShadowflameBurst : ModProjectile {
        public override void SetStaticDefaults() => Main.projFrames[Projectile.type] = 6;

        private readonly int lifeLimit = 40;
        private float drawRotation;
        private float scal;

        public override void SetDefaults() {
            int width = 50; int height = width;
            Projectile.Size = new Vector2(width, height);

            Projectile.DamageType = DamageClass.Melee;

            Projectile.friendly = true;
            Projectile.ignoreWater = true;

            Projectile.penetrate = -1;
            Projectile.timeLeft = lifeLimit;

            Projectile.extraUpdates = 1;

            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 6;

            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                Projectile.tileCollide = false;
            }
            else {
                Projectile.ownerHitCheck = true;
                Projectile.ownerHitCheckDistance = 100;
            }

            Projectile.manualDirectionChange = true;

            Projectile.hide = true;
        }

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI) {
            overPlayers.Add(index);
        }

        public override void AI() {
            if (Projectile.timeLeft > lifeLimit)
                Projectile.timeLeft = lifeLimit;

            if (scal < 1f) {
                Projectile.direction = Projectile.spriteDirection = MathF.Sign(Projectile.velocity.X);

                scal = 1f;
            }

            Projectile.rotation = Projectile.velocity.ToRotation();

            float num3 = 0f;
            float num2 = 0.125f;
            DelegateMethods.v3_1 = new Color(100, 85, 255).ToVector3() * 1.75f * scal * Projectile.Opacity / 2f;
            Utils.PlotTileLine(Projectile.Center + Projectile.rotation.ToRotationVector2() * 400f * num3, Projectile.Center + Projectile.rotation.ToRotationVector2() * 400f * num2, 16f, DelegateMethods.CastLight);
            //Utils.PlotTileLine(Projectile.Center + Projectile.rotation.ToRotationVector2().RotatedBy(0.19634954631328583) * 400f * num3, Projectile.Center + Projectile.rotation.ToRotationVector2().RotatedBy(0.19634954631328583) * 400f * num2, 16f, DelegateMethods.CastLight);
            //Utils.PlotTileLine(Projectile.Center + Projectile.rotation.ToRotationVector2().RotatedBy(-0.19634954631328583) * 400f * num3, Projectile.Center + Projectile.rotation.ToRotationVector2().RotatedBy(-0.19634954631328583) * 400f * num2, 16f, DelegateMethods.CastLight);

            float to = 2f;
            for (int i = 0; i < (EternalHorror.CanEternalHorrorExistInAWorld ? 1 : 2); i++) {
                Projectile.frameCounter++;
                if (Projectile.frameCounter > 10) {
                    Projectile.frame++;
                    Projectile.frameCounter = 0;
                }
            }

            if (Projectile.frame >= Main.projFrames[Projectile.type])
                Projectile.Kill();

            if (Projectile.ai[0] > 5f && Projectile.timeLeft > 15) {
                //if (Main.netMode != NetmodeID.Server) {
                //    if (Main.rand.NextBool(10)) {
                //        int dust = Dust.NewDust(new Vector2(Projectile.position.X, Projectile.position.Y), Projectile.width, Projectile.height, DustID.Shadowflame, Projectile.velocity.X * 1.2f, Projectile.velocity.Y * 1.2f);
                //        Main.dust[dust].noGravity = true;
                //        Main.dust[dust].velocity *= 2.5f;
                //        Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.Shadowflame, Projectile.oldVelocity.X * 0.2f, Projectile.oldVelocity.Y * 0.2f);
                //        Dust.NewDust(new Vector2(Projectile.position.X, Projectile.position.Y), Projectile.width, Projectile.height, DustID.Shadowflame, Projectile.velocity.X * 1.2f, Projectile.velocity.Y * 1.2f, 130, default, 1.5f);
                //    }
                //}
            }
            else Projectile.ai[0] += 1f;

            if (Projectile.timeLeft < 2) {
                Projectile.timeLeft = 2;
            }

            if (scal < to) scal += 0.05f;

            drawRotation += 0.1f * -Projectile.direction;

            if (scal >= to || Projectile.frame >= Projectile.GetFrameCount() - 3) {
                Projectile.velocity *= 0.975f;
                Projectile.Opacity = Helper.Approach(Projectile.Opacity, 0f, 0.125f * 0.25f);
                if (Projectile.Opacity <= 0f) {
                    Projectile.Kill();
                }
            }

            Projectile.localAI[0] = Helper.Wave(37.5f, 62.5f, 10f, Projectile.whoAmI);

            int chance = EternalHorror.CanEternalHorrorExistInAWorld ? 7 : 12;
            for (int num51 = 0; num51 < 1; num51++) {
                float scaleFactor = scal * Projectile.Opacity;
                scaleFactor *= 0.75f;

                Dust dust19 = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, Main.rand.NextBool(6) ? 27 : DustID.DemonTorch, (Projectile.velocity.X) * 1f, (Projectile.velocity.Y) * 1f, 100);
                dust19.noGravity = true;
                dust19.velocity += Main.rand.NextVector2Circular(1f, 1f) * 6f;
                dust19.scale = 1.6f;
                dust19.fadeIn = 1.3f + Main.rand.NextFloat() * 1f;
                if (!Main.rand.NextBool(chance))
                    dust19.noLightEmittence = (dust19.noLight = true);
                dust19.velocity += Projectile.velocity * 1.5f;
                dust19.position = Projectile.Center + Main.rand.NextVector2Circular(Projectile.width, Projectile.height) * 0.5f * scaleFactor;
                if (!Main.rand.NextBool(chance)) {
                    dust19.active = false;
                }
                Dust dust2 = dust19;
                dust2.velocity += Projectile.velocity * 0.1f;
                dust19 = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, Main.rand.NextBool(6) ? 27 : DustID.DemonTorch, (Projectile.velocity.X) * 1f, (Projectile.velocity.Y) * 1f, 100);
                dust2 = dust19;
                dust2.velocity *= 2f;
                if (!Main.rand.NextBool(chance))
                    dust2.noLightEmittence = (dust2.noLight = true);
                dust2.position = Projectile.Center + Main.rand.NextVector2Circular(Projectile.width, Projectile.height) * 0.5f * scaleFactor;
                if (!Main.rand.NextBool(chance)) {
                    dust2.active = false;
                }
                dust2 = dust19;
                dust2.velocity += Projectile.velocity * 0.5f;
                if (!Main.rand.NextBool(chance))
                    dust2.noLightEmittence = (dust2.noLight = true);
                dust2.position = Projectile.Center + Main.rand.NextVector2Circular(Projectile.width, Projectile.height) * 0.5f * scaleFactor;
                if (!Main.rand.NextBool(chance)) {
                    dust2.active = false;
                }
            }

            return;
        }

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac) {
            width = height = 6;

            return base.TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
        }

        public override void ModifyDamageHitbox(ref Rectangle hitbox) {
            hitbox = Utils.CenteredRectangle(Projectile.Center, Vector2.One * (Projectile.width * scal * Projectile.Opacity / 2f));
        }

        public override bool PreDraw(ref Color lightColor) {
            if (Projectile.ai[1] != 2) {
                return false;
            }

            Projectile proj = Projectile;
            Vector2 screenPosition = Main.screenPosition;

            bool flag = proj.ai[0] == 1f;

            flag = false;

            float num = 60f;
            float num2 = 12f;
            float fromMax = num + num2;
            Texture2D value = Projectile.GetTexture();
            Microsoft.Xna.Framework.Color transparent = Microsoft.Xna.Framework.Color.Transparent;
            Microsoft.Xna.Framework.Color color = new Microsoft.Xna.Framework.Color(95, 90, 255, 200);
            Microsoft.Xna.Framework.Color color2 = new Microsoft.Xna.Framework.Color(100, 45, 255, 70);
            Microsoft.Xna.Framework.Color color3 = Microsoft.Xna.Framework.Color.Lerp(
                new Microsoft.Xna.Framework.Color(95, 90, 255, 100), color2, 0.25f);
            Microsoft.Xna.Framework.Color color4 = new Microsoft.Xna.Framework.Color(55, 30, 202, 100);
            float num3 = 0.35f;
            float num4 = 0.7f;
            float num5 = 0.85f;
            float num6 = ((proj.localAI[0] > num - 10f) ? 0.175f : 0.2f);
            //if (flag)
            {
                color = new Microsoft.Xna.Framework.Color(95, 90, 255, 200);
                color2 = new Microsoft.Xna.Framework.Color(100, 45, 255, 70);
                color3 = new Microsoft.Xna.Framework.Color(90, 90, 255, 100);
                color4 = new Microsoft.Xna.Framework.Color(55, 30, 202, 100);
            }

            int num7 = 3;
            int num8 = 2;
            int verticalFrames = 6;
            float num9 = Utils.Remap(proj.localAI[0], num, fromMax, 1f, 0f);
            float num10 = Math.Min(proj.localAI[0], 20f);
            float num11 = Utils.Remap(proj.localAI[0], 0f, fromMax, 0f, 1f);
            float num12 = scal * Projectile.Opacity * Utils.Remap(num11, 0.2f, 0.5f, 0.25f, 1f);
            Microsoft.Xna.Framework.Rectangle rectangle = ((!flag) ? value.Frame(1, verticalFrames, 0, Projectile.frame) : value.Frame(1, verticalFrames, 0, Projectile.frame/*(int)Utils.Remap(num11, 0.5f, 1f, 3f, 5f)*/));
            if (!(num11 < 1f))
                return false;

            for (int i = 0; i < 2; i++) {
                for (float num13 = 1f; num13 >= 0f; num13 -= num6) {
                    transparent = ((num11 < 0.1f) ? Microsoft.Xna.Framework.Color.Lerp(Microsoft.Xna.Framework.Color.Transparent, color, Utils.GetLerpValue(0f, 0.1f, num11, clamped: true)) : ((num11 < 0.2f) ? Microsoft.Xna.Framework.Color.Lerp(color, color2, Utils.GetLerpValue(0.1f, 0.2f, num11, clamped: true)) : ((num11 < num3) ? color2 : ((num11 < num4) ? Microsoft.Xna.Framework.Color.Lerp(color2, color3, Utils.GetLerpValue(num3, num4, num11, clamped: true)) : ((num11 < num5) ? Microsoft.Xna.Framework.Color.Lerp(color3, color4, Utils.GetLerpValue(num4, num5, num11, clamped: true)) : ((!(num11 < 1f)) ? Microsoft.Xna.Framework.Color.Transparent : Microsoft.Xna.Framework.Color.Lerp(color4, Microsoft.Xna.Framework.Color.Transparent, Utils.GetLerpValue(num5, 1f, num11, clamped: true))))))));
                    float num14 = (1f - num13) * Utils.Remap(num11, 0f, 0.2f, 0f, 1f);
                    Vector2 vector = proj.Center - screenPosition + proj.velocity * -(0f - num10) * num13;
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
                                Main.EntitySpriteDraw(value, vector, rectangle, Color.White with { A = color5.A } * num9 * MathHelper.Lerp(0.125f, 0.25f, 0f) * 0.75f, num17 + (float)Math.PI / 2f, rectangle.Size() / 2f, num12 * 0.75f * 1f, SpriteEffects.None);
                            }
                            break;
                    }
                }
            }

            //SpriteBatch spriteBatch = Main.spriteBatch;
            //Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(Texture);
            //int frameHeight = texture.Height / Main.projFrames[Projectile.type];
            //Vector2 drawOrigin = new Vector2(texture.Width * 0.5f, frameHeight * 0.5f);
            //Vector2 drawPos = Projectile.position + new Vector2(Projectile.width, Projectile.height) / 2f + Vector2.UnitY * Projectile.gfxOffY - Main.screenPosition;
            //Rectangle frameRect = new Rectangle(0, Projectile.frame * frameHeight, texture.Width, frameHeight);
            //Color color = new Color(60 + Projectile.timeLeft * 4, 40 + Projectile.timeLeft * 4, 90 + Projectile.timeLeft * 4, 50);
            //if (Projectile.ai[1] == 2) spriteBatch.Draw(texture, drawPos, frameRect, color, drawRotation, drawOrigin, scal * Projectile.Opacity, Projectile.direction.ToSpriteEffects(), 0f);
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
            target.AddBuff(BuffID.ShadowFlame, EternalHorror.CanEternalHorrorExistInAWorld ? 600 : 300);
            Projectile.damage = (int)(Projectile.damage * (EternalHorror.CanEternalHorrorExistInAWorld ? 0.875f : 0.75f));
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) {
            //if (info.PvP)
            {
                target.AddBuff(BuffID.ShadowFlame, EternalHorror.CanEternalHorrorExistInAWorld ? 600 : 300);
                Projectile.damage = (int)(Projectile.damage * (EternalHorror.CanEternalHorrorExistInAWorld ? 0.875f : 0.75f));
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity) {
            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                return base.OnTileCollide(oldVelocity);
            }

            Projectile.velocity = oldVelocity * 0.95f;
            Projectile.position -= Projectile.velocity;

            return false;
        }
    }
}