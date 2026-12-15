using Consolaria.Common.Particles;
using Consolaria.Content.NPCs.Bosses.Ocram;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.Graphics.CameraModifiers;
using Terraria.Graphics.Renderers;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;

namespace Consolaria.Content.NPCs.Bosses.EternalHorror;

sealed class EternalServant : ModNPC {
    public static LocalizedText BestiaryText {
        get; private set;
    }

    public static FlavorTextBestiaryInfoElement FlavorTextElement { get; private set; }

    private static Asset<Texture2D> _eyeTexture = null,
                                    _glowTexture = null;

    private Vector2 _speed;
    private float _appearanceFactor;
    private bool _immortal;

    private Vector2 _targetPosition, _targetVelocity;

    public ref float AttackSpeed => ref NPC.ai[3];

    public override void SetStaticDefaults() {
        NPC.SetTrail(trailingMode: 7, length: 10 / 2);

        Main.npcFrameCount[NPC.type] = 4;

        NPCID.Sets.DontDoHardmodeScaling[Type] = true;
        NPCID.Sets.CantTakeLunchMoney[Type] = true;
        NPCID.Sets.BossBestiaryPriority.Add(Type);
        NPCID.Sets.ReflectStarShotsInForTheWorthy[Type] = true;
        NPCID.Sets.NoMultiplayerSmoothingByType[Type] = true;
        NPCID.Sets.DangerDetectRange[Type] = 142;
        NPCID.Sets.CanHitPastShimmer[Type] = true;

        NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
        NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Poisoned] = true;
        NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.ShadowFlame] = true;
        NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Shimmer] = true;

        if (!Main.dedServ) {
            _eyeTexture = ModContent.Request<Texture2D>("Consolaria/Content/NPCs/Bosses/EternalHorror/EternalServant_Eye");
            _glowTexture = ModContent.Request<Texture2D>("Consolaria/Content/NPCs/Bosses/EternalHorror/EternalServant_Glow");
        }

        NPCID.Sets.NPCBestiaryDrawModifiers value = new NPCID.Sets.NPCBestiaryDrawModifiers() {
            Position = new Vector2(0f, 0f),
            PortraitPositionXOverride = 0f,
            PortraitPositionYOverride = 0f
        };
        NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);

        BestiaryText = this.GetLocalization("Bestiary");
    }

    public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
        int associatedNPCType = ModContent.NPCType<EternalHorror>();
        bestiaryEntry.UIInfoProvider = new CommonEnemyUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[associatedNPCType], quickUnlock: true);

        FlavorTextElement = new FlavorTextBestiaryInfoElement(BestiaryText.ToString());

        bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime,
                FlavorTextElement
            });
    }

    public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) {
        NPC.lifeMax = (int)((float)NPC.lifeMax * balance * bossAdjustment);
        NPC.damage = (int)((double)NPC.damage * 1.15);
    }

    private ushort[] _customImmunityFrames;

    private void InitializeCustomImmunityFrames() {
        _customImmunityFrames = new ushort[Main.player.Length];
    }

    private void UpdateCustomImmunityFrames() {
        for (int i = 0; i < _customImmunityFrames.Length; i++) {
            _customImmunityFrames[i] = (ushort)Helper.Approach(_customImmunityFrames[i], 0, 1);
        }
    }

    public override void OnHitByItem(Player player, Item item, NPC.HitInfo hit, int damageDone) {
        if (NPC.localAI[0] == 0f) {
            return;
        }

        if (item.CountsAsClass(DamageClass.Summon)) {
            return;
        }

        if (player.whoAmI >= 0) {
            if (_customImmunityFrames[player.whoAmI] <= 0) {
                _customImmunityFrames[player.whoAmI] = (ushort)(EternalHorror.IMMUNETIMEINTICKS(item.DamageType) / 1);
            }
        }
    }

    public override void OnHitByProjectile(Projectile projectile, NPC.HitInfo hit, int damageDone) {
        if (NPC.localAI[0] == 0f) {
            return;
        }

        if (projectile.CountsAsClass(DamageClass.Summon)) {
            return;
        }

        if (projectile.owner >= 0) {
            if (_customImmunityFrames[projectile.owner] <= 0) {
                _customImmunityFrames[projectile.owner] = (ushort)(EternalHorror.IMMUNETIMEINTICKS(projectile.DamageType) / 1);
            }
        }
    }

    public override bool? CanBeHitByProjectile(Projectile projectile) {
        if (NPC.localAI[0] == 0f) {
            return false;
        }

        if (projectile.owner >= 0) {
            if (_customImmunityFrames[projectile.owner] <= 0) {
                return base.CanBeHitByProjectile(projectile);
            }
        }

        return false;
    }

    public override bool? CanBeHitByItem(Player player, Item item) {
        if (NPC.localAI[0] == 0f) {
            return false;
        }

        if (player.whoAmI >= 0) {
            if (_customImmunityFrames[player.whoAmI] <= 0) {
                return base.CanBeHitByItem(player, item);
            }
        }

        return false;
    }

    public override void SetDefaults() {
        int width = 30; int height = width;
        NPC.Size = new Vector2(width, height);

        NPC.aiStyle = -1;
        //AnimationType = NPCID.ServantofCthulhu;

        NPC.lifeMax = EternalHorror.HP_SERVANT;
        NPC.damage = EternalHorror.DAMAGE_BODY_SERVANT;

        NPC.defense = EternalHorror.DEFENSE_SERVANT;
        NPC.knockBackResist = 0f;

        NPC.HitSound = EternalHorror.HitSound_Servant();
        NPC.DeathSound = EternalHorror.DeathSound_Servant();

        NPC.noTileCollide = true;
        NPC.noGravity = true;

        NPC.value = 0f;

        NPC.netAlways = true;

        NPC.npcSlots = 0f;

        NPC.rarity = 5;
    }

    public override void FindFrame(int frameHeight) {
        int frame = NPC.GetCurrentFrame(frameHeight);

        ref double frameCounter = ref NPC.frameCounter;

        if (++frameCounter > 4) {
            frameCounter = 0;
            frame++;
            if (frame >= Main.npcFrameCount[Type]) {
                frame = 0;
            }
        }

        NPC.SetCurrentFrame(frame, frameHeight);
    }

    public override void HitEffect(NPC.HitInfo hit) {
        float hitDirection = hit.HitDirection;
        int lifeMax = NPC.lifeMax;
        float dmg = hit.Damage;
        if (NPC.life > 0) {
            for (int num163 = 0; (double)num163 < dmg / (double)lifeMax * 20.0; num163++) {
                if (Main.rand.NextBool()) {
                    continue;
                }

                int dust2 = Dust.NewDust(NPC.position, NPC.width, NPC.height, 249, hitDirection, -1f);
                Main.dust[dust2].position = NPC.Center + Main.rand.NextVector2Circular(NPC.width, NPC.height) / 3f;
                if (Main.rand.Next(2) == 0) {
                    Dust dust43 = Main.dust[Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.PinkTorch)];
                    dust43.color = EternalHorror.MainPurpleColor;
                    dust43.position = NPC.Center + Main.rand.NextVector2Circular(NPC.width, NPC.height) / 3f;
                    dust43.noGravity = true;
                    dust43.scale = 1.5f;
                    dust43.fadeIn = 1f;
                    dust43.noLightEmittence = true;
                    Dust dust = dust43;
                    dust.velocity *= 3f;
                }
            }
        }
        else {
            for (int num164 = 0; num164 < 10; num164++) {
                if (Main.rand.NextBool()) {
                    continue;
                }

                int dust2 = Dust.NewDust(NPC.position, NPC.width, NPC.height, 249, hitDirection, -1f);
                Main.dust[dust2].position = NPC.Center + Main.rand.NextVector2Circular(NPC.width, NPC.height) / 3f;
                Dust dust44 = Main.dust[Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.PinkTorch)];
                dust44.color = EternalHorror.MainPurpleColor;
                dust44.position = NPC.Center + Main.rand.NextVector2Circular(NPC.width, NPC.height) / 3f;
                dust44.noGravity = true;
                dust44.scale = 1.5f;
                dust44.fadeIn = 1f;
                dust44.noLightEmittence = true;
                Dust dust = dust44;
                dust.velocity *= 3f;
            }

            if (!Main.dedServ) {
                Gore.NewGore(NPC.GetSource_Death(), NPC.Center, NPC.velocity * 0.375f, ModContent.Find<ModGore>("Consolaria/EternalServant_Gore").Type, 0.875f);
            }
        }
    }

    public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position) {
        //scale = 1.25f;

        return base.DrawHealthBar(hbPosition, ref scale, ref position);
    }

    private float localAI2() => Helper.Wave(0.875f, 1.125f, 5f, NPC.whoAmI);
    private float localAI1() => MathHelper.Lerp(0.375f, 0.5f, 0.5f);

    public override void AI() {
        if (NPC.localAI[0] == 0f) {
            NPC.localAI[0] = 1 / 60f;

            NPC.TargetClosest();

            InitializeCustomImmunityFrames();

            NPC.localAI[1] = 1f;
            NPC.localAI[2] = 1f;

            NPC.ai[0] = 2f;
            NPC.ai[1] = -480f;
            if (NPC.ai[2] != 0f) {
                NPC.ai[1] *= 5f;
                _immortal = true;
            }
            NPC.ai[2] = 0f;

            _appearanceFactor = -1f;

            NPC.position.Y += NPC.height / 2;
        }

        UpdateCustomImmunityFrames();

        _appearanceFactor = Helper.Approach(_appearanceFactor, 1f, 0.1f);

        NPC.dontTakeDamage = _immortal;

        //if (_appearanceFactor < 0f) {
        //    return;
        //}

        Lighting.AddLight(NPC.Center, new Vector3(0.4f, 0.1f, 0.5f) * _appearanceFactor * 0.25f);

        NPC.localAI[1] = Helper.Approach(NPC.localAI[1],localAI1(), 1 / 60f * 5f);

        NPC.localAI[2] = Helper.Approach(NPC.localAI[2], localAI2(), 0.1f);

        //Player target = NPC.GetTargetPlayer();

        NPCAimedTarget targetData10 = NPC.GetTargetData();
        Vector2 targetPosition = _targetPosition;
        Vector2 targetVelocity = _targetVelocity;

        Vector2 targetCenter = targetPosition;
        targetCenter -= NPC.Size / 2f;

        NPC.noTileCollide = true;
        NPC.noGravity = true;
        //NPC.Center += NPC.velocity;

        if (Main.rand.NextChance(NPC.velocity.Length() / 30f) && Main.rand.NextBool(10)) {
            void makeSpawnDust() {
                if (Main.dedServ) {
                    return;
                }

                Color colorTint = EternalHorror.MainPurpleColor * 0.5f;

                Vector2 position = NPC.Center + Main.rand.NextVector2Circular(NPC.width, NPC.height) * 0.5f;
                Vector2 velocity = NPC.velocity;
                position += velocity;
                velocity *= 0.2f;
                FadingParticle fadingParticle = ParticlePools.FadingParticlePool.RequestParticle();
                fadingParticle.SetBasicInfo(TextureAssets.Star[0], null, velocity, position);
                float num = 25f/* * Main.rand.NextFloat(0.5f, 1f)*/;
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

            makeSpawnDust();
        }

        if (NPC.target < 0 || NPC.target == 255 || Main.player[NPC.target].dead)
            NPC.TargetClosest();

        if (NPC.ai[0] == 0f) {
            SoundEngine.PlaySound(EternalHorror.ServantDashSound(), NPC.Center);

            _immortal = false;

            float num335 = 30f;
            Vector2 vector37 = new Vector2(NPC.position.X + (float)NPC.width * 0.5f, NPC.position.Y + (float)NPC.height * 0.5f);
            float num336 = Main.player[NPC.target].position.X + (float)(Main.player[NPC.target].width / 2) - vector37.X;
            float num337 = Main.player[NPC.target].position.Y + (float)(Main.player[NPC.target].height / 2) - vector37.Y;
            float num338 = (float)Math.Sqrt(num336 * num336 + num337 * num337);
            float num339 = num338;
            num338 = num335 / num338;
            num336 *= num338;
            num337 *= num338;
            NPC.velocity.X = num336;
            NPC.velocity.Y = num337;
            //NPC.rotation = (float)Math.Atan2(NPC.velocity.Y, NPC.velocity.X) + 0.785f;
            NPC.ai[0] = 1f;
            NPC.ai[1] = 0f;
            NPC.netUpdate = true;
        }
        else if (NPC.ai[0] == 1f) {
            //if (justHit) {
            //    this.ai[0] = 2f;
            //    this.ai[1] = 0f;
            //}

            NPC.TargetClosest();

            NPC.velocity *= 0.99f;
            NPC.velocity *= 0.99f;

            NPC.ai[1] += 1f;
            NPC.ai[1] += 1f;

            if (NPC.ai[1] >= 100f) {
                NPC.netUpdate = true;
                NPC.ai[0] = 2f;
                NPC.ai[1] = 0f;
                NPC.velocity.X = 0f;
                NPC.velocity.Y = 0f;
            }
            else {
                //NPC.rotation = (float)Math.Atan2(NPC.velocity.Y, NPC.velocity.X) + 0.785f;
            }
        }
        else {
            NPC.TargetClosest();

            //if (justHit) {
            //    this.ai[0] = 2f;
            //    this.ai[1] = 0f;
            //}

            NPC.velocity *= 0.96f;
            NPC.velocity *= 0.96f;

            NPC.ai[1] += 10f;
            NPC.ai[1] += 10f;
            NPC.ai[1] += 10f;

            float num340 = NPC.ai[1] / 120f;
            num340 = 0.1f + num340 * 0.4f;
            //NPC.rotation += num340 * (float)NPC.direction;
            if (NPC.ai[1] >= 120f) {
                NPC.netUpdate = true;
                NPC.ai[0] = 0f;
                NPC.ai[1] = 0f;

                _appearanceFactor = 0f;
            }
        }

        float deltaTime = 1 / 60f;

        Vector2 Center = NPC.Center;

        Vector2 vector = (targetCenter - Center).SafeNormalize(Vector2.Zero);
        //if (Vector2.Dot(this.Speed.SafeNormalize(), vector) < 0.4f) {
        //    return 5;
        //}

        //float distanceToDestination = Vector2.Distance(NPC.Center, targetCenter);
        //float minDistance = 1000f;
        //float inertiaValue = 100f, extraInertiaValue = inertiaValue * 2.5f;
        //float extraInertiaFactor = 1f - Helper.Clamp01(distanceToDestination / minDistance);
        //float inertia = inertiaValue * 3.75f - extraInertiaValue * extraInertiaFactor;
        //NPC.MoveTo(targetCenter, 30f, inertia);

        NPC.rotation += NPC.velocity.Length() * (NPC.velocity.X > 0f).ToDirectionInt() * 0.125f * 0.5f * 0.5f * 0.25f;

        NPC.localAI[0] += 1 / 60f;

        NPC.OffsetTheSameNPC(0.1f);

        if (NPC.HasValidTarget) {
            targetData10 = NPC.GetTargetData();
            targetPosition = (targetData10.Invalid ? NPC.Center : targetData10.Center);
            targetVelocity = (targetData10.Invalid ? NPC.velocity : targetData10.Velocity);

            _targetPosition = Vector2.Lerp(_targetPosition, targetPosition, 1f);
            _targetVelocity = Vector2.Lerp(_targetPosition, targetVelocity, 1f);
        }
    }

    //public override void Load() {
    //    On_NPC.IsNPCValidForBestiaryKillCredit += On_NPC_IsNPCValidForBestiaryKillCredit;
    //}

    //private bool On_NPC_IsNPCValidForBestiaryKillCredit(On_NPC.orig_IsNPCValidForBestiaryKillCredit orig, NPC self) {
    //    bool result = orig(self);

    //    if (self.type == ModContent.NPCType<EternalServant>() && !EternalHorror.CanEternalHorrorExistInAWorld) {
    //        return false;
    //    }

    //    return result;
    //}

    public override bool CanHitNPC(NPC target) {
        if (NPC.dontTakeDamage) {
            return false;
        }

        return base.CanHitNPC(target);
    }

    public override bool CanHitPlayer(Player target, ref int cooldownSlot) {
        cooldownSlot = ImmunityCooldownID.Bosses;

        if (NPC.dontTakeDamage) {
            return false;
        }

        return base.CanHitPlayer(target, ref cooldownSlot);
    }

    public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
        if (EternalHorror.CanDrawOnTopOfBlinking || !NPC.AnyNPCs(EternalHorror.SelfType) || NPC.IsABestiaryIconDummy) {
            drawColor = NPC.GetNPCColorTintedByBuffs(npcColor: drawColor);
            drawColor = Color.Lerp(drawColor, Color.White, MathHelper.Lerp(0.375f, 0.5f, 1f));

            //if (EternalHorror.CanDrawOnTopOfBlinking) {
            //    drawColor *= 0.875f;
            //}
            Texture2D texture = NPC.GetTexture();
            Vector2 position = NPC.Center;

            float WaveOffset = NPC.whoAmI;
            float _shadowTime = (WaveOffset + 1) * 2 + NPC.localAI[0];

            float timeLeftProgress = NPC.localAI[1];

            if (NPC.IsABestiaryIconDummy) {
                timeLeftProgress = localAI1();
            }

            if (_appearanceFactor < 0f && !NPC.IsABestiaryIconDummy) {
                return false;
            }

            float appearanceFactor = _appearanceFactor;

            if (NPC.IsABestiaryIconDummy) {
                appearanceFactor = 1f;
            }

            //float opacity = 1f;
            //opacity *= 1f - Utils.GetLerpValue(0.75f, 1f, timeLeftProgress, true);

            //Player target = NPC.GetTargetPlayer();

            NPCAimedTarget targetData10 = NPC.GetTargetData();
            Vector2 targetPosition = _targetPosition;
            Vector2 targetVelocity = _targetVelocity;

            if (NPC.IsABestiaryIconDummy) {
                targetPosition.Y += 1 / 100f;
            }

            Vector2 targetCenter = targetPosition;
            targetCenter -= NPC.Size / 2f;
            float targetAngle = NPC.AngleTo(targetCenter) - MathHelper.PiOver2;

            //drawColor *= opacity;

            float someValue = NPC.localAI[2];
            if (NPC.IsABestiaryIconDummy) {
                someValue = 1f/*localAI2()*/;
            }

            float scale = Helper.Clamp01(someValue) * appearanceFactor;

            float waveOffset = Main.GlobalTimeWrappedHourly + NPC.whoAmI;

            int pupilMaxFrames = 2;
            int pupilFrameY = (int)(waveOffset * 7.5f % pupilMaxFrames);
            Rectangle pupilClip = _eyeTexture.Frame(1, pupilMaxFrames, frameY: pupilFrameY);

            SpriteEffects flip = SpriteEffects.None;

            float _dashOpacity = 0.5f;

            int length = NPC.oldPos.Length - 1;
            for (int num173 = 1; num173 < length; num173 += 1) {
                _ = ref NPC.oldPos[num173];
                Color color39 = drawColor;
                color39 = color39.MultiplyRGBA(EternalHorror.MainPurpleColor);
                color39.R = (byte)(1f * (double)(int)color39.R * (double)(length - num173) / length);
                color39.G = (byte)(1f * (double)(int)color39.G * (double)(length - num173) / length);
                color39.B = (byte)(1f * (double)(int)color39.B * (double)(length - num173) / length);
                color39.A = (byte)(1f * (double)(int)color39.A * (double)(length - num173) / length);
                //color39 *= MathHelper.Clamp(NPC.velocity.Length(), 0f, 9f) / 9f;
                color39 *= 1f - num173 / length;
                //color39 *= _trailOpacity;
                //color39 *= 0.8f;
                color39 *= 1f;
                color39 *= _dashOpacity;
                Rectangle frame7 = NPC.frame;
                Vector2 origin = NPC.frame.Centered();
                Vector2 pos = NPC.oldPos[num173];
                pos += NPC.Size / 2f;

                pos = Vector2.Lerp(pos, NPC.Center, Ease.SineIn(1f - _dashOpacity));

                pos -= screenPos;

                ShaderLoader.DistortShader.SetDefault(texture.Width * 2, texture.Height * 2);
                ShaderLoader.ApplyEffect(ShaderLoader.DistortShader.Effect, spriteBatch, () => {
                    spriteBatch.Draw(texture,
                    pos,
                    frame7, color39 * NPC.Opacity, NPC.rotation, origin, NPC.scale * scale, flip, 0f);
                });
            }

            ShaderLoader.DistortShader.SetDefault(texture.Width * 2, texture.Height * 2);
            ShaderLoader.ApplyEffect(ShaderLoader.DistortShader.Effect, spriteBatch, () => {
                NPC.QuickDraw(spriteBatch, screenPos, drawColor, texture: texture, effect: flip, scale: scale);
                NPC.QuickDraw(spriteBatch, screenPos, drawColor, rotation: 0f, frameBox: pupilClip, texture: _eyeTexture.Value, effect: flip, scale: scale,
                    position: NPC.Center + NPC.DirectionTo(targetPosition) * (NPC.IsABestiaryIconDummy ? 0f : 5f));
            });

            //EternalHorror.DrawContext drawContext = new(spriteBatch, position, texture, NPC.frame, drawColor, 0f, default, screenPos);
            //EternalHorror.DrawUnderShadowEffect(drawContext, (newPosition, newColor) => {
            //    Vector2 center = NPC.Center;
            //    NPC.Center = newPosition;
            //    ShaderLoader.DistortShader.SetDefault(texture.Width * 2, texture.Height * 2);
            //    ShaderLoader.ApplyEffect(ShaderLoader.DistortShader.Effect, spriteBatch, () => {
            //        NPC.QuickDraw(spriteBatch, screenPos, newColor, texture: texture, effect: flip, scale: scale);
            //        NPC.QuickDraw(spriteBatch, screenPos, newColor, frameBox: pupilClip, texture: _eyeTexture.Value, effect: flip, scale: scale);
            //    });
            //    NPC.Center = center;
            //}, sinWaveOffset: WaveOffset,
            //   progress: timeLeftProgress * 0.25f,
            //   opacity: 0.375f,
            //   sinStep: _shadowTime,
            //   offsetAmount: 32f / MathHelper.Lerp(1f, 4f, scale),
            //   shadowPositionOffset: (k) => Vector2.UnitY.RotatedBy(targetAngle) * 10f * (k / MathHelper.TwoPi));

            ShaderLoader.DistortShader.SetDefault(texture.Width * 2, texture.Height * 2);
            ShaderLoader.ApplyEffect(ShaderLoader.DistortShader.Effect, spriteBatch, () => {
                float scale2 = MathHelper.Lerp(3.5f, 1f, appearanceFactor);
                Color color2 = drawColor;
                color2 = color2.MultiplyRGBA(Color.Lerp(EternalHorror.MainPurpleColor, Color.White, 0f));
                color2 = color2.MultiplyRGBA(Color.Lerp(EternalHorror.MainPurpleColor, Color.White, MathHelper.Lerp(0.5f, 0.75f, 0.75f)));
                color2 = color2.MultiplyAlpha(0.5f);
                color2 *= 1f - appearanceFactor;
                color2 *= Utils.GetLerpValue(0f, 0.125f, appearanceFactor, true);
                NPC.QuickDraw(spriteBatch, screenPos, color2, texture: _glowTexture.Value, effect: flip, scale: scale2);
                NPC.QuickDraw(spriteBatch, screenPos, color2, rotation: 0f, frameBox: pupilClip, texture: _eyeTexture.Value, effect: flip, scale: scale2,
                    position: NPC.Center + NPC.DirectionTo(targetPosition) * (NPC.IsABestiaryIconDummy ? 0f : 5f));
            });
        }

        return false;
    }
}
