using Consolaria.Common.Particles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Renderers;
using Terraria.ID;
using Terraria.ModLoader;

namespace Consolaria.Content.NPCs.Bosses.EternalHorror;

sealed class EternalHorrorLaser : ModProjectile, IEternalHorrorProjectile {
    private static ushort TIMELEFT => 480;

    private static SoundStyle ReflectSound => EternalHorror.LaserReflectSound();

    private bool _spawnedScythe;

    public ref float ReflectedValue => ref Projectile.ai[2];

    public int PlayerIndex => (int)(Projectile.ai[0]);

    public bool Reflected {
        get => ReflectedValue != 0f;
        set => ReflectedValue = value.ToInt();
    }

    public override void SetStaticDefaults() {
        ProjectileID.Sets.TrailCacheLength[Projectile.type] = 16;
        ProjectileID.Sets.TrailingMode[Projectile.type] = 0;

        ProjectileID.Sets.CanHitPastShimmer[Type] = true;
    }

    public override void SetDefaults() {
        Projectile.CloneDefaults(ProjectileID.EyeLaser);
        AIType = ProjectileID.EyeLaser;

        Projectile.friendly = false;
        Projectile.hostile = true;
        Projectile.tileCollide = false;

        Projectile.ignoreWater = true;

        Projectile.alpha = 255;

        Projectile.width = 6;

        Projectile.scale = 1f;

        Projectile.timeLeft = TIMELEFT;
        Projectile.penetrate = -1;

        Projectile.light = 0.1f;

        Projectile.SetSizeValues(10);

        CooldownSlot = ImmunityCooldownID.Bosses;
    }

    public override bool PreAI() {
        Projectile.ai[1] = 1f;

        return true;
    }

    public override bool CanHitPlayer(Player target) {
        return PlayerIndex < 0 || target.whoAmI == PlayerIndex;
    }

    public override void AI() {
        if (PlayerIndex >= 0 && PlayerIndex != Main.myPlayer) {
            return;
        }

        if (Projectile.localAI[2] == 0f) {
            Projectile.localAI[2] = 1f;

            Projectile.scale = 1f;

            SoundEngine.PlaySound(EternalHorror.LaserSound(), Projectile.Center);
        }

        if (Projectile.timeLeft <= TIMELEFT - 5) Projectile.alpha = 50;
        if (Reflected) {
            Lighting.AddLight(Projectile.Center, new Color(0.4f, 0.1f, 0.5f).ToVector3() * Projectile.scale);
        }
        else {
            Lighting.AddLight(Projectile.Center, new Color(0.6f, 0.1f, 0.1f).ToVector3() * Projectile.scale);
        }

        if (Projectile.timeLeft < 30) {
            Projectile.scale = Helper.Approach(Projectile.scale, 0f, 0.1f);
            if (Projectile.scale <= 0f) {
                Projectile.Kill();
                return;
            }
        }

        //if (Projectile.timeLeft <= TIMELEFT - 5) {
        //    ReflectFromEternalHorrorClones();
        //}

        if (Main.rand.NextBool(50)) {
            MakeMovementSparkle();
        }
    }

    private void MakeMovementSparkle() {
        if (Main.dedServ) {
            return;
        }

        Color colorTint = Reflected ? EternalHorror.MainPurpleColor : EternalHorror.MainRedColor_Dynamic;

        Vector2 position = Projectile.Center;
        Vector2 velocity = Projectile.velocity;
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

    private void ReflectFromEternalHorrorClones() {
        _spawnedScythe = true;

        foreach (NPC npc in Main.ActiveNPCs) {
            if (npc.type != EternalHorror.SelfType) {
                continue;
            }

            EternalHorror boss = npc.As<EternalHorror>();

            bool secondPhase = false;
            if (boss.IsInSecondPhase) {
                secondPhase = true;
                if (_spawnedScythe) {
                    return;
                }
            }
            else {
                if (Reflected) {
                    return;
                }
            }

            HashSet<EternalHorror.CloneInfo> cloneData = boss.GetActiveCloneData();
            float bossRotation = npc.rotation;
            //Player bossTarget = npc.GetTargetPlayer();

            NPCAimedTarget targetData10 = npc.GetTargetData();
            Vector2 targetPosition = boss._targetPosition;
            Vector2 targetVelocity = boss._targetVelocity;

            Vector2 bossTargetCenter = targetPosition + targetVelocity * Projectile.velocity.Length() / 2f;
            foreach (EternalHorror.CloneInfo cloneInfo in cloneData) {
                if (cloneInfo.Opacity < 0.5f) {
                    continue;
                }
                Rectangle hitbox = Projectile.Hitbox;
                Vector2 clonePosition = cloneInfo.VisualPosition;
                float cloneRotation = cloneInfo.Rotation;
                Vector2 cloneDirection = Vector2.UnitY.RotatedBy(cloneRotation);
                int width = npc.width;
                float fluffFactor = 0.875f;
                width = (int)(width * fluffFactor);
                Vector2 clonePosition_Start = clonePosition + cloneDirection * npc.height / 2f * fluffFactor,
                        clonePosition_End = clonePosition + -cloneDirection * npc.height / 2f * fluffFactor;
                float collisionPoint = 0f;
                if (Collision.CheckAABBvLineCollision(hitbox.Location.ToVector2(), hitbox.Size(), clonePosition_Start, clonePosition_End, width, ref collisionPoint)) {
                    Vector2 speedToTarget = Projectile.Center.DirectionTo(bossTargetCenter) * Projectile.velocity.Length();

                    if (!secondPhase) {
                        Projectile.velocity = speedToTarget;
                    }
                    else {
                        boss.SpawnScythe(Vector2.Zero, shootBasedOnRotation: true, clonePosition: Projectile.Center, speed: speedToTarget);

                        if (Projectile.timeLeft > 30) {
                            Projectile.timeLeft = 30;
                        }
                    }

                    cloneInfo.AddStar(Projectile.Center);

                    Reflected = true;

                    _spawnedScythe = true;

                    SoundEngine.PlaySound(ReflectSound, Projectile.Center);

                    if (!Main.dedServ) {
                        int num5 = Main.rand.Next(20, 40);
                        Vector2 positionInWorld = Projectile.Center;
                        Vector2 movementVector = Projectile.velocity;
                        PrettySparkleParticle prettySparkleParticle = ParticlePools.PrettySparkleParticlePool.RequestParticle();
                        prettySparkleParticle.ColorTint = EternalHorror.MainPurpleColor.ModifyRGB(Main.rand.NextFloat(0.5f, 1f)) with { A = 20 };
                        prettySparkleParticle.LocalPosition = positionInWorld;
                        prettySparkleParticle.Rotation = (float)Math.PI / 2f;
                        prettySparkleParticle.Scale = new Vector2(8f, 0.4f);
                        prettySparkleParticle.FadeInNormalizedTime = 0.1f;
                        prettySparkleParticle.FadeOutNormalizedTime = 0.5f;
                        prettySparkleParticle.TimeToLive = num5;
                        prettySparkleParticle.FadeOutEnd = num5;
                        prettySparkleParticle.FadeInEnd = num5 / 2;
                        prettySparkleParticle.FadeOutStart = num5 / 2;
                        prettySparkleParticle.AdditiveAmount = 0.35f;
                        prettySparkleParticle.Velocity = movementVector;
                        prettySparkleParticle.Velocity *= 0.3f;
                        Main.ParticleSystem_World_OverPlayers.Add(prettySparkleParticle);
                    }

                    return;
                }
            }
        }
    }

    public override void OnHitPlayer(Player target, Player.HurtInfo info) {
        if (!Reflected) {
            return;
        }

        target.AddBuff(BuffID.ShadowFlame, 600);
    }

    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
        if (!Reflected) {
            return;
        }

        target.AddBuff(BuffID.ShadowFlame, 600);
    }

    public override bool PreDraw(ref Color lightColor) {
        if (PlayerIndex >= 0 && PlayerIndex != Main.myPlayer) {
            return false;
        }

        if (EternalHorror.CanDrawOnTopOfBlinking || !NPC.AnyNPCs(EternalHorror.SelfType)) {
            Texture2D texture = (Texture2D)ModContent.Request<Texture2D>("Consolaria/Assets/Textures/Projectiles/LightTrail_1");
            Vector2 position = Projectile.Center;
            Rectangle clip = texture.Bounds;
            Color drawColor = Color.Lerp(lightColor, Color.White, 0.5f);
            float rotation = Projectile.rotation;
            SpriteEffects flip = (Projectile.spriteDirection == -1) ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            Vector2 screenPos = Main.screenPosition;

            SpriteBatch spriteBatch = Main.spriteBatch;

            Vector2 drawOrigin = clip.Centered();

            for (int k = 0; k < Projectile.oldPos.Length - 1; k++) {
                Vector2 drawPos = Projectile.oldPos[k] + new Vector2(Projectile.width, Projectile.height) / 2f + Vector2.UnitY * Projectile.gfxOffY - Main.screenPosition;
                position = drawPos;
                rotation = (float)Math.Atan2(Projectile.oldPos[k].Y - Projectile.oldPos[k + 1].Y, Projectile.oldPos[k].X - Projectile.oldPos[k + 1].X);
                EternalHorror.DrawContext drawContext = new(spriteBatch, position, texture, clip, drawColor, rotation, flip, screenPos);
                EternalHorror.DrawUnderGlowEffect(drawContext, (newPosition, newColor) => {
                    Color color = Reflected ? new Color(60 - k * 5, 10, 60 + k * 4, 40 + k * 4) : new Color(60 + k * 4, 20 - k, 10 + k * 4, 60 + k * 4);
                    color = color.MultiplyRGBA(newColor);
                    spriteBatch.Draw(drawContext.Texture, newPosition, null, color, drawContext.Rotation, drawOrigin, (Projectile.scale - k / (float)Projectile.oldPos.Length) * 0.75f, drawContext.Flip, 0f);
                    spriteBatch.Draw(drawContext.Texture, newPosition - Projectile.oldPos[k] * 0.5f + Projectile.oldPos[k + 1] * 0.5f, null, color, drawContext.Rotation, drawOrigin, (Projectile.scale - k / (float)Projectile.oldPos.Length) * 0.75f, drawContext.Flip, 0f);
                }, sinWaveOffset: Projectile.identity + MathHelper.Pi,
                   applyInnerOpacity: false,
                   forcedOpacity: MathHelper.Lerp(0.125f, 0.25f, 0f),
                   sinWaveOffset_BasedOnEffectIndex: MathHelper.TwoPi * 0.25f);
            }
        }

        return false;
    }

    public override Color? GetAlpha(Color lightColor)
        => new Color(255, 255, 255, 200);
}
