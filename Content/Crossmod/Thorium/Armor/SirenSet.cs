using Consolaria.Content.Crossmod.Thorium.Projectiles;
using Consolaria.Content.NPCs.Bosses.EternalHorror;
using Microsoft.Xna.Framework;

using System;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Utilities;

namespace Consolaria.Content.Crossmod.Thorium.Armor;

[AutoloadEquip(EquipType.Head)]
public sealed class SirenHelmet : ThoriumItem_BardBase {
    public override Color? GetAlpha(Color lightColor) {
        return EternalHorror.CanEternalHorrorExistInAWorld ? Color.Lerp(Item.GetDefaultAlpha(lightColor), new Color(255, 255, 255, 200), 0.5f) : base.GetAlpha(lightColor);
    }

    public static LocalizedText SetBonusText {
        get; private set;
    }

    public override void SetStaticDefaults() {
        Item.ResearchUnlockCount = 1;
        ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<OldSirenHelmet>();

        SetBonusText = this.GetLocalization("SetBonus");
    }

    public override void Load() {
        On_PlayerDrawLayers.DrawPlayer_13_Leggings += On_PlayerDrawLayers_DrawPlayer_13_Leggings;
        On_Player.UpdateArmorLights += On_Player_UpdateArmorLights;
        On_PlayerDrawSet.BoringSetup_End += On_PlayerDrawSet_BoringSetup_End;
    }

    private void On_PlayerDrawSet_BoringSetup_End(On_PlayerDrawSet.orig_BoringSetup_End orig, ref PlayerDrawSet self) {
        int num4 = 3;

        if (EternalHorror.CanEternalHorrorExistInAWorld) {
            if (self.drawPlayer.head == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(SirenHelmet), EquipType.Head) ||
                self.drawPlayer.head == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(OldSirenHelmet), EquipType.Head)) {
                byte b10 = (byte)(62.5f * (float)(1 + num4));
                self.colorArmorHead = self.drawPlayer.GetImmuneAlphaPure(new Color(b10, b10, b10, 255), self.shadow);
            }

            if (self.drawPlayer.body == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(SirenChestplate), EquipType.Body) ||
                self.drawPlayer.body == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(OldSirenChestplate), EquipType.Body)) {
                byte b10 = (byte)(62.5f * (float)(1 + num4));
                self.colorArmorBody = self.drawPlayer.GetImmuneAlphaPure(new Color(b10, b10, b10, 255), self.shadow);
            }

            if (self.drawPlayer.legs == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(SirenLegs), EquipType.Legs) ||
                self.drawPlayer.body == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(OldSirenLegs), EquipType.Legs)) {
                byte b10 = (byte)(62.5f * (float)(1 + num4));
                self.colorArmorLegs = self.drawPlayer.GetImmuneAlphaPure(new Color(b10, b10, b10, 255), self.shadow);
            }
        }

        orig(ref self);
    }

    private void On_Player_UpdateArmorLights(On_Player.orig_UpdateArmorLights orig, Player self) {
        orig(self);

        if (self.vortexStealthActive)
            return;

        if (!EternalHorror.CanEternalHorrorExistInAWorld) {
            return;
        }

        Vector3 color = new Color(76, 159, 220).ToVector3() * MathHelper.Lerp(0.333f, 0.5f, 0.5f * 0.625f);
        float num = 0f;
        float num2 = 0f;
        float num3 = 0f;
        if (self.head == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(SirenHelmet), EquipType.Head) ||
            self.head == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(OldSirenHelmet), EquipType.Head)) {
            num = color.X;
            num2 = color.Y;
            num3 = color.Z;
        }

        float num4 = 0f;
        float num5 = 0f;
        float num6 = 0f;
        if (self.body == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(SirenChestplate), EquipType.Body) ||
            self.body == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(OldSirenChestplate), EquipType.Body)) {
            num4 = color.X;
            num5 = color.Y;
            num6 = color.Z;
        }

        float num7 = 0f;
        float num8 = 0f;
        float num9 = 0f;
        if (self.legs == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(SirenLegs), EquipType.Legs) ||
            self.body == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(OldSirenLegs), EquipType.Legs)) {
            num7 = color.X;
            num8 = color.Y;
            num9 = color.Z;
        }

        if (num != 0f || num2 != 0f || num3 != 0f) {
            float num10 = 1f;
            if (num == num4 && num2 == num5 && num3 == num6)
                num10 += 0.5f;

            if (num == num7 && num2 == num8 && num3 == num9)
                num10 += 0.5f;

            Vector2 spinningpoint = new Vector2(self.width / 2 + 8 * self.direction, 2f);
            if (self.fullRotation != 0f)
                spinningpoint = spinningpoint.RotatedBy(self.fullRotation, self.fullRotationOrigin);

            int i = (int)(self.position.X + spinningpoint.X) / 16;
            int j = (int)(self.position.Y + spinningpoint.Y) / 16;
            Lighting.AddLight(i, j, num * num10, num2 * num10, num3 * num10);
        }

        if (num4 != 0f || num5 != 0f || num6 != 0f) {
            float num11 = 1f;
            if (num4 == num && num5 == num2 && num6 == num3)
                num11 += 0.5f;

            if (num4 == num7 && num5 == num8 && num6 == num9)
                num11 += 0.5f;

            Vector2 spinningpoint2 = new Vector2(self.width / 2 + 8, self.height / 2);
            if (self.fullRotation != 0f)
                spinningpoint2 = spinningpoint2.RotatedBy(self.fullRotation, self.fullRotationOrigin);

            int i2 = (int)(self.position.X + spinningpoint2.X) / 16;
            int j2 = (int)(self.position.Y + spinningpoint2.Y) / 16;
            Lighting.AddLight(i2, j2, num4 * num11, num5 * num11, num6 * num11);
        }

        if (num7 != 0f || num8 != 0f || num9 != 0f) {
            float num12 = 1f;
            if (num7 == num4 && num8 == num5 && num9 == num6)
                num12 += 0.5f;

            if (num7 == num && num8 == num2 && num9 == num3)
                num12 += 0.5f;

            Vector2 spinningpoint3 = new Vector2(self.width / 2 + 8 * self.direction, (float)self.height * 0.75f);
            if (self.fullRotation != 0f)
                spinningpoint3 = spinningpoint3.RotatedBy(self.fullRotation, self.fullRotationOrigin);

            int i3 = (int)(self.position.X + spinningpoint3.X) / 16;
            int j3 = (int)(self.position.Y + spinningpoint3.Y) / 16;
            Lighting.AddLight(i3, j3, num7 * num12, num8 * num12, num9 * num12);
        }
    }

    private void On_PlayerDrawLayers_DrawPlayer_13_Leggings(On_PlayerDrawLayers.orig_DrawPlayer_13_Leggings orig, ref PlayerDrawSet drawinfo) {
        Player player = drawinfo.drawPlayer;
        bool wearingSirenLegs = player.legs == EquipLoader.GetEquipSlot(Mod, nameof(SirenLegs), EquipType.Legs);

        Vector2 previousPosition = drawinfo.Position;
        if (wearingSirenLegs) {
            drawinfo.Position.X -= 6f * player.direction;
        }

        orig(ref drawinfo);

        if (wearingSirenLegs) {
            drawinfo.Position = previousPosition;
        }
    }

    public override void SetBardDefaults() {
        Item.SetSizeValues(30, 28);

        Item.SetShopValues(ItemRarityColor.Lime7, Item.sellPrice(gold: 5));

        int defense = 18;
        Item.defense = defense;

        if (EternalHorror.CanEternalHorrorExistInAWorld) {
            Item.rare = ItemRarityID.Red;

            Item.defense = 27;
        }
    }

    public override void BardModifyTooltips(List<TooltipLine> tooltips) {
        Helper.ReplaceWithLegendaryOcramTooltip<SirenHelmet>(tooltips);
    }

    public override void UpdateEquip(Player player) {
        if (EternalHorror.CanEternalHorrorExistInAWorld) {
            ApplyEquipEffects_Legendary(player);
        }
        else {
            ApplyEquipEffects(player);
        }

        Helper.ReplaceWithLegendaryOcramVariant<SirenHelmet>(Item);
    }

    public override void UpdateVanity(Player player) {
        Helper.ReplaceWithLegendaryOcramVariant<SirenHelmet>(Item);
    }

    public override void UpdateInventory(Player player) {
        Helper.ReplaceWithLegendaryOcramVariant<SirenHelmet>(Item);
    }

    public static void ApplyEquipEffects(Player player) {
        player.GetAttackSpeed(ThoriumDamageBase<BardDamage>.Instance) += 0.08f;
        player.GetCritChance(ThoriumDamageBase<BardDamage>.Instance) += 4;
        player.GetThoriumPlayer().inspirationRegenBonus += 0.2f;
    }

    public static void ApplyEquipEffects_Legendary(Player player) {
        player.GetAttackSpeed(ThoriumDamageBase<BardDamage>.Instance) += 0.12f;
        player.GetCritChance(ThoriumDamageBase<BardDamage>.Instance) += 6;
        player.GetThoriumPlayer().inspirationRegenBonus += 0.3f;
    }

    public override bool IsArmorSet(Item head, Item body, Item legs)
        => (body.type == ModContent.ItemType<SirenChestplate>() || body.type == ModContent.ItemType<OldSirenChestplate>())
        && (legs.type == ModContent.ItemType<SirenLegs>() || legs.type == ModContent.ItemType<OldSirenLegs>());

    public override void UpdateArmorSet(Player player) {
        ApplySirenSetBonus(player);
    }

    public void ApplySirenSetBonus(Player player) {
        player.setBonus = SetBonusText.ToString();

        player.GetModPlayer<ThoriumPlayer_Consolaria>().IsSirenSetBonusActive = true;

        ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
        //thoriumPlayer.setCyberPunk = true;
        ApplyEmpowerments(player);
        Player player2 = player;
        if (Main.netMode == 1) {
            player2 = Main.LocalPlayer;
        }

        ThoriumPlayer thoriumPlayer2 = player2.GetThoriumPlayer();
        foreach (Projectile projectile in Main.ActiveProjectiles) {
            if (projectile.type != ModContent.ProjectileType<SirenSeaCreature>()) {
                continue;
            }
            if (projectile.Opacity < 1f) {
                continue;
            }
            switch ((SirenSeaCreature.SeaCreatureType)projectile.ai[2]) {
                case SirenSeaCreature.SeaCreatureType.Red:
                    SetFade(thoriumPlayer2.GetEmpTimer<Damage>());
                    break;
                case SirenSeaCreature.SeaCreatureType.Orange:
                    SetFade(thoriumPlayer2.GetEmpTimer<AttackSpeed>());
                    break;
                case SirenSeaCreature.SeaCreatureType.Yellow:
                    SetFade(thoriumPlayer2.GetEmpTimer<CriticalStrikeChance>());
                    break;
                case SirenSeaCreature.SeaCreatureType.Green:
                    SetFade(thoriumPlayer2.GetEmpTimer<MovementSpeed>());
                    break;
                case SirenSeaCreature.SeaCreatureType.Blue:
                    SetFade(thoriumPlayer2.GetEmpTimer<DamageReduction>());
                    break;
                case SirenSeaCreature.SeaCreatureType.Purple:
                    SetFade(thoriumPlayer2.GetEmpTimer<ResourceRegen>());
                    break;
            }
        }
    }

    private static void SetFade(EmpowermentTimer timer) {
        //if (timer.level >= 2) {
        //    timer.fade = false;
        //}
    }

    public override void ModifyEmpowermentPool(Player player, Player target, EmpowermentPool empPool) {
        byte level = Convert.ToByte(EternalHorror.CanEternalHorrorExistInAWorld ? 2 : 1);
        foreach (Projectile projectile in Main.ActiveProjectiles) {
            if (projectile.type != ModContent.ProjectileType<SirenSeaCreature>()) {
                continue;
            }
            if (projectile.Opacity < 1f) {
                continue;
            }
            switch ((SirenSeaCreature.SeaCreatureType)projectile.ai[2]) {
                case SirenSeaCreature.SeaCreatureType.Red:
                    empPool.Add<Damage>(level);
                    break;
                case SirenSeaCreature.SeaCreatureType.Orange:
                    empPool.Add<AttackSpeed>(level);
                    break;
                case SirenSeaCreature.SeaCreatureType.Yellow:
                    empPool.Add<CriticalStrikeChance>(level);
                    break;
                case SirenSeaCreature.SeaCreatureType.Green:
                    empPool.Add<MovementSpeed>(level);
                    break;
                case SirenSeaCreature.SeaCreatureType.Blue:
                    empPool.Add<DamageReduction>(level);
                    break;
                case SirenSeaCreature.SeaCreatureType.Purple:
                    empPool.Add<ResourceRegen>(level);
                    break;
            }
        }
    }

    public override void ModifyEmpowerment(ThoriumPlayer player, ThoriumPlayer target, byte type, ref byte level, ref short duration) {
        level = Convert.ToByte(EternalHorror.CanEternalHorrorExistInAWorld ? 3 : 2);
        duration = (short)(EternalHorror.CanEternalHorrorExistInAWorld ? 600 : 300);
    }

    public override void ArmorSetShadows(Player player) {
        if (EternalHorror.CanEternalHorrorExistInAWorld) {
            player.armorEffectDrawShadowLokis = true;
            player.armorEffectDrawOutlines = true;
        }
        else {
            player.armorEffectDrawOutlines = true;
        }
    }
}

[AutoloadEquip(EquipType.Body)]
public sealed class SirenChestplate : ThoriumItem_BardBase {
    public override Color? GetAlpha(Color lightColor) {
        return EternalHorror.CanEternalHorrorExistInAWorld ? Color.Lerp(Item.GetDefaultAlpha(lightColor), new Color(255, 255, 255, 200), 0.5f) : base.GetAlpha(lightColor);
    }

    public override void SetStaticDefaults() {
        Item.ResearchUnlockCount = 1;
        ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<OldSirenChestplate>();
    }

    public override void SetBardDefaults() {
        Item.SetSizeValues(34, 22);

        Item.SetShopValues(ItemRarityColor.Lime7, Item.sellPrice(gold: 6, silver: 40));

        int defense = 20;
        Item.defense = defense;

        if (EternalHorror.CanEternalHorrorExistInAWorld) {
            Item.rare = ItemRarityID.Red;

            Item.defense = 30;
        }
    }

    public override void BardModifyTooltips(List<TooltipLine> tooltips) {
        Helper.ReplaceWithLegendaryOcramTooltip<SirenChestplate>(tooltips);
    }

    public override void UpdateEquip(Player player) {
        if (EternalHorror.CanEternalHorrorExistInAWorld) {
            ApplyEquipEffects_Legendary(player);
        }
        else {
            ApplyEquipEffects(player);
        }

        Helper.ReplaceWithLegendaryOcramVariant<SirenChestplate>(Item);
    }

    public override void UpdateVanity(Player player) {
        Helper.ReplaceWithLegendaryOcramVariant<SirenChestplate>(Item);
    }

    public override void UpdateInventory(Player player) {
        Helper.ReplaceWithLegendaryOcramVariant<SirenChestplate>(Item);
    }

    public static void ApplyEquipEffects(Player player) {
        player.GetDamage(ThoriumDamageBase<BardDamage>.Instance) += 0.1f;
        player.GetThoriumPlayer().bardResourceDropBoost += 0.1f;
        player.GetThoriumPlayer().bardBuffDuration += 360;
    }

    public static void ApplyEquipEffects_Legendary(Player player) {
        player.GetDamage(ThoriumDamageBase<BardDamage>.Instance) += 0.15f;
        player.GetThoriumPlayer().bardResourceDropBoost += 0.15f;
        player.GetThoriumPlayer().bardBuffDuration += 540;
    }
}

[AutoloadEquip(EquipType.Legs)]
public sealed class SirenLegs : ThoriumItem_BardBase {
    public override Color? GetAlpha(Color lightColor) {
        return EternalHorror.CanEternalHorrorExistInAWorld ? Color.Lerp(Item.GetDefaultAlpha(lightColor), new Color(255, 255, 255, 200), 0.5f) : base.GetAlpha(lightColor);
    }

    public override void SetStaticDefaults() {
        Item.ResearchUnlockCount = 1;
        ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<OldSirenLegs>();

        ArmorIDs.Legs.Sets.OverridesLegs[Item.legSlot] = true;
    }

    public override void SetBardDefaults() {
        Item.SetSizeValues(30, 18);

        Item.SetShopValues(ItemRarityColor.Lime7, Item.sellPrice(gold: 4));

        int defense = 18;
        Item.defense = defense;

        if (EternalHorror.CanEternalHorrorExistInAWorld) {
            Item.rare = ItemRarityID.Red;

            Item.defense = 27;
        }
    }

    public override void BardModifyTooltips(List<TooltipLine> tooltips) {
        Helper.ReplaceWithLegendaryOcramTooltip<SirenLegs>(tooltips);
    }

    public override void UpdateEquip(Player player) {
        if (EternalHorror.CanEternalHorrorExistInAWorld) {
            ApplyEquipEffects_Legendary(player);
        }
        else {
            ApplyEquipEffects(player);
        }

        Helper.ReplaceWithLegendaryOcramVariant<SirenLegs>(Item);
    }

    public override void UpdateVanity(Player player) {
        Helper.ReplaceWithLegendaryOcramVariant<SirenLegs>(Item);
    }

    public override void UpdateInventory(Player player) {
        Helper.ReplaceWithLegendaryOcramVariant<SirenLegs>(Item);
    }

    public static void ApplyEquipEffects_Legendary(Player player) {
        player.GetDamage(ThoriumDamageBase<BardDamage>.Instance) += 0.15f;
        player.GetCritChance(ThoriumDamageBase<BardDamage>.Instance) += 9;
        player.moveSpeed += 0.23f;
    }

    public static void ApplyEquipEffects(Player player) {
        player.GetDamage(ThoriumDamageBase<BardDamage>.Instance) += 0.1f;
        player.GetCritChance(ThoriumDamageBase<BardDamage>.Instance) += 6;
        player.moveSpeed += 0.15f;
    }
}

