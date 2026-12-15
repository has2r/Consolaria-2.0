using Consolaria.Content.NPCs.Bosses.EternalHorror;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;

using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.Prefixes;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace Consolaria.Content.Projectiles.Friendly {
    public class TonbogiriSpear : ModProjectile {
        private float glowRotation;

        public override void SetStaticDefaults() {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }

        public override void SetDefaults() {
            int width = 22; int height = width;
            Projectile.Size = new Vector2(width, height);

            Projectile.DamageType = DamageClass.Melee;
            Projectile.aiStyle = -1;
            Projectile.penetrate = -1;

            Projectile.friendly = true;
            Projectile.hide = true;

            Projectile.tileCollide = false;
            Projectile.ownerHitCheck = true;

            Projectile.ignoreWater = true;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 5;

            Projectile.alpha = 255;

            Projectile.netImportant = true;
        }

        public override void AI() {
            Player player = Main.player[Projectile.owner];
            Vector2 vector = player.RotatedRelativePoint(player.MountedCenter);
            Projectile.direction = player.direction;
            player.heldProj = Projectile.whoAmI;
            Projectile.Center = vector;
            if (player.dead) {
                Projectile.Kill();
                return;
            }
            Projectile.ai[0]++;
            if (!player.CCed) {
                Projectile.spriteDirection = Projectile.direction = player.direction;
                Vector2 vector2 = vector;
                Projectile.alpha -= 127;
                if (Projectile.alpha < 0) Projectile.alpha = 0;
                if (Projectile.localAI[0] > 0f) Projectile.localAI[0] -= 1f;

                float num = player.itemAnimation / (float)player.itemAnimationMax;
                float num2 = 1f - num;
                float num3 = Projectile.velocity.ToRotation();
                float num4 = Projectile.velocity.Length();
                float num5 = 84f;
                Vector2 spinningpoint = new Vector2(1.5f, 0f).RotatedBy((float)Math.PI + num2 * ((float)Math.PI * 3f)) * new Vector2(num4, Projectile.ai[0]);
                Projectile.position += spinningpoint.RotatedBy(num3) + new Vector2(num4 + num5, 0f).RotatedBy(num3);
                Vector2 target = vector2 + spinningpoint.RotatedBy(num3) + new Vector2(num4 + num5 + 40f, 0f).RotatedBy(num3);
                Projectile.rotation = vector2.AngleTo(target) + (float)Math.PI / 4f * player.direction;
                if (Projectile.spriteDirection == -1)
                    Projectile.rotation += (float)Math.PI;

                vector2.DirectionTo(Projectile.Center);
                if (Main.netMode != NetmodeID.Server) {
                    Vector2 vector3 = Projectile.velocity.SafeNormalize(Vector2.UnitY);
                    float num6 = 1f;
                    for (int i = 0; i < num6; i++) {
                        if (Main.rand.NextBool()) {
                            continue;
                        }
                        Dust dust = Dust.NewDustDirect(Projectile.Center, 14, 14, Main.rand.NextBool(7) ? DustID.CrystalSerpent_Pink : DustID.Venom, 0f, 0f, 120);
                        dust.velocity = vector2.DirectionTo(dust.position) * 2f;
                        dust.position = Vector2.Lerp(player.Center, Projectile.Center, Main.rand.NextFloat(-0.25f, 1f)) + vector3.RotatedBy(num2 * ((float)Math.PI * 2f) * 2f + i / num6 * ((float)Math.PI * 2f)) * 8f;
                        dust.scale = Main.rand.NextFloat(0.8f, 1.4f);
                        dust.velocity += vector3 * 3f;
                        dust.noGravity = true;
                        dust.noLight = false;
                    }
                }

                float num11 = Projectile.rotation + Main.rand.NextFloatDirection() * ((float)Math.PI / 2f) * 0.7f;

                num11 = Projectile.velocity.ToRotation();

                Vector2 vector7 = Projectile.Center + num11.ToRotationVector2() * 85f * Projectile.scale;
                //Vector2 vector8 = (num11 + Projectile.ai[0] * ((float)Math.PI / 2f)).ToRotationVector2();

                Vector2 getvector8() => Projectile.velocity.SafeNormalize(Vector2.Zero) * (num11 + Projectile.ai[0] * ((float)Math.PI / 2f)).ToRotationVector2().Length()
                    * (!EternalHorror.CanEternalHorrorExistInAWorld ? Main.rand.NextFloat(1f, 2.5f) : Main.rand.NextFloat(10f, 10f));
                void removeDustIfClose(Dust dust) {
                    if (!EternalHorror.CanEternalHorrorExistInAWorld && Main.rand.NextBool()) {
                        dust.active = false;
                    }
                    float distance = dust.position.Distance(player.Center);
                    float minDist = 100f * Projectile.scale;
                    if (distance < minDist) {
                        dust.velocity *= distance / minDist;
                        if (EternalHorror.CanEternalHorrorExistInAWorld) {
                            dust.position += dust.position.DirectionTo(Projectile.Center) * minDist * 0.875f;
                        }
                    }
                }

                float offset = num11;
                Vector2 position = vector7;
                Vector2 velocity = getvector8();
                if (Main.rand.NextFloat() < Projectile.Opacity) {
                    Dust dust = Dust.NewDustPerfect(Projectile.Center + offset.ToRotationVector2() * (Main.rand.NextFloat() * 80f * Projectile.scale + 20f * Projectile.scale), 27, velocity * 1f, 50, new Color(200, 191, 231), 0.4f);
                    dust.fadeIn = 0.3f + Main.rand.NextFloat() * 0.15f;
                    dust.noGravity = true;
                    removeDustIfClose(dust);
                }

                if (Main.rand.NextFloat() * 1.5f < Projectile.Opacity) {
                    Dust dust2 = Dust.NewDustPerfect(position, 27, velocity * 1.5f, 100, new Color(200, 191, 231) * Projectile.Opacity, Projectile.Opacity);
                    dust2.noGravity = true;
                    removeDustIfClose(dust2);
                }

                //if (Projectile.localAI[0] >= Projectile.ai[1])
                //    Projectile.Kill();

                //float num = percentageOfLife;

                Color value = new Microsoft.Xna.Framework.Color(175, 85, 255, 0);
                Color value2 = new Color(225, 85, 85, 0);

                Lighting.AddLight(Projectile.Center + Projectile.velocity.SafeNormalize(Vector2.Zero) * 75f * Projectile.scale, value2.ToVector3() * 1.25f);

                if (Main.rand.NextFloat() * 2f < Projectile.Opacity) {
                    Color value3 = Color.Lerp(value2, value, Utils.Remap(num, 0f, 0.6f, 0f, 1f));
                    value3 = Color.Lerp(value3, Color.White, Utils.Remap(num, 0.6f, 0.8f, 0f, 0.5f));
                    Dust dust5 = Dust.NewDustPerfect(Projectile.Center + num11.ToRotationVector2() * (Main.rand.NextFloat() * 80f * Projectile.scale + 20f * Projectile.scale), 278, getvector8() * 1f, 100, Color.Lerp(value3, Color.White, Main.rand.NextFloat() * 0.3f), 0.4f);
                    dust5.fadeIn = 0.4f + Main.rand.NextFloat() * 0.15f;
                    dust5.scale *= MathHelper.Lerp(1f, Projectile.scale, 0.5f);
                    dust5.noGravity = true;
                    removeDustIfClose(dust5);
                }

                if (Main.rand.NextFloat() < Projectile.Opacity) {
                    Color.Lerp(Color.Lerp(Color.Lerp(value2, value, Utils.Remap(num, 0f, 0.6f, 0f, 1f)), Color.White, Utils.Remap(num, 0.6f, 0.8f, 0f, 0.5f)), Color.White, Main.rand.NextFloat() * 0.3f);
                    Dust dust6 = Dust.NewDustPerfect(vector7, 86, getvector8() * 3f, 0, default(Color) * Projectile.Opacity, 0.8f * Projectile.Opacity);
                    dust6.velocity += player.velocity * 0.1f;
                    dust6.velocity += new Vector2(player.direction, 0f);
                    dust6.position -= dust6.velocity * 6f;
                    dust6.scale *= MathHelper.Lerp(1f, Projectile.scale, 0.5f);
                    dust6.noGravity = true;
                    removeDustIfClose(dust6);
                }

                Projectile.netUpdate = true;
            }
            if (player.itemAnimation == 2) {
                Projectile.Kill();
                player.reuseDelay = 2;
            }

            glowRotation += 0.1f;
            if (glowRotation > Math.PI * 2f) glowRotation -= (float)Math.PI * 2f;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
            float f5 = Projectile.rotation - (float)Math.PI / 4f * Math.Sign(Projectile.velocity.X) + ((Projectile.spriteDirection == -1) ? ((float)Math.PI) : 0f);
            float collisionPoint = 0f;
            float scaleFactor = -95f;
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + f5.ToRotationVector2() * scaleFactor, 23f * Projectile.scale, ref collisionPoint))
                return true;

            Vector2 center = Projectile.Center;
            if (AI_019_Spears_GetExtensionHitbox(out var extensionBox)) {
                Vector2 vector10 = extensionBox.Center.ToVector2();

                vector10 -= f5.ToRotationVector2() * scaleFactor * MathHelper.Lerp(2.75f, 2.875f, 0.5f);

                float num17 = Vector2.Distance(vector10, center);
                Vector2 size = extensionBox.Size();

                size *= 0.125f;

                float num18 = MathHelper.Max(extensionBox.Width, extensionBox.Height);
                if (num18 < 12f)
                    num18 = 12f;

                for (float num19 = num18; num19 < num17; num19 += num18) {
                    if (Utils.CenteredRectangle(Vector2.Lerp(center, vector10, num19 / num17), size).Intersects(targetHitbox))
                        return true;
                }

                if (extensionBox.Intersects(targetHitbox))
                    return true;
            }

            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
            Projectile.direction = (Main.player[Projectile.owner].Center.X < target.Center.X) ? 1 : (-1);
            target.AddBuff(BuffID.Venom, EternalHorror.CanEternalHorrorExistInAWorld ? 360 : 180);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) {
            //if (info.PvP)
                Projectile.direction = (Main.player[Projectile.owner].Center.X < target.Center.X) ? 1 : (-1);
            target.AddBuff(BuffID.Venom, EternalHorror.CanEternalHorrorExistInAWorld ? 360 : 180);

        }

        public override bool PreDraw(ref Color lightColor) {
            Projectile proj = Projectile;
            var screenPosition = Main.screenPosition;

            Player player = Main.player[Projectile.owner];
            SpriteBatch spriteBatch = Main.spriteBatch;
            Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(Texture);
            Vector2 drawOrigin = new Vector2((Projectile.spriteDirection == 1) ? (texture.Width + 8f) : (-8f), (player.gravDir == 1f) ? (-8f) : (texture.Height + 8f));
            Vector2 position = Projectile.position + new Vector2(Projectile.width, Projectile.height) / 2f + Vector2.UnitY * Projectile.gfxOffY - Main.screenPosition;
            float rotation = Projectile.rotation;
            var spriteEffects = player.direction > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            if (player.gravDir == -1f) {
                spriteEffects = SpriteEffects.FlipVertically;
                rotation += (float)Math.PI / 2f * Projectile.spriteDirection;
            }
            Texture2D glow = (Texture2D)ModContent.Request<Texture2D>("Consolaria/Assets/Textures/Projectiles/LightTrail_1");
            Vector2 glowOrigin = new Vector2(glow.Width / 2, glow.Height / 2);
            for (int k = 0; k < Projectile.oldPos.Length - 1; k++) {
                Vector2 glowPosition = new Vector2(Projectile.width, Projectile.height) / 2f + Vector2.UnitY * Projectile.gfxOffY - Main.screenPosition;
                float glowRotation = (float)Math.Atan2(Projectile.oldPos[k].Y - Projectile.oldPos[k + 1].Y, Projectile.oldPos[k].X - Projectile.oldPos[k + 1].X);
                Color glowColor = new Color(220 - k * 30, 50, 50 + k * 30, 20);
                spriteBatch.Draw(glow, Projectile.oldPos[k] + glowPosition, null, glowColor, glowRotation, glowOrigin, Projectile.scale - k / (float)Projectile.oldPos.Length, spriteEffects, 0f);
                spriteBatch.Draw(glow, Projectile.oldPos[k] * 0.5f + Projectile.oldPos[k + 1] * 0.5f + glowPosition, null, glowColor, glowRotation, glowOrigin, Projectile.scale - k / (float)Projectile.oldPos.Length, spriteEffects, 0f);
            }
            spriteBatch.Draw(texture, position, null, lightColor, rotation, drawOrigin, Projectile.scale, spriteEffects, 0f);

            var dir = SpriteEffects.None;
            float num = (float)Math.Atan2(proj.velocity.Y, proj.velocity.X) + 2.355f;
            Asset<Texture2D> asset = TextureAssets.Projectile[proj.type];
            //Player player = Main.player[proj.owner];
            Microsoft.Xna.Framework.Rectangle value = asset.Frame();
            Microsoft.Xna.Framework.Rectangle rect = proj.getRect();
            Vector2 vector = Vector2.Zero;
            if (player.direction > 0) {
                dir = SpriteEffects.FlipHorizontally;
                vector.X = asset.Width();
                num -= (float)Math.PI / 2f;
            }

            if (player.gravDir == -1f) {
                if (proj.direction == 1) {
                    dir = SpriteEffects.FlipHorizontally | SpriteEffects.FlipVertically;
                    vector = new Vector2(asset.Width(), asset.Height());
                    num -= (float)Math.PI / 2f;
                }
                else if (proj.direction == -1) {
                    dir = SpriteEffects.FlipVertically;
                    vector = new Vector2(0f, asset.Height());
                    num += (float)Math.PI / 2f;
                }
            }

            Vector2.Lerp(vector, value.Center.ToVector2(), 0.25f);
            float num2 = 0f;
            Vector2 vector2 = proj.Center + new Vector2(0f, proj.gfxOffY);
            if (AI_019_Spears_GetExtensionHitbox(out var extensionBox)) {
                Vector2 value2 = player.RotatedRelativePoint(player.MountedCenter, reverseRotation: false, addGfxOffY: false);
                float num3 = extensionBox.Size().Length() / proj.Hitbox.Size().Length();

                _ = new Microsoft.Xna.Framework.Color(255, 255, 255, 0) * 1f;
                float num4 = Utils.Remap(player.itemAnimation, player.itemAnimationMax, (float)player.itemAnimationMax / 3f, 0f, 1f);
                float num5 = Utils.Remap(num4, 0f, 0.3f, 0f, 1f) * Utils.Remap(num4, 0.3f, 1f, 1f, 0f);
                num5 = 1f - (1f - num5) * (1f - num5);
                Vector2 vector3 = extensionBox.Center.ToVector2() + new Vector2(0f, proj.gfxOffY);
                Vector2.Lerp(value2, vector3, 1.1f);
                Texture2D value3 = TextureAssets.Extra[98].Value;
                Vector2 origin = value3.Size() / 2f;
                Microsoft.Xna.Framework.Color color = new Microsoft.Xna.Framework.Color(255, 255, 255, 0) * 0.5f;
                //switch (proj.type) {
                //    case 105:
                //        color = new Microsoft.Xna.Framework.Color(255, 220, 80, 0);
                //        break;
                //    case 46:
                //        color = new Microsoft.Xna.Framework.Color(180, 80, 255, 0);
                //        break;
                //    case 342:
                //        color = new Microsoft.Xna.Framework.Color(80, 140, 255, 0);
                //        break;
                //    case 153:
                //        color = new Microsoft.Xna.Framework.Color(255, 50, 30, 15);
                //        break;
                //}
                color = Color.Lerp(new Microsoft.Xna.Framework.Color(175, 85, 255, 0), new Color(225, 85, 85, 0), Helper.Wave(0f, 1f, 30f, player.whoAmI));

                //color *= Helper.Wave(0.5f, 0.75f, 30f, Projectile.identity + 1);
                color *= 0.5f;

                float num6 = num - (float)Math.PI / 4f * (float)proj.spriteDirection;
                if (player.gravDir < 0f)
                    num6 -= (float)Math.PI / 2f * (float)proj.spriteDirection;

                num6 -= MathHelper.PiOver2;

                Vector2 scaleFactor = new Vector2(0.5f, 1f);

                Main.EntitySpriteDraw(value3, Vector2.Lerp(vector3, vector2, 0.5f) - screenPosition, null, color * num5, num6, origin, new Vector2(num5 * num3, num3) * proj.scale * num3 * scaleFactor, dir);
                //Main.EntitySpriteDraw(value3, Vector2.Lerp(vector3, vector2, 1f) - screenPosition, null, color * num5, num6, origin, new Vector2(num5 * num3, num3 * 1.5f) * proj.scale * num3 * scaleFactor, dir);
                //Main.EntitySpriteDraw(value3, Vector2.Lerp(value2, vector2, num4 * 1.5f - 0.5f) - screenPosition + new Vector2(0f, 2f), null, color * num5, num6, origin, new Vector2(num5 * num3 * 1f * num5, num3 * 2f * num5) * proj.scale * num3 * scaleFactor, dir);
                for (float num7 = 0.4f; num7 <= 1f; num7 += 0.1f) {
                    Vector2 vector4 = Vector2.Lerp(value2, vector3, num7 + 0.2f);
                    Main.EntitySpriteDraw(value3, vector4 - screenPosition + new Vector2(0f, 2f), null, color * num5 * 0.75f * num7, num6, origin, new Vector2(num5 * num3 * 1f * num5, num3 * 2f * num5) * proj.scale * num3 * scaleFactor, dir);
                }

                extensionBox.Offset((int)(0f - screenPosition.X), (int)(0f - screenPosition.Y));
            }

            //EntitySpriteDraw(asset.Value, vector2 - screenPosition, value, proj.GetAlpha(projectileColor), num, vector, proj.scale, dir);
            rect.Offset((int)(0f - screenPosition.X), (int)(0f - screenPosition.Y));
            spriteBatch.Draw(TextureAssets.MagicPixel.Value, rect, Microsoft.Xna.Framework.Color.White * num2);

            return false;
        }

        public bool AI_019_Spears_GetExtensionHitbox(out Rectangle extensionBox) {
            extensionBox = default(Rectangle);
            Player player = Main.player[Projectile.owner];
            if (player.itemAnimation < player.itemAnimationMax / 3)
                return false;

            if (!EternalHorror.CanEternalHorrorExistInAWorld) {
                return false;
            }

            int itemAnimationMax = player.itemAnimationMax;
            int itemAnimation = player.itemAnimation;
            int num = player.itemAnimationMax / 3;
            float num2 = Utils.Remap(itemAnimation, itemAnimationMax, num, 0f, 1f);
            float num3 = 10f;
            float num4 = 30f;
            float num5 = 10f;
            float num6 = 10f;
            //switch (type) {
            //    default:
            //        return false;
            //    case 105:
            //        num4 = 50f;
            //        num6 = 20f;
            //        break;
            //    case 46:
            //        num4 = 50f;
            //        num6 = 15f;
            //        break;
            //    case 153:
            //        num4 = 40f;
            //        num6 = 10f;
            //        break;
            //}

            num4 = 50f;
            num6 = 20f;

            float scaleFactor = 2.5f;
            num3 *= scaleFactor;
            num4 *= scaleFactor;
            num5 *= scaleFactor;
            num6 *= scaleFactor;

            /*
            num4 *= 1f / player.meleeSpeed;
            */
            num4 *= 1f / (1f / player.GetTotalAttackSpeed(DamageClass.Melee));
            float num7 = num3 + num4 * num2;
            float num8 = num5 + num6 * num2;

            float f = Projectile.velocity.ToRotation();
            Vector2 center = Projectile.Center + f.ToRotationVector2() * num7;
            extensionBox = Utils.CenteredRectangle(center, new Vector2(num8, num8));
            return true;
        }
    }
}