using Consolaria.Common;
using Consolaria.Common.ModSystems;
using Consolaria.Common.Particles;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.GameContent.Events;
using Terraria.Graphics.Renderers;
using Terraria.ID;
using Terraria.ModLoader;

namespace Consolaria.Content.NPCs.Bosses.EternalHorror;

sealed partial class EternalHorror : ModNPC {
    public static byte CLONECOUNTAVAILABLE => 10;
    private static ushort CLONEACTIVETIME => Helper.SecondsToFrames(10);
    private static byte RAYCOUNTMAX => 10;
    private static byte SPAWNRAYCOUNTONSPAWN => RAYCOUNTMAX;
    private static float RAYSTARTPROGRESS => 2f;

    public static float SPAWNOFFSETY => -850f * 0.875f;

    private static HashSet<CloneInfo> _cloneDataCache = [];

    private partial void Unload_Caches() {
        _cloneDataCache.Clear();
        _cloneDataCache = null;
    }

    public record struct CloneStarInfo(Vector2 Position,
                                       float Progress,
                                       float Rotation = 0f) {
        public readonly bool Active => Progress != 0f;
    }

    public record struct CloneInfo(Vector2 Position, Vector2 TargetPosition, ushort TimeLeft,
                                                                             ushort MaxTimeLeft,
                                                                             float Rotation = 0f,
                                                                             Vector2 VisualPosition = default,
                                                                             Vector2 Velocity = default,
                                                                             bool ShouldUpdateVisualPosition = true,
                                                                             Vector2[] OldVisualPositions = default,
                                                                             float[] OldRotations = default,
                                                                             float DashOpacity = 0f,
                                                                             bool ShouldFade = false,
                                                                             CloneStarInfo[] CloneStarData = null,
                                                                             float AllStarOpacityFactor = 0f,
                                                                             float LerpVelocityValue = 1f,
                                                                             int ExplosionTime = -1,
                                                                             bool ShouldDoLaserAttack = false,
                                                                             ushort LaserAttackTime_Current = 0,
                                                                             ushort LaserAttackTime_Max = 0,
                                                                             bool ShouldSlowdown = false,
                                                                             int PlayerIndex = -1) {
        public static float OPACITYMAXTIMELEFTFACTOR => 0.75f;
        public static ushort EXPLOSIONTIME => Helper.SecondsToFrames(2f);

        public readonly float TimeLeftProgress => Helper.Clamp01((float)TimeLeft / MaxTimeLeft);
        public readonly bool Active => TimeLeftProgress > 0f;
        public readonly float Opacity {
            get {
                float timeLeftProgress = TimeLeftProgress;
                float opacity = 1f;
                opacity *= 1f - Utils.GetLerpValue(OPACITYMAXTIMELEFTFACTOR, 1f, timeLeftProgress, true);
                if (ShouldFade) {
                    opacity *= Utils.GetLerpValue(0f, 0.25f, timeLeftProgress, true);
                }
                return opacity;
            }
        }

        public readonly float ExplosionProgress => 1f - Utils.GetLerpValue(0f, EXPLOSIONTIME, ExplosionTime, true);
        public readonly float ExplosionProgress2 => Utils.GetLerpValue(0.25f, 1f, ExplosionProgress == 1f ? 0f : ExplosionProgress, true);

        public void PrepareLaserAttack(ushort time) {
            ShouldDoLaserAttack = true;
            LaserAttackTime_Max = time;
        }

        public void ForceFade() {
            if (TimeLeft > CLONEACTIVETIME * 0.25f) {
                TimeLeft = (ushort)(CLONEACTIVETIME * 0.25f);
            }
        }

        public readonly Vector2 GetFinalClonePosition(Player target) {
            Vector2 targetCenter = target.Center,
                    clonePosition = Position,
                    cloneTargetCenter = TargetPosition;
            Vector2 position = targetCenter;
            position += clonePosition - cloneTargetCenter;
            return position;
        }

        public readonly void AddStar(Vector2 position) {
            if (!Active) {
                return;
            }
            int nextStarIndex = 0;
            for (int i = 0; i < CloneStarData.Length; i++) {
                if (CloneStarData[i].Progress != 0f) {
                    nextStarIndex++;
                }
            }
            CloneStarData[nextStarIndex] = new CloneStarInfo(Position: position - VisualPosition,
                                                             Progress: 1f,
                                                             Rotation: MathHelper.TwoPi * Main.rand.NextFloat());
        }

        public void UpdateStars() {
            float starOpacityExtra = 0f;
            int count = 1;
            for (int i = 0; i < CloneStarData.Length; i++) {
                CloneStarData[i].Progress = Helper.Approach(CloneStarData[i].Progress, 0f, 0.05f);
                if (CloneStarData[i].Active) {
                    starOpacityExtra += 1f - CloneStarData[i].Progress;
                    count++;
                }
            }
            starOpacityExtra /= count;
            starOpacityExtra *= 1.5f;
            AllStarOpacityFactor = Helper.Approach(AllStarOpacityFactor, starOpacityExtra, 0.1f);
        }
    }

    private CloneInfo[] _cloneData = null;
    private Vector2 _dashVelocity;
    private float _forcedRotationOffset;
    private Vector2 _tempPosition;
    private Vector2 _cloneTargetPosition;

    private Vector2 _eyeVelocity;
    private float _eyeScale;
    private float _eyeDirectionChangeTime, _eyeAngle, _eyeAngle2;
    private float _shouldDoScytheAttackValue, _shouldDoSpiralAttackValue, _shouldDoBigLaserAttackValue;
    private float _shouldBurstLaserAfter;

    private float _offsetFactor;

    internal Vector2 _targetPosition, _targetVelocity;

    private float _ai4, _ai5;

    private bool _bloodMoon_Inner;

    internal static bool bloodMoon;
    internal static float bloodMoonOpacity;

    public override void SendExtraAI(BinaryWriter writer) {
        writer.Write(_ai4);
        writer.Write(_ai5);

        writer.Write(_shouldDoScytheAttackValue);
        writer.Write(_shouldDoSpiralAttackValue);
        writer.Write(_shouldDoBigLaserAttackValue);
        writer.Write(_shouldBurstLaserAfter);

        writer.WriteVector2(_dashVelocity);
        writer.WriteVector2(_tempPosition);

        writer.Write(_allPlayersAreDead);
    }

    public override void ReceiveExtraAI(BinaryReader reader) {
        _ai4 = reader.ReadSingle();
        _ai5 = reader.ReadSingle();

        _shouldDoScytheAttackValue = reader.ReadSingle();
        _shouldDoSpiralAttackValue = reader.ReadSingle();
        _shouldDoBigLaserAttackValue = reader.ReadSingle();
        _shouldBurstLaserAfter = reader.ReadSingle();

        _dashVelocity = reader.ReadVector2();
        _tempPosition = reader.ReadVector2();

        _allPlayersAreDead = reader.ReadBoolean();
    }

    private bool _allPlayersAreDead;

    public Vector2 EyeVelocity => _eyeVelocity;

    public float LaserRotation { get; private set; }

    public ref float InitValue => ref NPC.ai[0];

    public ref float AICounter => ref NPC.ai[1];
    public ref float AICounter2 => ref NPC.ai[2];
    public ref float AICounter3 => ref NPC.ai[3];

    public ref float AttackCount => ref NPC.localAI[3];
    public ref float Phase2ScytheAttackAngle => ref NPC.localAI[3];
    public ref float SmoothFactor => ref NPC.localAI[2];
    public ref float Phase2ScytheAttackDirection => ref NPC.localAI[0];
    public ref float Phase2SpiralAttackDirection => ref NPC.localAI[0];
    public ref float LaserAttackCount => ref NPC.localAI[1];
    public ref float Phase2ScytheAttackProgress => ref NPC.localAI[1];
    public ref float Phase1DashAttackCount => ref NPC.localAI[1];
    public ref float Phase2DashAttackCount => ref NPC.localAI[1];
    public ref float Phase1LaserSpamPreparationSlowDown => ref AICounter3;
    public ref float Phase2LaserSpamPreparationSlowDown => ref AICounter3;

    public ref float Phase1CloneSpawn_ShouldDashAfterValue => ref NPC.localAI[0];
    //public ref float Phase1DashAttack_ShouldBurstLaserAfterValue => ref NPC.localAI[0];
    public ref float Phase1SpawnSummonAttack_DoneValue => ref NPC.localAI[0];
    public ref float Phase2_WasDoingCloneAattackValue => ref NPC.localAI[0];
    //public ref float Phase2CloneAttack_ShouldDoScytheAttackValue => ref NPC.localAI[0];

    public bool Init {
        get => InitValue != 0f;
        set => InitValue = value.ToInt();
    }

    public bool IsInSecondPhase => EternalHorrorSummonHandler.BlinkProgress_Out >= 1f && IsInSecondPhase_Base;
    public bool IsInSecondPhase_Base => Dead || NPC.life < NPC.lifeMax * 0.5f;
    public bool Dead => HasActiveState<DeathState>();

    public bool Phase1CloneSpawn_ShouldDashAfter {
        get => Phase1CloneSpawn_ShouldDashAfterValue != 0f;
        set => Phase1CloneSpawn_ShouldDashAfterValue = value.ToInt();
    }

    public bool Phase1DashAttack_ShouldSummonAfter {
        get => _shouldBurstLaserAfter != 0f;
        set => _shouldBurstLaserAfter = value.ToInt();
    }

    public bool Phase1SpawnSummonAttack_Done {
        get => Phase1SpawnSummonAttack_DoneValue != 0f;
        set => Phase1SpawnSummonAttack_DoneValue = value.ToInt();
    }

    public bool WasDoingCloneAttack {
        get => Phase2_WasDoingCloneAattackValue != 0f;
        set => Phase2_WasDoingCloneAattackValue = value.ToInt();
    }

    public bool Phase2CloneAttack_ShouldDoScytheAttack {
        get => _shouldDoScytheAttackValue != 0f;
        set => _shouldDoScytheAttackValue = value.ToInt();
    }

    public bool Phase2ShouldDoSpiralAttack {
        get => _shouldDoSpiralAttackValue != 0f;
        set => _shouldDoSpiralAttackValue = value.ToInt();
    }

    public bool Phase2ShouldDoBigLaserAttack {
        get => _shouldDoBigLaserAttackValue != 0f;
        set => _shouldDoBigLaserAttackValue = value.ToInt();
    }

    public float SecondPhaseOpacity => Helper.Clamp01(_secondPhaseOpacity);

    public override bool PreAI() => base.PreAI();

    public override void AI() {
        NPC.ShowNameOnHover = false;

        if (!EternalHorrorSummonHandler.EternalHorrorSummonEnded && !EternalHorrorSummonHandler.EternalHorrorShouldBeSummoned) {
            TargetPlayer();
            NPC.FaceTarget_New();

            EternalHorrorSummonHandler.PlayerIndexWhoSummon = Main.player[NPC.target].whoAmI;

            EternalHorrorSummonHandler.StartSummoningEternalHorror();

            if (Helper.IsServer()) {
                ModPacket packet = Mod.GetPacket();
                packet.Write((byte)Consolaria.MessageType.EternalHorrorSummon);
                packet.Write((byte)EternalHorrorSummonHandler.PlayerIndexWhoSummon);
                packet.Send();
            }

            NPC.KillNPC();

            NPC.boss = false;

            return;
        }

        NPC.ShowNameOnHover = true;

        //if (!Main.dedServ) {
        //    bool drank = !Main.swapMusic == Main.drunkWorld && !Main.remixWorld;
        //    Music = ModContent.GetInstance<ConsolariaConfig>().vanillaBossMusicEnabled ?
        //        (drank ? MusicID.OtherworldlyBoss2 : MusicID.Boss5)
        //        : bloodMoon ? MusicLoader.GetMusicSlot(Mod, "Assets/Music/EerieOcram") :
        //        (drank ? MusicLoader.GetMusicSlot(Mod, "Assets/Music/EmperorOfDarkness") : MusicLoader.GetMusicSlot(Mod, "Assets/Music/Ocram"));

        //    Main.NewText(Music);
        //}

        NPC.boss = true;

        OnSpawn();
        MakeMidnight(speedFactor: 1f, secondPhase: IsInSecondPhase);
        UpdateStates();
        UpdateClones();
        ForceUpdateRotation();

        UpdateVisuals();
        HandleRays();
    }

    public override void PostAI() {
        if (!Init) {
            return;
        }

        if (NPC.HasValidTarget) {
            NPCAimedTarget targetData10 = NPC.GetTargetData();
            Vector2 targetPosition = (targetData10.Invalid ? NPC.Center : targetData10.Center);
            Vector2 targetVelocity = (targetData10.Invalid ? NPC.velocity : targetData10.Velocity);

            _targetPosition = Vector2.Lerp(_targetPosition, targetPosition, 1f);
            _targetVelocity = Vector2.Lerp(_targetPosition, targetVelocity, 1f);
        }

        if (_bloodMoon_Inner) {
            bloodMoon = true;
        }

        TryToPlayAmbientSounds();

        AdjustSoundPositions();

        SomeSecondPhaseShitCode();
        UpdateCustomImmunityFrames();

        if (!_allPlayersAreDead) {
            if (!Dead) {
                if (/*NPC.GetTargetPlayer().dead || */!NPC.HasValidTarget) {
                    TargetPlayer();
                    NPC.FaceTarget_New();
                    if (/*NPC.GetTargetPlayer().dead || */!NPC.HasValidTarget) {
                        _allPlayersAreDead = true;
                    }
                }
            }
        }
        else {
            EternalHorrorSummonHandler.Blackening_ForDeath = Helper.Approach(EternalHorrorSummonHandler.Blackening_ForDeath, 1f, 1 / 60f * 0.75f);
            if (EternalHorrorSummonHandler.Blackening_ForDeath >= 1f) {
                NPC.KillNPC();
                foreach (NPC npc in Main.ActiveNPCs) {
                    if (npc.type == ModContent.NPCType<EternalServant>()) {
                        npc.KillNPC();
                    }
                }
            }
        }

        NPC.damage = GetFinalBodyDamage(NPC.defDamage);
        NPC.defense = (int)(NPC.defDefense * (IsInSecondPhase ? DEFENSEFACTOR_PHASE2 : 1f));
    }

    public override bool CheckDead() {
        if (!Dead) {
            DeactivateAllStates();
            if (!HasActiveState<DeathState>()) {
                StopAllSounds();

                PlayDeathRoarSound();
                if (!DownedBossSystem.downedEternalHorror)
                {
                    if (!Helper.IsClient()) {
                        LanternNight.WorldClear();
                        LanternNight.ManualLanterns = true;
                        LanternNight.NextNightIsLanternNight = false;
                        LanternNight.GenuineLanterns = false;
                        LanternNight.LanternNightsOnCooldown = Main.rand.Next(5, 11);
                    }
                }
            }
            ActivateState<DeathState>();

            NPC.dontTakeDamage = true;
            NPC.life = NPC.lifeMax;

            return false;
        }
        else if (_ai4 != 0f) {
            return true;
        }

        return false;
    }

    private void OnSpawn() {
        _bloodMoon_Inner = Main.bloodMoon;

        if (Init) {
            return;
        }

        //if (_bloodMoon_Inner) {
        //    EternalHorror.bloodMoonOpacity = 1f;
        //}

        IntiAmbientSounds();

        PlaySoundOnSpawn();

        InitializeCustomImmunityFrames();

        ResetFlashTime();

        PlaySpawnRoarSound();

        Init = true;

        ResetLaserAttack(applyIncreasedDelay: true, applyExtraIncreasedDelay2: true);

        TargetPlayer();

        SpawnFromAbove();

        InitializeClones();

        InitializeStates();

        ActivateState<Phase1MoveToPlayer>();
        ActivateState<Phase1BurstLaserAttack>();

        InitializeRays();
        SpawnRays();
    }

    private void PlaySpawnRoarSound() {
        //SoundEngine.PlaySound(new SoundStyle($"{nameof(Consolaria)}/Assets/Sounds/OcramRoar") with { Pitch = -0.25f }, Main.player[NPC.target].Center);
    }

    private void InitializeClones() {
        _cloneData = new CloneInfo[CLONECOUNTAVAILABLE];
    }

    private Vector2 GetCloneSpawnPosition(Player player) {
        Player target = player/*NPC.GetTargetPlayer()*/;
        Vector2 npcCenter = NPC.Center,
                targetCenter = target.Center;
        float offsetFromBoss = 650f;
        Vector2 clonePosition = targetCenter + npcCenter.DirectionTo(targetCenter) * MathF.Min(offsetFromBoss, (npcCenter - targetCenter).Length());
        Vector2 result = clonePosition;
        int attempts = 30;
        while (attempts-- > 0 && result.Distance(targetCenter) < offsetFromBoss / 2f) {
            result += result.DirectionFrom(targetCenter) * 10f;
        }
        attempts = 300;
        while (attempts-- > 0 && result.Distance(targetCenter) > offsetFromBoss * 0.75f) {
            result -= result.DirectionFrom(targetCenter) * 1f;
        }
        return result;
    }

    private void SpawnClones(bool insta = false) {
        //if (!NPC.HasPlayerTarget) {
        //    return;
        //}
        int activePlayerCount = 0;
        foreach (Player player in Main.ActivePlayers) {
            activePlayerCount++;
        }
        int max = Math.Min(4, activePlayerCount);
        int[] playerIndexes = new int[max];
        int taken = 0;
        for (int i = 0; i < Main.player.Length; i++) {
            if (!Main.player[i].active) {
                continue;
            }
            float aggro = Main.player[i].aggro;
            int index = taken;
            for (int j = 0; j < taken; j++) {
                if (aggro > Main.player[playerIndexes[j]].aggro) {
                    index = j;
                    break;
                }
            }
            if (index >= max) {
                continue;
            }
            for (int j = Math.Min(taken, max - 1); j > index; j--) {
                playerIndexes[j] = playerIndexes[j - 1];
            }
            playerIndexes[index] = i;
            if (taken < max) {
                taken++;
            }
        }
        for (int k = 0; k < taken; k++) {
            int playerIndex = playerIndexes[k];
            if (playerIndex == -1) {
                continue;
            }
            int nextCloneAddedIndex = 0;
            for (int i = 0; i < _cloneData.Length; i++) {
                ref CloneInfo cloneInfo = ref _cloneData[i];
                if (cloneInfo.Active) {
                    nextCloneAddedIndex++;
                }
            }
            //OnIterateActiveCloneData((ref cloneInfo) => nextCloneAddedIndex++);
            if (nextCloneAddedIndex >= CLONECOUNTAVAILABLE) {
                continue;
            }
            Player target = Main.player[playerIndex];
            Vector2 targetCenter = target.Center;
            Vector2 clonePosition = GetCloneSpawnPosition(target);
            ushort cloneActiveTime = CLONEACTIVETIME;
            _cloneData[nextCloneAddedIndex] = new CloneInfo(Position: clonePosition,
                                                            TargetPosition: targetCenter,
                                                            TimeLeft: cloneActiveTime,
                                                            MaxTimeLeft: cloneActiveTime,
                                                            VisualPosition: NPC.Center,
                                                            Rotation: NPC.rotation,
                                                            Velocity: default,
                                                            ShouldUpdateVisualPosition: false,
                                                            OldVisualPositions: new Vector2[NPC.oldPos.Length],
                                                            OldRotations: new float[NPC.oldRot.Length],
                                                            DashOpacity: 0f,
                                                            CloneStarData: new CloneStarInfo[100],
                                                            PlayerIndex: target.whoAmI);
            if (insta) {
                _cloneData[nextCloneAddedIndex].TimeLeft = (ushort)(_cloneData[nextCloneAddedIndex].MaxTimeLeft * MathHelper.Lerp(CloneInfo.OPACITYMAXTIMELEFTFACTOR, 1f, 0.75f));
                //_cloneData[nextCloneAddedIndex].LerpVelocityValue = 0f;
            }
        }
    }

    private partial void InitializeStates();

    internal static double _time;
    internal static bool _dayTime;

    public static void MakeMidnight(float speedFactor = 1f, bool secondPhase = false) {
        float expFactor = 0.025f * speedFactor;

        Main.fastForwardTimeToDawn = false;
        Main.fastForwardTimeToDusk = false;

        //if (secondPhase) {
        //    if (!Main.dayTime) {
        //        expFactor *= 4;
        //        float to = (float)Main.nightLength;
        //        float lerpValue = 1f - MathF.Exp(-expFactor);
        //        Main.time = MathHelper.Lerp((float)Main.time, to, lerpValue);
        //    }
        //    else {
        //        float to = (float)Main.dayLength / 2;
        //        float lerpValue = 1f - MathF.Exp(-expFactor);
        //        Main.time = MathHelper.Lerp((float)Main.time, to, lerpValue);
        //    }

        //    return;
        //}

        //if (Math.Abs(_time - Main.time) > 10) {
        //    _time = Main.time;
        //}

        if (Main.dayTime) {
            expFactor *= 4;
            float to = (float)Main.dayLength;
            float lerpValue = 1f - MathF.Exp(-expFactor);
            _time = MathHelper.Lerp((float)_time, to, lerpValue);

            if (Main.time >= Main.dayLength - 1) {
                Main.time = _time = 0.0;
                Main.dayTime = _dayTime = false;
            }
        }
        else {
            float to = (float)Main.nightLength / 2;
            float lerpValue = 1f - MathF.Exp(-expFactor);
            _time = MathHelper.Lerp((float)_time, to, lerpValue);

            if (Main.time >= Main.nightLength - 1) {
                Main.time = _time = 0.0;
                Main.dayTime = _dayTime = true;
            }
        }

        //Main.raining = true;
        //Main.cloudAlpha = 0.5f;
        //Main.lightning = 0f;
    }

    private void UpdateStates() {
        IAIState[] states = [.. _activeStates];
        foreach (IAIState activeState in states) {
            activeState.OnActiveUpdate(npc: NPC, boss: Self);
        }
    }

    public void PrepareLaserAttackForClones(ushort time) {
        for (int i = 0; i < _cloneData.Length; i++) {
            ref CloneInfo cloneInfo = ref _cloneData[i];
            if (cloneInfo.Active) {
                cloneInfo.PrepareLaserAttack(time);
            }
        }
        //OnIterateActiveCloneData((ref cloneInfo) => {
        //    cloneInfo.PrepareLaserAttack(time);
        //});
    }

    private void UpdateClones() {
        for (int i = 0; i < _cloneData.Length; i++) {
            ref CloneInfo cloneInfo = ref _cloneData[i];
            if (cloneInfo.Active) {
                if (cloneInfo.TimeLeft > CLONEACTIVETIME * 0.25f || cloneInfo.ShouldFade) {
                    cloneInfo.TimeLeft--;
                }
            }
            else {
                continue;
            }

            Player target = Main.player[cloneInfo.PlayerIndex];

            for (int num7 = cloneInfo.OldVisualPositions.Length - 1; num7 > 0; num7--) {
                cloneInfo.OldVisualPositions[num7] = cloneInfo.OldVisualPositions[num7 - 1];
                cloneInfo.OldRotations[num7] = cloneInfo.OldRotations[num7 - 1];
            }

            cloneInfo.OldVisualPositions[0] = cloneInfo.VisualPosition;
            cloneInfo.OldRotations[0] = cloneInfo.Rotation;

            cloneInfo.LerpVelocityValue = Helper.Approach(cloneInfo.LerpVelocityValue, 1f, 0.125f * 0.125f);

            float lerpValueFactor = cloneInfo.LerpVelocityValue;

            //if (!HasActiveState<Phase1DashAttack>() || Phase1LastDash) {
            //    if (!cloneInfo.ShouldUpdateVisualPosition) {
            //        cloneInfo.VisualPosition = Vector2.Lerp(cloneInfo.VisualPosition, cloneInfo.GetFinalClonePosition(target), 0.125f * cloneInfo.LerpVelocityValue);
            //    }
            //    else {
            //        cloneInfo.Velocity *= 0.98f;
            //    }
            //}
            //else {
            //    cloneInfo.ShouldUpdateVisualPosition = true;
            //}
            if (!cloneInfo.ShouldUpdateVisualPosition) {
                cloneInfo.VisualPosition = Vector2.Lerp(cloneInfo.VisualPosition, cloneInfo.GetFinalClonePosition(target),
                    0.125f * lerpValueFactor);
            }
            else {
                if (IsInSecondPhase) {
                    //Main.NewText(cloneInfo.TimeLeftProgress);
                }
                //cloneInfo.Velocity *= 0.98f;
            }
            cloneInfo.VisualPosition += cloneInfo.Velocity;

            cloneInfo.UpdateStars();

            if (cloneInfo.ExplosionTime > 0) {
                cloneInfo.ExplosionTime--;
                if (cloneInfo.ExplosionTime == CloneInfo.EXPLOSIONTIME - (int)MathHelper.Lerp(CloneInfo.EXPLOSIONTIME / 3, CloneInfo.EXPLOSIONTIME / 2, 0.5f)) {
                    PlayCloneExplosionPreparationSound2();
                }
                if (cloneInfo.ExplosionTime == 0) {
                    cloneInfo.TimeLeft = 0;

                    Vector2 position = cloneInfo.VisualPosition;
                    SpawnCloneExplosion(position, cloneInfo.PlayerIndex);
                }
            }

            if (!cloneInfo.ShouldFade) {
                if (cloneInfo.TimeLeft > CLONEACTIVETIME * 0.25f) {
                    if (/*IsInSecondPhase && */cloneInfo.Opacity < 1f/*(IsInSecondPhase ? 1f : 0.375f)*/ && cloneInfo.ExplosionTime == -1) {
                        Vector2 targetCenter = target.Center;

                        cloneInfo.Position = GetCloneSpawnPosition(target);
                        cloneInfo.TargetPosition = targetCenter;
                    }
                }
            }

            //float rayAlpha = cloneInfo.ExplosionProgress2;

            //Vector3 lightColor = MainPurpleColor_Dynamic.ToVector3() * rayAlpha;
            //Lighting.AddLight(cloneInfo.VisualPosition, lightColor);

            if (cloneInfo.ExplosionProgress2 > 0f) {
                _eyeEffectOpacity = Helper.YoYo(cloneInfo.ExplosionProgress2);
            }

            if (cloneInfo.ShouldSlowdown) {
                cloneInfo.Velocity *= 0.9f;
            }

            int dustCount = 1;
            dustCount += (int)MathF.Floor(cloneInfo.ExplosionProgress2 * 2);
            if (!Main.dedServ) {
                for (int k = 0; k < dustCount; k++) {
                    float opacityChance = MathF.Max(cloneInfo.ExplosionProgress2 * 0.75f, cloneInfo.Opacity * 1f) * (cloneInfo.ExplosionProgress2 > 0f ? 1f : 0.875f);
                    if (Main.rand.NextChance(/*IsInSecondPhase ? */opacityChance/* : MathF.Max(0.5f, MathF.Max(cloneInfo.DashOpacity, cloneInfo.Velocity.Length() / Phase1DashAttack.DASHSTRENGTH))*/)
                        && Main.rand.NextBool(1)) {
                        Color colorTint = MainPurpleColor * 0.375f;
                        colorTint *= opacityChance;

                        Vector2 offset = new Vector2(NPC.width, NPC.height) * new Vector2(Main.rand.NextFloat(-0.5f, 0.5f), Main.rand.NextFloat(-0.5f, 0.5f));
                        offset *= Utils.Remap(1f - cloneInfo.ExplosionProgress2, 0f, 1f, 0.5f, 1f, true);
                        offset = offset.RotatedBy(cloneInfo.Rotation);
                        Vector2 position = cloneInfo.VisualPosition + offset;
                        Vector2 velocity = cloneInfo.Velocity;
                        position += velocity;
                        velocity *= 0.2f;

                        velocity += position.DirectionFrom(cloneInfo.VisualPosition) * MathHelper.Lerp(7.5f, 10f, cloneInfo.ExplosionProgress2) * MathF.Max(0.125f * 0.875f, cloneInfo.ExplosionProgress2);

                        FadingParticle fadingParticle = ParticlePools.FadingParticlePool.RequestParticle();
                        fadingParticle.SetBasicInfo(TextureAssets.Star[0], null, velocity, position);
                        float num = 25f/* * Main.rand.NextFloat(0.5f, 1f)*/;
                        fadingParticle.SetTypeInfo(num);
                        fadingParticle.AccelerationPerFrame = velocity / num;
                        fadingParticle.ColorTint = colorTint;
                        fadingParticle.FadeInNormalizedTime = 0.5f;
                        fadingParticle.FadeOutNormalizedTime = 0.5f;
                        fadingParticle.Rotation = Main.rand.NextFloat() * ((float)Math.PI * 2f);
                        fadingParticle.Scale = Vector2.One * (0.5f + 0.5f * Main.rand.NextFloat() + cloneInfo.ExplosionProgress2 * 0.375f) * 1.25f;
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
                }
            }

            //if (!cloneInfo.ShouldUpdateVisualPosition)
            {
                Vector2 targetCenter = target.Center/*_cloneTargetPosition*/,
                        clonePosition = cloneInfo.VisualPosition;
                float angleToTarget = clonePosition.AngleTo(targetCenter) - MathHelper.PiOver2;
                cloneInfo.Rotation = cloneInfo.Rotation.AngleLerp(angleToTarget, ROTATIONLERP * 0.5f/* * lerpValueFactor*/);
            }

            //if (IsInSecondPhase && !cloneInfo.ShouldUpdateVisualPosition) {
            //    if (cloneInfo.TimeLeft > CLONEACTIVETIME * 0.25f && cloneInfo.Opacity >= 0.5f && cloneInfo.TimeLeft % 25 == 0) {
            //        Vector2 cloneEyePosition = cloneInfo.VisualPosition;
            //        cloneEyePosition += Vector2.UnitY.RotatedBy(cloneInfo.Rotation) * -45f;
            //        SpawnScythe(Vector2.Zero, shootBasedOnRotation: true, clonePosition: cloneEyePosition);

            //        _eyeEffectOpacity = 1f;
            //    }
            //}

            if (cloneInfo.ShouldDoLaserAttack) {
                cloneInfo.ShouldDoLaserAttack = false;
                cloneInfo.LaserAttackTime_Current++;
            }
            if (cloneInfo.LaserAttackTime_Current > 0) {
                cloneInfo.LaserAttackTime_Current++;

                if (cloneInfo.LaserAttackTime_Current % (IsInSecondPhase ? 4 : 2) == 0) {
                    Vector2 cloneEyePosition = cloneInfo.VisualPosition;
                    cloneEyePosition += Vector2.UnitY.RotatedBy(cloneInfo.Rotation) * -45f;
                    _eyeEffectOpacity = 1f;
                    ShootLaser(shootBasedOnRotation: true, clonePosition: cloneEyePosition, 
                        reflectedFromStart: true, targetPosition: target.Center, targetVelocity: target.velocity, playerIndex: cloneInfo.PlayerIndex);

                    if (Main.rand.NextBool()) {
                        cloneInfo.AddStar(cloneEyePosition);
                    }
                }

                if (cloneInfo.LaserAttackTime_Current > (cloneInfo.LaserAttackTime_Max * (IsInSecondPhase ? 1/*2*/ : 1))) {
                    cloneInfo.LaserAttackTime_Current = 0;
                }
            }
        }
    }

    public HashSet<CloneInfo> GetActiveCloneData() {
        _cloneDataCache.Clear();
        HashSet<CloneInfo> clonePositions = _cloneDataCache;
        if (!Init) {
            return clonePositions;
        }
        foreach (CloneInfo cloneInfo in _cloneData) {
            if (!cloneInfo.Active) {
                continue;
            }

            clonePositions.Add(cloneInfo);
        }

        return clonePositions;
    }

    private delegate void RefAction<T>(ref T value);
    //private void OnIterateActiveCloneData(RefAction<CloneInfo> actionWithClone) {
    //    for (int i = 0; i < _cloneData.Length; i++) {
    //        ref CloneInfo cloneInfo = ref _cloneData[i];
    //        if (cloneInfo.Active) {
    //            actionWithClone(ref cloneInfo);
    //        }
    //    }
    //}

    private void TargetPlayer(bool faceTarget = false) {
        NPC.TargetClosest(faceTarget: faceTarget);
        if (NPC.ShouldTargetPlayer()) {
            NPC.TargetClosest(faceTarget: faceTarget);
        }
    }

    private void SpawnFromAbove() {
        Vector2 spawnOffset = new(0f, SPAWNOFFSETY);
        NPC.Center = NPC.GetTargetData().Center + spawnOffset;
    }

    private void ResetLaserAttack(bool applyIncreasedDelay = false,
                                  bool applyExtraIncreasedDelay = false,
                                  bool applyExtraIncreasedDelay2 = false) {
        if (applyIncreasedDelay) {
            AICounter = -(int)(Phase1BurstLaserAttack.LASERATTACKTIME / 1f);
            if (applyExtraIncreasedDelay) {
                AICounter *= 2f;
            }
            if (applyExtraIncreasedDelay2) {
                AICounter *= 1.5f;
            }
            return;
        }
        AICounter = -(int)(Phase1BurstLaserAttack.LASERATTACKTIME / 2f);
    }

    private void ResetCounters() {
        AttackCount = 0;
        AICounter = 0f;
        AICounter2 = 0f;
        AICounter3 = 0f;
        _ai4 = 0f;
        _ai5 = 0;
    }

    public Vector2 GetEyePosition(bool forDrawing = false, float angle = -10f, bool laser = false) {
        Vector2 result = NPC.Center;

        if (IsInSecondPhase) {
            float rotation = NPC.rotation;
            Vector2 rotationStep = Vector2.UnitY.RotatedBy(rotation);

            float eyeScale = NPC.scale;
            eyeScale *= 1f/*Helper.Wave(0.875f, 1f, 5f, boss.whoAmI)*/;

            result -= rotationStep * 7.5f * eyeScale;

            result += rotationStep * 45f * (_eyeScale - 1f);

            if (_allPlayersAreDead || Dead) {
                _offsetFactor = Helper.Approach(_offsetFactor, 0f, 1 / 60f);
            }
            else {
                _offsetFactor = Helper.Approach(_offsetFactor, 1f, 1 / 60f);
            }

            if (angle == -10f) {
                angle = result.AngleTo(_targetPosition);

                float lerpValue = 1f;
                if (LaserRotation != 0f) {
                    angle = LaserRotation + MathHelper.PiOver2;
                    lerpValue = 0.125f;
                }

                //if (_allPlayersAreDead || Dead) {
                //    angle *= 0f;
                //}

                _eyeAngle2 = Utils.AngleLerp(_eyeAngle2, angle, lerpValue);
                angle = _eyeAngle2;
            }
            Vector2 angleToPlayer = Vector2.UnitX.RotatedBy(angle);
            result += angleToPlayer * 7.5f * _offsetFactor * eyeScale;

            if (!forDrawing) {
                result -= rotationStep * 45f * eyeScale;
            }
            else {
                result += _eyeVelocity;
                if (laser) {
                    result -= rotationStep * 45f * eyeScale * 1f;
                }
            }
        }

        return result;
    }

    public void SpawnScythe(Vector2 spawnOffset, bool shootBasedOnRotation = true, float angleShiftToPlayer = 0f, Vector2? clonePosition = null, Vector2? speed = null) {
        //if (!NPC.HasPlayerTarget) {
        //    return;
        //}

        const float Speed = 12f;
        //Player target = NPC.GetTargetPlayer();
        NPCAimedTarget targetData10 = NPC.GetTargetData();
        Vector2 targetPosition = _targetPosition;
        Vector2 targetVelocity = _targetVelocity;

        clonePosition ??= GetEyePosition();

        Vector2 vector8 = clonePosition.Value;
        vector8 += spawnOffset.RotatedBy(NPC.rotation - MathHelper.PiOver4);

        //SoundEngine.PlaySound(SoundID.Item33, vector8);
        SoundEngine.PlaySound(ScytheCastSound(), vector8);

        float rotation = NPC.rotation + MathHelper.PiOver2;
        if (shootBasedOnRotation) {
            rotation = vector8.AngleTo(targetPosition + targetVelocity * Speed / 1f/*2f*/);
        }

        rotation += angleShiftToPlayer;
        float speedX = MathF.Cos(rotation) * Speed;
        float speedY = MathF.Sin(rotation) * Speed;

        if (speed != null) {
            speedX = speed.Value.X;
            speedY = speed.Value.Y;
        }

        Vector2 center = vector8;
        Vector2 velocity = new(speedX, speedY);

        SpawnEyeParticle(center, velocity);

        if (Helper.IsClient()) {
            return;
        }
        Projectile.NewProjectile(NPC.GetSource_FromAI(), vector8.X, vector8.Y, speedX, speedY, ModContent.ProjectileType<EternalHorrorScythe>(),
            GetScytheDamage(), GetScytheKnockback(), Main.myPlayer);
    }

    private void SpawnEyeParticle(Vector2 center, Vector2 velocity) {
        if (Main.dedServ) {
            return;
        }

        Color color = MainPurpleColor;

        int num5 = Main.rand.Next(20, 40);
        Vector2 positionInWorld = center;
        Vector2 movementVector = velocity * Main.rand.NextFloatDirection();
        PrettySparkleParticle prettySparkleParticle = ParticlePools.PrettySparkleParticlePool.RequestParticle();
        prettySparkleParticle.ColorTint = color.ModifyRGB(Main.rand.NextFloat(0.5f, 1f)) with { A = 20 };
        prettySparkleParticle.LocalPosition = positionInWorld;
        prettySparkleParticle.Rotation = MathHelper.TwoPi * Main.rand.NextFloat();
        prettySparkleParticle.Scale = new Vector2(8f, 0.4f);
        prettySparkleParticle.FadeInNormalizedTime = 0.1f;
        prettySparkleParticle.FadeOutNormalizedTime = 0.5f;
        prettySparkleParticle.TimeToLive = num5;
        prettySparkleParticle.FadeOutEnd = num5;
        prettySparkleParticle.FadeInEnd = num5 / 2;
        prettySparkleParticle.FadeOutStart = num5 / 2;
        prettySparkleParticle.AdditiveAmount = 0.35f;
        prettySparkleParticle.Velocity = movementVector;

        if (IsInSecondPhase) {
            prettySparkleParticle.Velocity *= 0f;

            prettySparkleParticle.Scale *= Main.rand.NextFloat(1f, 1.5f);
        }

        prettySparkleParticle.Velocity *= 0.3f;
        Main.ParticleSystem_World_OverPlayers.Add(prettySparkleParticle);
    }

    private void ShootLaser(bool shootBasedOnRotation = true, float angleShiftToPlayer = 0f, bool reflectedFromStart = false, Vector2? clonePosition = null, Vector2? targetPosition = null, Vector2? targetVelocity = null, int playerIndex = -1) {
        if (bloodMoon) {
            reflectedFromStart = false;
        }
        
        //if (!NPC.HasPlayerTarget) {
        //    return;
        //}

        const float Speed = 12f;

        clonePosition ??= GetEyePosition();

        Vector2 vector8 = clonePosition.Value;

        //target ??= NPC.GetTargetPlayer();

        NPCAimedTarget targetData10 = NPC.GetTargetData();
        targetPosition ??= _targetPosition;
        targetVelocity ??= _targetVelocity;

        //SoundEngine.PlaySound(SoundID.Item33, vector8);
        float rotation = NPC.rotation + MathHelper.PiOver2;
        if (shootBasedOnRotation) {
            rotation = vector8.AngleTo(targetPosition.Value + targetVelocity.Value * Speed / 2f);
        }

        rotation += angleShiftToPlayer;
        float speedX = MathF.Cos(rotation) * Speed;
        float speedY = MathF.Sin(rotation) * Speed;

        Vector2 center = vector8;
        Vector2 velocity = new(speedX, speedY);

        Color color = !reflectedFromStart ? MainRedColor_Dynamic : MainPurpleColor;

        if (!Main.dedServ) {
            if (playerIndex == -1 || Main.myPlayer == playerIndex) {
                int num5 = Main.rand.Next(20, 40);
                Vector2 positionInWorld = center;
                Vector2 movementVector = velocity * Main.rand.NextFloatDirection();
                PrettySparkleParticle prettySparkleParticle = ParticlePools.PrettySparkleParticlePool.RequestParticle();
                prettySparkleParticle.ColorTint = color.ModifyRGB(Main.rand.NextFloat(0.5f, 1f)) with { A = 20 };
                prettySparkleParticle.LocalPosition = positionInWorld;
                prettySparkleParticle.Rotation = NPC.rotation + (float)Math.PI / 2f;
                prettySparkleParticle.Scale = new Vector2(8f, 0.4f);
                prettySparkleParticle.FadeInNormalizedTime = 0.1f;
                prettySparkleParticle.FadeOutNormalizedTime = 0.5f;
                prettySparkleParticle.TimeToLive = num5;
                prettySparkleParticle.FadeOutEnd = num5;
                prettySparkleParticle.FadeInEnd = num5 / 2;
                prettySparkleParticle.FadeOutStart = num5 / 2;
                prettySparkleParticle.AdditiveAmount = 0.35f;
                prettySparkleParticle.Velocity = movementVector;

                if (IsInSecondPhase) {
                    prettySparkleParticle.Velocity *= 0f;

                    prettySparkleParticle.Scale *= Main.rand.NextFloat(1f, 1.5f);
                }

                prettySparkleParticle.Velocity *= 0.3f;
                Main.ParticleSystem_World_OverPlayers.Add(prettySparkleParticle);
            }
        }

        if (Helper.IsClient()) {
            return;
        }
        int damage = IsInSecondPhase ? GetLaserDamage_Phase2() : GetLaserDamage_Phase1();
        float knockBack = IsInSecondPhase ? GetLaserKnockback_Phase2() : GetLaserKnockback_Phase1();
        Projectile.NewProjectile(NPC.GetSource_FromAI(), vector8.X, vector8.Y, speedX, speedY, ModContent.ProjectileType<EternalHorrorLaser>(),
            damage, knockBack, Owner: Main.myPlayer, ai2: reflectedFromStart.ToInt(), ai0: playerIndex);
    }

    private void MakeTrailDust(float velocityFactor = 1f, float rotation = float.MaxValue) {
        if (Main.dedServ) {
            return;
        }

        Color colorTint = MainPurpleColor * 0.25f;

        Vector2 position = NPC.Center + Main.rand.NextVector2Circular(NPC.width, NPC.height) * 0.25f;
        Vector2 velocity = Vector2.UnitY.RotatedBy(MathHelper.TwoPi * Main.rand.NextFloat()) * 2.5f * Main.rand.NextFloat();
        FadingParticle fadingParticle = ParticlePools.FadingParticlePool.RequestParticle();
        var texture = _shadowTexture;
        Rectangle? frame = texture.Frame(1, 6, 0, Main.rand.Next(6));
        fadingParticle.SetBasicInfo(texture, frame, velocity, position);
        float num = 25f/* * Main.rand.NextFloat(0.5f, 1f)*/;
        fadingParticle.SetTypeInfo(num);
        fadingParticle.AccelerationPerFrame = velocity / num;
        fadingParticle.ColorTint = colorTint;
        fadingParticle.FadeInNormalizedTime = 0.5f;
        fadingParticle.FadeOutNormalizedTime = 0.5f;
        fadingParticle.Rotation = rotation == float.MaxValue ? NPC.rotation : rotation;
        fadingParticle.Scale = Vector2.One * (0.5f + 0.5f * Main.rand.NextFloat());
        fadingParticle.Velocity *= velocityFactor;
        Main.ParticleSystem_World_OverPlayers.Add(fadingParticle);
        //FadingParticle fadingParticle2 = fadingParticle;
        //fadingParticle = ParticlePools.FadingParticlePool.RequestParticle();
        //fadingParticle.SetBasicInfo(texture, frame, velocity, position);
        //fadingParticle.SetTypeInfo(num);
        //fadingParticle.AccelerationPerFrame = velocity / num;
        //fadingParticle.ColorTint = colorTint;
        //fadingParticle.ColorTint.A = 30;
        //fadingParticle.FadeInNormalizedTime = 0.5f;
        //fadingParticle.FadeOutNormalizedTime = 0.5f;
        //fadingParticle.Rotation = fadingParticle2.Rotation;
        //fadingParticle.Scale = fadingParticle2.Scale * 0.5f;
        //Main.ParticleSystem_World_OverPlayers.Add(fadingParticle);
    }

    private void ForceUpdateRotation() {
        NPC.rotation += _forcedRotationOffset;
        _forcedRotationOffset = _forcedRotationOffset.AngleLerp(0f, 0.75f);
    }

    private void ResetSmoothFactor(float value = 0f) {
        SmoothFactor = value;
    }

    private void DestroyClonesOnContact() {
        //OnIterateActiveCloneData((ref cloneInfo) => {
        //    Rectangle hitbox = NPC.Hitbox;
        //    Vector2 clonePosition = cloneInfo.VisualPosition;
        //    float cloneRotation = cloneInfo.Rotation;
        //    Vector2 cloneDirection = Vector2.UnitY.RotatedBy(cloneRotation);
        //    int width = NPC.width;
        //    float fluffFactor = 0.875f;
        //    width = (int)(width * fluffFactor);
        //    Vector2 clonePosition_Start = clonePosition + cloneDirection * NPC.height / 2f * fluffFactor,
        //            clonePosition_End = clonePosition + -cloneDirection * NPC.height / 2f * fluffFactor;
        //    float collisionPoint = 0f;
        //    if (Collision.CheckAABBvLineCollision(hitbox.Location.ToVector2(), hitbox.Size(), clonePosition_Start, clonePosition_End, width, ref collisionPoint)) {
        //        cloneInfo.TimeLeft = 0;

        //        Vector2 position = Vector2.Lerp(clonePosition_Start, clonePosition_End, 0.5f);
        //        SpawnCloneExplosion(position);
        //    }
        //});
    }

    private void SpawnCloneExplosion(Vector2 position, int playerIndex) {
        if (!Helper.IsClient()) {
            IEntitySource source = NPC.GetSource_FromAI();
            Vector2 velocity = Vector2.Zero;
            int type = ModContent.ProjectileType<EternalHorrorCloneExplosion>();
            int damage = IsInSecondPhase ? GetExplosionDamage_Phase2() : GetExplosionDamage_Phase1();
            float knockBack = IsInSecondPhase ? GetExplosionKnockback_Phase2() : GetExplosionKnockback_Phase1();
            Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockBack, owner: Main.myPlayer, ai1: playerIndex);
        }
    }

    private void SpawnPreparationDust_Shadow(float progress) {
        if (Main.dedServ) {
            return;
        }

        for (int i = 0; i < 1; i++) {
            if (Main.rand.NextChance(Ease.CubeOut(progress)) && Main.rand.NextBool()) {
                Color colorTint = Color.Lerp(MainRedColor_Dynamic, MainPurpleColor, 1f/*Main.rand.NextFloat()*/) * 0.5f;

                Vector2 position = NPC.Center
                    + Vector2.One.RotatedBy(NPC.rotation).RotatedByRandom(MathHelper.TwoPi) * new Vector2(NPC.width, NPC.height) * 0.5f * new Vector2(Main.rand.NextFloat(0.5f, 1f), Main.rand.NextFloat(0.5f, 1f));
                Vector2 velocity = NPC.velocity;
                position -= velocity;
                velocity *= 0.2f;
                velocity += Vector2.Normalize(NPC.Center - position) * Main.rand.NextFloat(1f, 2f);
                FadingParticle fadingParticle = ParticlePools.FadingParticlePool.RequestParticle();
                fadingParticle.SetBasicInfo(TextureAssets.Star[0], null, velocity, position);
                float num = 25f/* * Main.rand.NextFloat(0.5f, 1f)*/;
                fadingParticle.SetTypeInfo(num);
                fadingParticle.AccelerationPerFrame = velocity / num;
                fadingParticle.ColorTint = colorTint;
                fadingParticle.FadeInNormalizedTime = 0.5f;
                fadingParticle.FadeOutNormalizedTime = 0.5f;
                fadingParticle.Rotation = Main.rand.NextFloat() * ((float)Math.PI * 2f);
                fadingParticle.Scale = Vector2.One * (0.5f + 0.5f * Main.rand.NextFloat()) * 1.5f;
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
        }
    }

    private void SomeSecondPhaseShitCode() {
        if (IsInSecondPhase_Base) {
            EternalHorrorSummonHandler.BlinkOpacity = 1f - 0.5f * Ease.CubeIn(SecondPhaseOpacity);

            if (!EternalHorrorSummonHandler.EternalHorror_SecondPhaseStarted) {
                EternalHorrorSummonHandler.Blink(shouldBlinkOut: false);

                ActivateState<Phase2Transition>();

                EternalHorrorSummonHandler.EternalHorror_SecondPhaseStarted = true;
            }

            _secondPhaseOpacity = Helper.Approach(_secondPhaseOpacity, 1f, 0.025f);

            //if (_secondPhaseOpacity >= 1f) {
            //    EternalHorrorSummonHandler.ShouldBlinkOut = false;
            //}

            bool noRays = !_rayData.Any(rayInfo => rayInfo.Progress > 0f);
            if (noRays) {
                SpawnRays(startRaySpeed: 0.5f);
            }
        }
        else {
            EternalHorrorSummonHandler.BlinkOpacity = 1f;

            _secondPhaseOpacity = 0f;
        }

        float rayAlpha = IsInSecondPhase ? Ease.CubeOut(GetAllRayProgress()) : GetAllRayProgress();

        Vector3 lightColor = MainPurpleColor_Dynamic.ToVector3() * rayAlpha;
        Lighting.AddLight(NPC.Center, lightColor);

        //if (NPC.HasPlayerTarget)
        {
            //Player target = NPC.GetTargetPlayer();
            NPCAimedTarget targetData10 = NPC.GetTargetData();
            Vector2 targetPosition = _targetPosition;
            Vector2 targetVelocity = _targetVelocity;
            Vector2 targetCenter = targetPosition;
            Lighting.AddLight(targetCenter, lightColor);
        }

        _eyeVelocity = Vector2.Lerp(_eyeVelocity, Vector2.UnitY.RotatedBy(_eyeAngle) * 3.75f * _eyeEffectOpacity, 0.125f * 2f);

        if (_eyeDirectionChangeTime <= 0) {
            _eyeDirectionChangeTime = 10;

            _eyeAngle = MathHelper.TwoPi * Main.rand.NextFloat();
        }
        else {
            _eyeDirectionChangeTime--;
        }
    }

    private void PrepareCloneToExplode() {
        for (int i = 0; i < _cloneData.Length; i++) {
            ref CloneInfo cloneInfo = ref _cloneData[i];
            if (cloneInfo.Active) {
                if (!cloneInfo.ShouldFade) {
                    cloneInfo.ShouldFade = true;
                    //cloneInfo.ForceFade();

                    cloneInfo.ExplosionTime = CloneInfo.EXPLOSIONTIME;
                }
            }
        }
        //OnIterateActiveCloneData((ref cloneInfo) => {
        //    if (!cloneInfo.ShouldFade) {
        //        cloneInfo.ShouldFade = true;
        //        //cloneInfo.ForceFade();

        //        cloneInfo.ExplosionTime = CloneInfo.EXPLOSIONTIME;
        //    }
        //});
    }

    private void DestroyLaser() {
        foreach (Projectile projectile in Main.ActiveProjectiles) {
            if (projectile.type == ModContent.ProjectileType<EternalHorrorLaser_Holdout>() && projectile.ai[2] == NPC.whoAmI) {
                projectile.ai[1] = -1f;
            }
        }
    }
}
