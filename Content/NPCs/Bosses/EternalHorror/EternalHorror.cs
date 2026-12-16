using Consolaria.Common;
using Consolaria.Common.ModSystems;
using Consolaria.Content.NPCs.Bosses.Ocram;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.Events;
using Terraria.GameContent.UI.Elements;
using Terraria.GameContent.UI.States;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;

namespace Consolaria.Content.NPCs.Bosses.EternalHorror;

[AutoloadBossHead]
sealed partial class EternalHorror : ModNPC {
    public static string ETERNALHORROR_NORMALTHEME => "Assets/Music/Ocram";
    public static string ETERNALHORROR_BLOODMOONTHEME => "Assets/Music/EerieOcram";

    private ushort[] _customImmunityFrames;
    private float _hitDirection;

    private void InitializeCustomImmunityFrames() {
        _customImmunityFrames = new ushort[Main.player.Length];
    }

    private void UpdateCustomImmunityFrames() {
        for (int i = 0; i < _customImmunityFrames.Length; i++) {
            _customImmunityFrames[i] = (ushort)Helper.Approach(_customImmunityFrames[i], 0, 1);
        }
    }

    public override void OnHitByItem(Player player, Item item, NPC.HitInfo hit, int damageDone) {
        if (Init && player.whoAmI >= 0) {
            if (_customImmunityFrames[player.whoAmI] <= 0) {
                _customImmunityFrames[player.whoAmI] = IMMUNETIMEINTICKS(item.DamageType);
            }
        }
    }

    public override void OnHitByProjectile(Projectile projectile, NPC.HitInfo hit, int damageDone) {
        if (Init && projectile.owner >= 0) {
            if (_customImmunityFrames[projectile.owner] <= 0) {
                _customImmunityFrames[projectile.owner] = IMMUNETIMEINTICKS(projectile.DamageType);
            }
        }
    }

    public override bool? CanBeHitByProjectile(Projectile projectile) {
        if (Init && projectile.owner >= 0) {
            if (_customImmunityFrames[projectile.owner] <= 0) {
                return base.CanBeHitByProjectile(projectile);
            }
        }

        return false;
    }

    public override bool? CanBeHitByItem(Player player, Item item) {
        if (Init && player.whoAmI >= 0) {
            if (_customImmunityFrames[player.whoAmI] <= 0) {
                return base.CanBeHitByItem(player, item);
            }
        }

        return false;
    }

    public override bool CanHitPlayer(Player target, ref int cooldownSlot) {
        cooldownSlot = ImmunityCooldownID.Bosses;

        if (!Init) {
            return false;
        }

        if (NPC.dontTakeDamage) {
            return false;
        }

        if (!EternalHorrorSummonHandler.EternalHorrorSummonEnded || Dead) {
            return false;
        }

        return base.CanHitPlayer(target, ref cooldownSlot);
    }

    public override bool CanHitNPC(NPC target) {
        if (!Init) {
            return false;
        }

        if (NPC.dontTakeDamage) {
            return false;
        }

        if (!EternalHorrorSummonHandler.EternalHorrorSummonEnded || Dead) {
            return false;
        }

        return base.CanHitNPC(target);
    }

    public static ushort SelfType => (ushort)ModContent.NPCType<EternalHorror>();

    public EternalHorror Self => NPC.As<EternalHorror>();

    public static bool CanEternalHorrorExistInAWorld => (Main.getGoodWorld/* && Main.remixWorld*/) || ModContent.GetInstance<ConsolariaConfig>().Ocram;

    public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position) {
        scale = 1.5f;

        return base.DrawHealthBar(hbPosition, ref scale, ref position);
    }

    public override void Load() {
        Load_BackgroundHooks();

        if (!Main.dedServ) {
            Load_Textures();
        }

        Load_ApplyShaderEffects();

        Load_BlinkingDrawing();

        On_NPC.OnGameEventClearedForTheFirstTime += On_NPC_OnGameEventClearedForTheFirstTime;

        //On_NPC.IsNPCValidForBestiaryKillCredit += On_NPC_IsNPCValidForBestiaryKillCredit;

        On_NPC.IsDamageDodgeable += On_NPC_IsDamageDodgeable;
        On_Projectile.IsDamageDodgable += On_Projectile_IsDamageDodgable;

        On_UIBestiaryTest.FilterEntries += On_UIBestiaryTest_FilterEntries;
        On_BestiaryDatabase.GetBestiaryEntriesByMod += On_BestiaryDatabase_GetBestiaryEntriesByMod;
    }

    private void On_UIBestiaryTest_FilterEntries(On_UIBestiaryTest.orig_FilterEntries orig, UIBestiaryTest self) {
        orig(self);

        var field = typeof(UIBestiaryTest).GetField("_workingSetEntries", BindingFlags.NonPublic | BindingFlags.Instance);

        Func<BestiaryEntry, bool> flag = (e) => true;

        if (!EternalHorror.CanEternalHorrorExistInAWorld) {
            flag = (e) => !e.Info.Contains(EternalHorror.FlavorTextElement) && !e.Info.Contains(EternalServant.FlavorTextElement);
        }
        else {
            flag = (e) => !e.Info.Contains(Ocram.Ocram.FlavorTextElement) && !e.Info.Contains(Ocram.ServantofOcram.FlavorTextElement);
        }

        (field.GetValue(self) as List<BestiaryEntry>).RemoveAll(e => !flag(e));
    }

    private void On_UIBestiaryTest_ctor(On_UIBestiaryTest.orig_ctor orig, UIBestiaryTest self, BestiaryDatabase database) {
        orig(self, database);
    }

    private List<BestiaryEntry> On_BestiaryDatabase_GetBestiaryEntriesByMod(On_BestiaryDatabase.orig_GetBestiaryEntriesByMod orig, BestiaryDatabase self, Mod mod) {
        if (mod == Consolaria.Instance) {
            //var field = typeof(BestiaryDatabase).GetField("_byMod", BindingFlags.NonPublic | BindingFlags.Instance);

            //(field.GetValue(self) as Dictionary<Mod, List<BestiaryEntry>>).TryGetValue(mod, out var value);

            var result = orig(self, mod);
            if (result != null) {
                Func<BestiaryEntry, bool> flag = (e) => true;

                if (!EternalHorror.CanEternalHorrorExistInAWorld) {
                    flag = (e) => !e.Info.Contains(EternalHorror.FlavorTextElement) && !e.Info.Contains(EternalServant.FlavorTextElement);
                }
                else {
                    flag = (e) => !e.Info.Contains(Ocram.Ocram.FlavorTextElement) && !e.Info.Contains(Ocram.ServantofOcram.FlavorTextElement);
                }

                List<BestiaryEntry> result2 = [.. result.Where(e => flag(e))];

                return result2;
            }
        }

        return orig(self, mod);
    }

    //private float On_BestiaryDatabase_GetCompletedPercentByMod(On_BestiaryDatabase.orig_GetCompletedPercentByMod orig, BestiaryDatabase self, Mod mod) {
    //    if (mod == Consolaria.Instance) {
    //        var field = typeof(BestiaryDatabase).GetField("\r\n", BindingFlags.NonPublic | BindingFlags.Instance);

    //        if ((field.GetValue(self) as Dictionary<Mod, List<BestiaryEntry>>).TryGetValue(mod, out var value)) {
    //            Func<BestiaryEntry, bool> flag = (e) => true;

    //            if (!EternalHorror.CanEternalHorrorExistInAWorld) {
    //                flag = (e) => !e.Info.Contains(EternalHorror.FlavorTextElement) && !e.Info.Contains(EternalServant.FlavorTextElement);
    //            }
    //            else {
    //                flag = (e) => !e.Info.Contains(Ocram.Ocram.FlavorTextElement) && !e.Info.Contains(Ocram.ServantofOcram.FlavorTextElement);
    //            }

    //            flag = (e) => false;

    //            return (float)value.Count((BestiaryEntry e) => flag(e) && e.UIInfoProvider.GetEntryUICollectionInfo().UnlockState > BestiaryEntryUnlockState.NotKnownAtAll_0) / (float)value.Count;
    //        }
    //    }

    //    float result = orig(self, mod);
    //    return result;
    //}

    private bool On_Projectile_IsDamageDodgable(On_Projectile.orig_IsDamageDodgable orig, Projectile self) {
        bool result = orig(self);

        int[] types = [ModContent.ProjectileType<EternalHorrorLaser>(),
                       ModContent.ProjectileType<EternalHorrorLaser_Big>(),
                       ModContent.ProjectileType<EternalHorrorScythe>(),
                       ModContent.ProjectileType<EternalHorrorCloneExplosion>(),
                       ModContent.ProjectileType<EternalHorrorCloneExplosionSkull>()];

        if (types.Contains(self.type)) {
            result = false;
        }

        return result;
    }

    private bool On_NPC_IsDamageDodgeable(On_NPC.orig_IsDamageDodgeable orig, NPC self) {
        bool result = orig(self);

        int[] types = [ModContent.NPCType<EternalHorror>(),
                       ModContent.NPCType<EternalServant>()];

        if (types.Contains(self.type)) {
            result = false;
        }

        return result;
    }

    //private bool On_NPC_IsNPCValidForBestiaryKillCredit(On_NPC.orig_IsNPCValidForBestiaryKillCredit orig, NPC self) {
    //    bool result = orig(self);

    //    if (self.type == SelfType && !EternalHorror.CanEternalHorrorExistInAWorld) {
    //        return false;
    //    }

    //    return result;
    //}

    private void On_NPC_OnGameEventClearedForTheFirstTime(On_NPC.orig_OnGameEventClearedForTheFirstTime orig, int gameEventId) {
        if (gameEventId == 10 && EternalHorror.CanEternalHorrorExistInAWorld) {
            LanternNight.NextNightIsLanternNight = true;

            return;
        }
        orig(gameEventId);
    }

    public override void Unload() {
        Unload_Caches();
    }

    private partial void Unload_Caches();

    private partial void Load_BackgroundHooks();

    private partial void Load_Textures();

    private partial void Load_ApplyShaderEffects();

    private partial void Load_BlinkingDrawing();

    public override void SetStaticDefaults() {
        NPC.SetMaxFrames(count: 6);
        NPC.SetTrail(trailingMode: 7, length: 10);

        SetMiscellaneousProperties();

        SetDebuffImmuneData();

        SetBestiaryInfo();

        BestiaryText = this.GetLocalization("Bestiary");
    }

    private partial void SetBestiaryInfo();

    private void SetMiscellaneousProperties() {
        NPCID.Sets.MPAllowedEnemies[Type] = true;
        NPCID.Sets.MustAlwaysDraw[Type] = true;
        NPCID.Sets.NoMultiplayerSmoothingByType[Type] = true;
        NPCID.Sets.CanHitPastShimmer[Type] = true;
        NPCID.Sets.ReflectStarShotsInForTheWorthy[Type] = true;

        NPCID.Sets.NeedsExpertScaling[Type] = true;

        NPCID.Sets.BossBestiaryPriority.Add(Type);
    }

    private void SetDebuffImmuneData() {
        NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
        NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Poisoned] = true;
        NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.ShadowFlame] = true;
        NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Shimmer] = true;
    }

    public override void SetDefaults() {
        NPC.ShowNameOnHover = false;

        NPC.SetHitboxSizeValues(width: (int)(314 * 0.75f), height: (int)(314 * 0.75f));

        NPC.SetDefaultsToEnemy(lifeMax: HP,
                               damage: DAMAGE_BODY, 
                               defense: DEFENSE, 
                               spawnSlots: 40f
                               , boss: true);

        NPC.SetHitSounds(hitSound: HitSound(),
                         deathSound: DeathSound());

        NPC.SetMiscellaneousProperties(dropCoins: 1000000f * 2f,
                                       lavaImmune: true);

        NPC.SpawnWithHigherTime(timeMult: 30);

        //SetMusic();

        NPC.BossBar = ModContent.GetInstance<EternalHorrorBossBar>();

        NPC.netAlways = true;

        //if (!EternalHorrorSummonHandler.EternalHorrorSummonEnded && !EternalHorrorSummonHandler.EternalHorrorShouldBeSummoned) {
        //    NPC.boss = false;
        //}
        NPC.boss = true;

        NPC.rarity = 5;
    }

    //private void SetMusic() {
    //    Music = MusicLoader.GetMusicSlot(Mod, ETERNALHORROR_NORMALTHEME);
    //}

    public override void BossLoot(ref int potionType) {
        potionType = ItemID.SuperHealingPotion;
    }

    public override void OnKill() {
        foreach (NPC npc in Main.ActiveNPCs) {
            if (npc.type == ModContent.NPCType<EternalServant>()) {
                npc.life = 0;
                npc.HitEffect(0, 1337.0);
                npc.checkDead();
            }
        }

        bool credits = false;
        if (!DownedBossSystem.downedEternalHorror)
        {
            credits = true;

            ConsolariaCreditsSky.TryStartingCreditsRoll();
            //CreditsRollEvent.TryStartingCreditsRoll();
        }
        NPC.SetEventFlagCleared(ref DownedBossSystem.downedEternalHorror, -1);

        //if (Main.netMode != 1) {
        //    NPC npcToRegister = NPC;
        //    Main.BestiaryTracker.Kills.RegisterKill(npcToRegister);

        //    int npc = NPC.NewNPC(NPC.GetSource_FromThis(), (int)NPC.Center.X, (int)NPC.Center.Y, ModContent.NPCType<Ocram.Ocram>());
        //    npcToRegister = Main.npc[npc];
        //    Main.BestiaryTracker.Kills.RegisterKill(npcToRegister);
        //    npcToRegister.KillNPC();
        //}

        //if (!credits) {
        //    LanternNight.NextNightIsLanternNight = true;
        //}
    }

    public override void OnHitNPC(NPC target, NPC.HitInfo hit) {
        
    }

    public override void HitEffect(NPC.HitInfo hit) {
        float hitDirection = hit.HitDirection;

        _hitDirection = hitDirection;

        int lifeMax = NPC.lifeMax;
        float dmg = hit.Damage;
        if (NPC.life > 0) {
            for (int num163 = 0; (double)num163 < dmg / (double)lifeMax * 100.0; num163++) {
                if (Main.rand.NextBool()) {
                    continue;
                }

                int dust2 = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.CorruptTorch, hitDirection, -1f);
                Main.dust[dust2].position = NPC.Center + Main.rand.NextVector2Circular(NPC.width, NPC.height) / 3f;
                Main.dust[dust2].noLightEmittence = true;
                if (Main.rand.Next(2) == 0) {
                    Dust dust43 = Main.dust[Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Shadowflame)];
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
            //for (int k = 0; k < 30; k++)
            //    Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.SeaSnail, 2.5f * hit.HitDirection, -2.5f, 0, default, 0.7f);
        }
    }
}
