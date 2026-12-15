using Consolaria.Content.NPCs.Bosses.EternalHorror;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using System;

using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Consolaria.Content.Projectiles.Friendly {
    public class ShadowflameBreath : ModProjectile {
        private float GETMAXTIME() => !EternalHorror.CanEternalHorrorExistInAWorld ? 125f : 175f;
        private float GETINTIME() => 12f;

        public override string Texture
            => $"Terraria/Images/Projectile_85";

        public override void SetStaticDefaults() {
            Main.projFrames[Type] = 4;
        }

        public override void SetDefaults() {
            int width = 6; int height = width;
            Projectile.Size = new Vector2(width, height);

            Projectile.DamageType = DamageClass.Ranged;

            Projectile.ignoreWater = true;
            Projectile.friendly = true;

            Projectile.penetrate = EternalHorror.CanEternalHorrorExistInAWorld ? -1 : 4;
            Projectile.timeLeft = (int)GETMAXTIME();

            Projectile.extraUpdates = EternalHorror.CanEternalHorrorExistInAWorld ? 4 : 3;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;

            Projectile.ArmorPenetration = EternalHorror.CanEternalHorrorExistInAWorld ? 45 : 15;

            Projectile.tileCollide = EternalHorror.CanEternalHorrorExistInAWorld ? false : true;
        }

        public override bool? CanDamage()
            => Projectile.timeLeft > 27;

        public override bool OnTileCollide(Vector2 oldVelocity) {
            //Projectile.velocity = Vector2.Zero;

            return base.OnTileCollide(oldVelocity);
        }

        public override void AI() {
            Projectile.scale = Helper.Approach(Projectile.scale, 1f, EternalHorror.CanEternalHorrorExistInAWorld ? 0.1f : 0.0375f);

            if (Projectile.localAI[0] == 0f) {
                Projectile.scale = 0.25f;
            }

            Projectile.localAI[0] += 1f;
            int num = (int)GETMAXTIME();
            int num2 = (int)GETINTIME();
            int num3 = num + num2;
            if (Projectile.localAI[0] >= (float)num3)
                Projectile.Kill();

            if (Projectile.localAI[0] >= (float)num)
                Projectile.velocity *= 0.95f;

            int num4 = (int)GETMAXTIME() - 60;
            int num5 = num4;

            int num6 = 60;
            int num7 = 15;
            float num8 = 0.25f;
            float num9 = 0.5f;

            num8 *= 0.5f;
            num9 *= 0.5f;

            //Color value = Color.Purple;
            //Color value2 = Color.MediumPurple;
            //Lighting.AddLight(Projectile.Center, value2.ToVector3() * 1f);

            //if (type == 1106)
            {
                //num6 = 15;
                //num7 = 15;
                //num8 *= 0.5f;
                //if (soundDelay == 0 && whoAmI % 3 == 0) {
                //    soundDelay = -1;
                //    SoundEngine.PlaySound(SoundID.FoxparksFlame, base.Center);
                //}
            }

            float scaleFactor = Ease.CubeOut(Projectile.scale);
            if (Projectile.localAI[0] < (float)num5 && Main.rand.NextFloat() < num8 * scaleFactor) {
                short num10 = Main.rand.NextBool(3) ? DustID.CorruptTorch : DustID.DemonTorch;
                Dust dust = Dust.NewDustDirect(Projectile.Center + Main.rand.NextVector2Circular(num6, num6) * scaleFactor * Utils.Remap(Projectile.localAI[0], 0f, 72f, 0.5f, 1f), 4, 4, num10, Projectile.velocity.X * 0.2f, Projectile.velocity.Y * 0.2f, 100);
                if (Main.rand.Next(4) == 0) {
                    dust.noGravity = true;
                    dust.scale *= 3f;
                    dust.velocity.X *= 2f;
                    dust.velocity.Y *= 2f;
                }
                else {
                    dust.scale *= 1.5f;
                }
                dust.scale *= 1.25f;
                dust.velocity *= 1.2f;
                dust.velocity += Projectile.velocity * 1f * Utils.Remap(Projectile.localAI[0], 0f, (float)num * 0.75f, 1f, 0.1f) * Utils.Remap(Projectile.localAI[0], 0f, (float)num * 0.1f, 0.1f, 1f);
                dust.customData = 1;
            }
            if (num4 > 0 && Projectile.localAI[0] >= (float)num4 && Main.rand.NextFloat() < num9 * scaleFactor) {
                Vector2 center = Main.player[Projectile.owner].Center;
                Vector2 vector = (Projectile.Center - center).SafeNormalize(Vector2.Zero).RotatedByRandom(0.19634954631328583) * 7f;
                short num11 = 31;
                Dust dust2 = Dust.NewDustDirect(Projectile.Center + Main.rand.NextVector2Circular(num7, num7) * scaleFactor - vector * 2f, 4, 4, num11, 0f, 0f, 150, new Color(80, 80, 80));
                dust2.noGravity = true;
                dust2.velocity = vector;
                dust2.scale *= 1.1f + Main.rand.NextFloat() * 0.2f;
                dust2.customData = -0.3f - 0.15f * Main.rand.NextFloat();
            }

            //if (Projectile.localAI[0] < (float)num5 && Main.rand.NextFloat() < 0.15f) {
            //    short num6 = DustID.Shadowflame;
            //    Dust dust = Dust.NewDustDirect(Projectile.Center + Main.rand.NextVector2Circular(30f, 30f) * Utils.Remap(Projectile.localAI[0], 0f, 72f, 0.5f, 1f), 4, 4, num6, Projectile.velocity.X * 0.2f, Projectile.velocity.Y * 0.2f, 150);
            //    if (Main.rand.NextBool(4)) {
            //        dust.noGravity = true;
            //        dust.scale *= 1.6f;
            //        dust.velocity.X *= 2f;
            //        dust.velocity.Y *= 2f;
            //    }
            //    else {
            //        dust.scale *= 0.8f;
            //    }

            //    dust.scale *= 1.25f;
            //    dust.velocity *= 1.2f;
            //    dust.velocity += Projectile.velocity * 1f * Utils.Remap(Projectile.localAI[0], 0f, (float)num * 0.75f, 1f, 0.1f) * Utils.Remap(Projectile.localAI[0], 0f, (float)num * 0.1f, 0.1f, 1f);
            //    dust.customData = 1;
            //}

            //if (num4 > 0 && Projectile.localAI[0] >= (float)num4 && Main.rand.NextFloat() < 0.25f) {
            //    Vector2 center = Main.player[Projectile.owner].Center;
            //    Vector2 vector = (Projectile.Center - center).SafeNormalize(Vector2.Zero).RotatedByRandom(0.19634954631328583) * 7f;
            //    short num7 = 14;
            //    Dust dust2 = Dust.NewDustDirect(Projectile.Center + Main.rand.NextVector2Circular(50f, 50f) - vector * 2f, 4, 4, num7, 0f, 0f, 150);
            //    dust2.noGravity = true;
            //    dust2.velocity = vector;
            //    dust2.scale *= 0.9f + Main.rand.NextFloat() * 0.2f;
            //    dust2.customData = -0.3f - 0.15f * Main.rand.NextFloat();
            //}
        }

        public override void ModifyDamageHitbox(ref Rectangle hitbox) {
            int num = (int)Utils.Remap(Projectile.localAI[0], 0f, GETMAXTIME() - 30, 10f, 40f);
            hitbox.Inflate(num, num);
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
            if (!projHitbox.Intersects(targetHitbox))
                return false;

            return Collision.CanHit(Projectile.Center, 0, 0, targetHitbox.Center.ToVector2(), 0, 0);
        }

        public override bool PreDraw(ref Color lightColor) {
            DrawProj_Flamethrower();
            return false;
        }

        private void DrawProj_Flamethrower() {
            Player theOwner = Projectile.GetOwnerAsPlayer();

            Projectile proj = Projectile;
            bool flag = proj.ai[0] == 1f;

            float num = GETMAXTIME() - 30f;
            float num2 = GETINTIME();

            float fromMax = num + num2;
            Texture2D value = TextureAssets.Projectile[proj.type].Value;
            Microsoft.Xna.Framework.Color transparent = Microsoft.Xna.Framework.Color.Transparent;
            Microsoft.Xna.Framework.Color color = 
                new Microsoft.Xna.Framework.Color(20, 20, 255, 200);
            Microsoft.Xna.Framework.Color color2 = Microsoft.Xna.Framework.Color.Lerp(
                value2: new Microsoft.Xna.Framework.Color(255, 20, 255, 70), 
                value1: new Microsoft.Xna.Framework.Color(29, 20, 255, 100),
                amount: 0.25f);
            Microsoft.Xna.Framework.Color color3 = 
                new Microsoft.Xna.Framework.Color(40, 40, 40, 100);
            float num3 = 0.35f;
            float num4 = MathHelper.Lerp(0.85f, 1f, 0.875f);
            float num5 = 1f;
            float num6 = ((proj.localAI[0] > num - 10f) ? 0.175f : 0.2f);
            num6 *= 0.7f;
            bool flag2 = proj.velocity.Length() > 10f;
            if (flag2) {
                num6 *= 0.5f;
            }
            color = new Microsoft.Xna.Framework.Color(105, 50, 255, 200);
            Microsoft.Xna.Framework.Color color4 = new Microsoft.Xna.Framework.Color(105, 50, 255, 70);
            int num7 = 3;
            int num8 = 2;
            int verticalFrames = 7;
            float num9 = Utils.Remap(proj.localAI[0], num, fromMax, 1f, 0f);
            float num10 = Math.Min(proj.localAI[0], 20f);
            float num11 = Utils.Remap(proj.localAI[0], 0f, fromMax, 0f, 1f);
            num11 = Ease.SineOut(num11);
            float num12 = Projectile.scale * Utils.Remap(num11, 0.2f, 0.5f, 0.25f, 1f) * /*0.5f*/1f;
            if (flag2) {
                num12 *= 1.5f;
            }
            Microsoft.Xna.Framework.Rectangle rectangle = ((!flag) ? value.Frame(1, verticalFrames, 0, 3) : value.Frame(1, verticalFrames, 0, (int)Utils.Remap(num11, 0.5f, 1f, 3f, 5f)));
            if (!(num11 < 1f)) {
                return;
            }
            for (int i = 0; i < 2; i++) {
                for (float num13 = 1f; num13 >= 0f; num13 -= num6) {
                    transparent = ((num11 < 0.1f) ? Microsoft.Xna.Framework.Color.Lerp(Microsoft.Xna.Framework.Color.Transparent, color, Utils.GetLerpValue(0f, 0.1f, num11, clamped: true)) : ((num11 < 0.2f) ? Microsoft.Xna.Framework.Color.Lerp(color, color4, Utils.GetLerpValue(0.1f, 0.2f, num11, clamped: true)) : ((num11 < num3) ? color4 : ((num11 < num4) ? Microsoft.Xna.Framework.Color.Lerp(color4, color2, Utils.GetLerpValue(num3, num4, num11, clamped: true)) : ((num11 < num5) ? 
                        Microsoft.Xna.Framework.Color.Lerp(color2, color3, (Utils.GetLerpValue(num4, num5, (num11), clamped: true))) : ((!(num11 < 1f)) ? 
                        Microsoft.Xna.Framework.Color.Transparent : Microsoft.Xna.Framework.Color.Lerp(color3, Microsoft.Xna.Framework.Color.Transparent, Utils.GetLerpValue(0.85f, 1f, num11, clamped: true))))))));
                    float num14 = (1f - num13) * Utils.Remap(num11, 0f, 0.2f, 0f, 1f);
                    float num15 = proj.Distance(theOwner.Center) / 120f;
                    if (num15 > 1f) {
                        num15 = 1f;
                    }
                    Vector2 vector = proj.DirectionTo(theOwner.Center + proj.velocity * (flag2 ? 3 : 6)).SafeNormalize(Vector2.Zero) * (0f - proj.velocity.Length());
                    Vector2 vector2 = proj.Center - Main.screenPosition + vector * (0f - num10) * num13 * num15;
                    Microsoft.Xna.Framework.Color color5 = transparent * num14;
                    Microsoft.Xna.Framework.Color color6 = color5;
                    if (!flag) {
                        color6.G /= 2;
                        color6.B /= 2;
                        color6.A = (byte)Math.Min((float)(int)color5.A + 80f * num14, 255f);
                        float num16 = Utils.Remap(proj.localAI[0], 20f, fromMax, 0f, 1f);
                        num16 *= num16 * num16;
                        vector2 += new Vector2(0f, -46f) * num16;
                    }
                    float num17 = 1f / num6 * (num13 + 1f);
                    float num18 = proj.rotation + num13 * ((float)Math.PI / 2f) + Main.GlobalTimeWrappedHourly * num17 * 2f;
                    float num19 = proj.rotation - num13 * ((float)Math.PI / 2f) - Main.GlobalTimeWrappedHourly * num17 * 2f;
                    switch (i) {
                        case 0:
                            Main.EntitySpriteDraw(value, vector2 + proj.velocity * (0f - num10) * num6 * 0.5f, rectangle, color6 * num9 * 0.25f, num18 + (float)Math.PI / 4f, rectangle.Size() / 2f, num12, SpriteEffects.None);
                            Main.EntitySpriteDraw(value, vector2, rectangle, color6 * num9, num19, rectangle.Size() / 2f, num12, SpriteEffects.None);
                            break;
                        case 1:
                            if (!flag) {
                                Main.EntitySpriteDraw(value, vector2 + proj.velocity * (0f - num10) * num6 * 0.2f, rectangle, color5 * num9 * 0.25f, num18 + (float)Math.PI / 2f, rectangle.Size() / 2f, num12 * 0.75f, SpriteEffects.None);
                                Main.EntitySpriteDraw(value, vector2, rectangle, color5 * num9, num19 + (float)Math.PI / 2f, rectangle.Size() / 2f, num12 * 0.75f, SpriteEffects.None);
                                Main.EntitySpriteDraw(value, vector2, rectangle, Color.White with { A = color5.A } * num9 * MathHelper.Lerp(0.125f, 0.25f, 0f), num19 + (float)Math.PI / 2f, rectangle.Size() / 2f, num12 * 0.75f * 1f, SpriteEffects.None);
                            }
                            break;
                    }
                }
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
            target.AddBuff(BuffID.ShadowFlame, (EternalHorror.CanEternalHorrorExistInAWorld ? 1200 : 600));
            Projectile.damage = (int)(Projectile.damage * (EternalHorror.CanEternalHorrorExistInAWorld ? 0.875f : 0.75f));
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) {
            //if (info.PvP)
            {
                target.AddBuff(BuffID.ShadowFlame, (EternalHorror.CanEternalHorrorExistInAWorld ? 1200 : 600));
                Projectile.damage = (int)(Projectile.damage * (EternalHorror.CanEternalHorrorExistInAWorld ? 0.875f : 0.75f));
            }
        }
    }
}