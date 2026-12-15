using Consolaria.Content.NPCs.Bosses.EternalHorror;
using Consolaria.Content.Projectiles.Enemies;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Consolaria.Content.Projectiles.Friendly {
    public class EternalScythe_Remade : ModProjectile {
        private float rotationTimer = (float)Math.PI;

        public override string Texture => Helper.GetProjectileTexturePath<OcramScythe>();

        public override void SetStaticDefaults() {
            Projectile.SetTrail(2, 8);

            ProjectileID.Sets.MinionShot[Type] = true;
        }

        public override void SetDefaults() {
            int width = 30; int height = width;
            Projectile.Size = new Vector2(width, height);

            Projectile.friendly = true;

            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                Projectile.penetrate = -1;
            }
            else {
                Projectile.penetrate = 3;
            }
            Projectile.tileCollide = EternalHorror.CanEternalHorrorExistInAWorld ? false : true;

            Projectile.light = 0.25f;
            Projectile.scale = 0.6f;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = /*EternalHorror.CanEternalHorrorExistInAWorld ? 5 : */10;

            Projectile.Opacity = 0.6f;

            Projectile.manualDirectionChange = true;

            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                Projectile.tileCollide = false;
            }
        }

        public override void ModifyDamageHitbox(ref Rectangle hitbox) {
            hitbox.Inflate(15, 15);
        }

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac) {
            width = height = 20;

            return base.TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
        }

        public override void AI() {
            if (Projectile.localAI[2] == 0f) {
                Projectile.localAI[2] = 1f;

                Projectile.rotation = MathHelper.TwoPi * Main.rand.NextFloat()/*Projectile.ai[0]*/;
            }

            Projectile.direction = (int)Projectile.ai[1];

            Projectile.Opacity = Helper.Approach(Projectile.Opacity, 1f, 0.2f);

            Projectile.timeLeft -= 100;

            Projectile.scale = Helper.Approach(Projectile.scale, 0.5f, 0.1f);

            if (Projectile.timeLeft > 200)
                Projectile.velocity *= 1.05f;

            int dust2 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame, Projectile.velocity.X * 0.2f, Projectile.velocity.Y * 0.2f, 100, default, 1.2f);
            Main.dust[dust2].noGravity = true;

            Projectile.rotation += 2 / rotationTimer * Projectile.direction;
            rotationTimer += 0.05f;

            //if (Projectile.scale < 0.65f)
            //    Projectile.scale += 0.1f;

            //if (Projectile.timeLeft > 200)
            //    Projectile.velocity *= 1.05f;

            //if (Main.netMode != NetmodeID.Server) {
            //    if (Main.rand.NextBool(3))
            //        Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame, Projectile.velocity.X * 0.2f, Projectile.velocity.Y * 0.2f, 100, default, 0.8f);
            //}

            //Projectile.rotation += 2 / rotationTimer;
            //rotationTimer += 0.01f;
        }

        public override void OnKill(int timeLeft) {
            if (Main.netMode != NetmodeID.Server) {
                for (int i = 0; i < 30; i++) {
                    int num506 = Dust.NewDust(new Vector2(Projectile.position.X, Projectile.position.Y), Projectile.width, Projectile.height, DustID.Shadowflame, Projectile.velocity.X, Projectile.velocity.Y, 100, default, 1.5f);
                    Main.dust[num506].noGravity = true;
                    Dust.NewDust(new Vector2(Projectile.position.X, Projectile.position.Y), Projectile.width, Projectile.height, DustID.Shadowflame, Projectile.velocity.X, Projectile.velocity.Y, 100, default, 1.1f);
                }
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
            => target.AddBuff(BuffID.ShadowFlame, EternalHorror.CanEternalHorrorExistInAWorld ? 360 : 180);

        public override void OnHitPlayer(Player target, Player.HurtInfo info) {
            //if (info.PvP)
            target.AddBuff(BuffID.ShadowFlame, EternalHorror.CanEternalHorrorExistInAWorld ? 360 : 180);
        }

        //public override Color? GetAlpha(Color lightColor)
        //    => Color.White;

        public override bool PreDraw(ref Color lightColor) {
            SpriteBatch spriteBatch = Main.spriteBatch;
            Texture2D texture = (Texture2D)ModContent.Request<Texture2D>("Consolaria/Assets/Textures/Projectiles/OcramScythe_Glow");
            Vector2 drawOrigin = new Vector2(texture.Width * 0.5f, Projectile.height * 0.5f);
            SpriteEffects effects = (Projectile.spriteDirection == -1) ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            for (int k = 0; k < Projectile.oldPos.Length - 1; k++) {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + Projectile.Size / 2f;
                Color color = new Color(50 - k * 6, 10, 110 + k * 5, 0) * (8 - k) * 0.125f;
                spriteBatch.Draw(texture, drawPos, null, color, Projectile.oldRot[k], drawOrigin, Projectile.scale - k / (float)Projectile.oldPos.Length, effects, 0f);
                spriteBatch.Draw(texture, drawPos - Projectile.oldPos[k] * 0.5f + Projectile.oldPos[k + 1] * 0.5f, null, color, Projectile.oldRot[k] * 0.5f + Projectile.oldRot[k + 1] * 0.5f, drawOrigin, Projectile.scale - (k + 0.5f) / (float)Projectile.oldPos.Length, effects, 0f);
            }
            spriteBatch.Draw(Projectile.GetTexture(), Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0f);
            return false;
        }
    }

    public class EternalScythe : ModProjectile {
        private float rotationTimer = (float)Math.PI;

        public override void SetStaticDefaults() {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 16;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;

            ProjectileID.Sets.MinionShot[Type] = true;
        }

        public override void SetDefaults() {
            int width = 32; int height = width;
            Projectile.Size = new Vector2(width, height);

            Projectile.hostile = false;
            Projectile.friendly = true;

            Projectile.DamageType = DamageClass.Summon;
            Projectile.scale = 0.25f;
            Projectile.penetrate = 1;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 250;
        }

        public override void AI() {
            if (Projectile.scale < 0.65f)
                Projectile.scale += 0.1f;

            if (Projectile.timeLeft > 200)
                Projectile.velocity *= 1.05f;

            if (Main.netMode != NetmodeID.Server) {
                if (Main.rand.NextBool(3))
                    Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame, Projectile.velocity.X * 0.2f, Projectile.velocity.Y * 0.2f, 100, default, 0.8f);
            }

            Projectile.rotation += 2 / rotationTimer;
            rotationTimer += 0.01f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
            => target.AddBuff(BuffID.ShadowFlame, 180);

        public override void OnHitPlayer(Player target, Player.HurtInfo info) {
            //if (info.PvP)
                target.AddBuff(BuffID.ShadowFlame, 180);
        }

        public override Color? GetAlpha(Color lightColor)
            => Color.White;

        public override bool PreDraw(ref Color lightColor) {
            return true;
        }
    }
}