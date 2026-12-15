using Consolaria.Content.NPCs.Bosses.EternalHorror;
using Microsoft.Xna.Framework;

using System;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Consolaria.Content.Projectiles.Friendly {
    public class TitanBlast : ModProjectile {
        private object info;

        public override string Texture => "Consolaria/Assets/Textures/Projectiles/TitanBlast";

        public override void SetStaticDefaults()
            => Main.projFrames[Projectile.type] = 4;


        public override void SetDefaults() {
            int width = 130; int height = width;
            Projectile.Size = new Vector2(width, height);

            Projectile.DamageType = DamageClass.Ranged;

            Projectile.aiStyle = -1;
            Projectile.friendly = true;

            Projectile.penetrate = -1;
            Projectile.timeLeft = 200;

            Projectile.tileCollide = false;

            Projectile.netImportant = true;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override bool ShouldUpdatePosition()
            => false;

        public override bool? CanCutTiles()
            => base.CanCutTiles();

        public override void AI() {
            Player player = Main.player[Projectile.owner];

            if (Projectile.localAI[2] == 0f) {
                Projectile.localAI[2] = 1f;

                if (Main.myPlayer == Projectile.owner) {
                    Vector2 position = Vector2.Subtract(Main.MouseWorld, player.RotatedRelativePoint(player.MountedCenter, true));
                    position.Normalize();
                    if (!Utils.HasNaNs(position)) {
                        Projectile.velocity = position;
                        Projectile.netUpdate = true;
                    }
                }

                var velocity = Projectile.velocity;
                if (Main.netMode != NetmodeID.Server) {
                    if (EternalHorror.CanEternalHorrorExistInAWorld) {
                        for (int i = 0; i <= (int)(45 * 1.5f); i++) {
                            Vector2 dustVel = new Vector2(Main.rand.Next(10, 30) * 1.5f, 0).RotatedBy(velocity.ToRotation() + Main.rand.NextFloatDirection() * 0.5f * MathHelper.PiOver4);
                            int dust = Dust.NewDust(player.Center, 0, 0, DustID.Smoke, dustVel.X * 0.4f, dustVel.Y * 0.4f, 120, default, Main.rand.NextFloat(0.5f, 1.5f));
                            dustVel = new Vector2(Main.rand.Next(10, 30), 0).RotatedBy(velocity.ToRotation() + Main.rand.NextFloatDirection() * 0.5f * MathHelper.PiOver4);
                            int dust2 = Dust.NewDust(player.Center, 0, 0, DustID.SolarFlare, dustVel.X * 1.3f, dustVel.Y * 1.3f, 100, default, Main.rand.NextFloat(0.5f, 1.5f));
                            Main.dust[dust2].velocity = Main.dust[dust2].velocity.RotatedByRandom(0.8f);
                            Main.dust[dust2].noGravity = true;
                            Main.dust[dust2].noLight = false;
                            Main.dust[dust].fadeIn = Main.rand.NextFloat(0.4f, 1.4f);
                            Main.dust[dust2].fadeIn = Main.rand.NextFloat(0.4f, 1.4f);

                            Main.rand.NextFloat();
                        }
                    }
                    else {
                        for (int i = 0; i <= 45; i++) {
                            Vector2 dustVel = new Vector2(Main.rand.Next(10, 30), 0).RotatedBy(velocity.ToRotation() + Main.rand.NextFloatDirection() * 0.5f * MathHelper.PiOver4);
                            int dust = Dust.NewDust(player.Center, 0, 0, DustID.Smoke, dustVel.X * 0.4f, dustVel.Y * 0.4f, 120, default, Main.rand.NextFloat(0.5f, 1.5f));
                            dustVel = new Vector2(Main.rand.Next(10, 30), 0).RotatedBy(velocity.ToRotation() + Main.rand.NextFloatDirection() * 0.5f * MathHelper.PiOver4);
                            int dust2 = Dust.NewDust(player.Center, 0, 0, DustID.SolarFlare, dustVel.X * 1.3f, dustVel.Y * 1.3f, 100, default, Main.rand.NextFloat(0.5f, 1.5f));
                            Main.dust[dust2].velocity = Main.dust[dust2].velocity.RotatedByRandom(0.8f);
                            Main.dust[dust2].noGravity = true;
                            Main.dust[dust2].noLight = false;
                            Main.dust[dust].fadeIn = Main.rand.NextFloat(0.4f, 1.4f);
                            Main.dust[dust2].fadeIn = Main.rand.NextFloat(0.4f, 1.4f);

                            Main.rand.NextFloat();
                        }
                    }
                }

                if (EternalHorror.CanEternalHorrorExistInAWorld) {
                    Projectile.scale *= 3.5f;
                }
                else {
                    Projectile.scale *= 2f;
                }
            }

            //player.heldProj = Projectile.whoAmI;

            Projectile.Center = player.GetPlayerCorePoint() + Projectile.velocity * 100f/* * Projectile.scale*/ + new Vector2(0f, -4f);

            Projectile.rotation = Utils.ToRotation(Projectile.velocity) + 1.57f;
            Projectile.spriteDirection = Math.Sign(Projectile.velocity.X);
            if (!player.dead && player.active) {
                if (Projectile.ai[0] == 0f) {
                    Projectile.ai[0] = 1f;

                    float strenthFactor = EternalHorror.CanEternalHorrorExistInAWorld ? 1.5f : 1f;

                    Vector2 center = Vector2.Add(Projectile.Center, Projectile.velocity * 30f * strenthFactor);
                    Vector2 direction = Vector2.Subtract(player.Center, center);
                    Vector2 velocity = Vector2.Normalize(direction);
                    direction = Utils.HasNaNs(direction) ? Vector2.Zero : velocity;
                    if (player.velocity.Y == 0) player.velocity.X += direction.X * 12f * strenthFactor;
                    else player.velocity.X += direction.X * 20f * strenthFactor;
                    player.velocity.Y = player.velocity.Y * 0.2f * strenthFactor + direction.Y * 20f * strenthFactor;
                    if (Utils.HasNaNs(player.velocity)) {
                        player.velocity = Vector2.Zero;
                    }
                    Projectile.netUpdate = true;
                }
            }
            Lighting.AddLight(Projectile.Center, new Vector3(1.9f, 1.4f, 0.8f) * (4 - Projectile.frame) / 4);
            if (Projectile.frame >= 4) {
                Projectile.Kill();
                return;
            }
            else {
                if (++Projectile.frameCounter >= Main.projFrames[Projectile.type]) {
                    Projectile.frame++;
                    Projectile.frameCounter = 0;
                }
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
            if (Utils.CenteredRectangle(Projectile.Center, Vector2.One * (Projectile.width * Projectile.scale)).Intersects(targetHitbox)) {
                return true;
            }

            return false;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                modifiers.SetCrit();
            }
        }

        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers) {
            //if (modifiers.PvP)
                modifiers.SetMaxDamage(350);

            //if (EternalHorror.CanEternalHorrorExistInAWorld) {
            //    modifiers.SetCrit();
            //}
        }

        public override Color? GetAlpha(Color lightColor)
            => new Color(200, 200, 200, 75);

        public override bool PreDraw(ref Color lightColor) {
            Color color = Projectile.GetAlpha(lightColor) * Projectile.Opacity;

            float scale = Projectile.scale;
            Projectile.scale = 1f;

            Projectile.QuickDrawAnimated(color);
            //if (EternalHorror.CanEternalHorrorExistInAWorld)
            {
                Projectile.QuickDrawAnimated(color, scale: Vector2.One * Projectile.scale * 0.75f);
            }

            Projectile.scale = scale;

            return false;
        }
    }
}