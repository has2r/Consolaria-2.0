using Consolaria.Content.NPCs.Bosses.EternalHorror;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

using ThoriumMod.Utilities;

namespace Consolaria.Content.Crossmod.Thorium.Armor;

[AutoloadEquip(EquipType.Head)]
public sealed class ViperHelmet : ThoriumItem_ThrowerBase {
    public override Color? GetAlpha(Color lightColor) {
        return EternalHorror.CanEternalHorrorExistInAWorld ? Color.Lerp(Item.GetDefaultAlpha(lightColor), new Color(255, 255, 255, 200), 0.5f) : base.GetAlpha(lightColor);
    }

    public static LocalizedText SetBonusText {
        get; private set;
    }

    public override void SetStaticDefaults() {
        Item.ResearchUnlockCount = 1;
        ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<OldViperHelmet>();

        SetBonusText = this.GetLocalization("SetBonus");
    }

    public override void SetThrowerDefaults() {
        Item.SetSizeValues(32, 28);

        Item.SetShopValues(ItemRarityColor.Lime7, Item.sellPrice(gold: 5));

        int defense = 15;
        Item.defense = defense;

        if (EternalHorror.CanEternalHorrorExistInAWorld) {
            Item.rare = ItemRarityID.Red;

            Item.defense = 23;
        }
    }

    public override void ModifyTooltips(List<TooltipLine> tooltips) {
        Helper.ReplaceWithLegendaryOcramTooltip<ViperHelmet>(tooltips);
    }

    public override void UpdateEquip(Player player) {
        if (EternalHorror.CanEternalHorrorExistInAWorld) {
            ApplyEquipEffects_Legendary(player);
        }
        else {
            ApplyEquipEffects(player);
        }

        Helper.ReplaceWithLegendaryOcramVariant<ViperHelmet>(Item);
    }

    public override void UpdateVanity(Player player) {
        Helper.ReplaceWithLegendaryOcramVariant<ViperHelmet>(Item);
    }

    public override void UpdateInventory(Player player) {
        Helper.ReplaceWithLegendaryOcramVariant<ViperHelmet>(Item);
    }

    public static void ApplyEquipEffects(Player player) {
        player.GetDamage(DamageClass.Throwing) += 0.2f;
        player.GetThoriumPlayer().techPointsMax += 2;
        player.ThrownCost33 = true;
    }

    public static void ApplyEquipEffects_Legendary(Player player) {
        player.GetDamage(DamageClass.Throwing) += 0.3f;
        player.GetThoriumPlayer().techPointsMax += 4;
        player.ThrownCost50 = true;
    }

    public override bool IsArmorSet(Item head, Item body, Item legs)
        => (body.type == ModContent.ItemType<ViperChestplate>() || body.type == ModContent.ItemType<OldViperChestplate>())
        && (legs.type == ModContent.ItemType<ViperLegs>() || legs.type == ModContent.ItemType<OldViperLegs>());

    public override void UpdateArmorSet(Player player) {
        player.setBonus = SetBonusText.WithFormatArgs(EternalHorror.CanEternalHorrorExistInAWorld ? 33 : 10).ToString();

        player.GetModPlayer<ThoriumPlayer_Consolaria>().IsViperSetBonusActive = true;
    }

    public override void ArmorSetShadows(Player player) {
        if (EternalHorror.CanEternalHorrorExistInAWorld) {
            player.armorEffectDrawShadow = true;
            player.armorEffectDrawOutlinesForbidden = true;
        }
        else {
            player.armorEffectDrawOutlinesForbidden = true;
        }
    }

    public override void Load() {
        On_Player.UpdateArmorLights += On_Player_UpdateArmorLights;
        On_PlayerDrawSet.BoringSetup_End += On_PlayerDrawSet_BoringSetup_End;
    }

    private void On_PlayerDrawSet_BoringSetup_End(On_PlayerDrawSet.orig_BoringSetup_End orig, ref PlayerDrawSet self) {
        int num4 = 3;

        if (EternalHorror.CanEternalHorrorExistInAWorld) {
            if (self.drawPlayer.head == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(ViperHelmet), EquipType.Head) ||
                self.drawPlayer.head == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(OldViperHelmet), EquipType.Head)) {
                byte b10 = (byte)(62.5f * (float)(1 + num4));
                self.colorArmorHead = self.drawPlayer.GetImmuneAlphaPure(new Color(b10, b10, b10, 255), self.shadow);
            }

            if (self.drawPlayer.body == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(ViperChestplate), EquipType.Body) ||
                self.drawPlayer.body == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(OldViperChestplate), EquipType.Body)) {
                byte b10 = (byte)(62.5f * (float)(1 + num4));
                self.colorArmorBody = self.drawPlayer.GetImmuneAlphaPure(new Color(b10, b10, b10, 255), self.shadow);
            }

            if (self.drawPlayer.legs == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(ViperLegs), EquipType.Legs) ||
                self.drawPlayer.body == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(OldViperLegs), EquipType.Legs)) {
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

        Vector3 color = new Color(144, 234, 51).ToVector3() * MathHelper.Lerp(0.333f, 0.5f, 0.5f * 0.625f);
        float num = 0f;
        float num2 = 0f;
        float num3 = 0f;
        if (self.head == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(ViperHelmet), EquipType.Head) ||
            self.head == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(OldViperHelmet), EquipType.Head)) {
            num = color.X;
            num2 = color.Y;
            num3 = color.Z;
        }

        float num4 = 0f;
        float num5 = 0f;
        float num6 = 0f;
        if (self.body == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(ViperChestplate), EquipType.Body) ||
            self.body == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(OldViperChestplate), EquipType.Body)) {
            num4 = color.X;
            num5 = color.Y;
            num6 = color.Z;
        }

        float num7 = 0f;
        float num8 = 0f;
        float num9 = 0f;
        if (self.legs == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(ViperLegs), EquipType.Legs) ||
            self.body == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(OldViperLegs), EquipType.Legs)) {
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
}

[AutoloadEquip(EquipType.Body)]
public sealed class ViperChestplate : ThoriumItem_ThrowerBase {
    public override Color? GetAlpha(Color lightColor) {
        return EternalHorror.CanEternalHorrorExistInAWorld ? Color.Lerp(Item.GetDefaultAlpha(lightColor), new Color(255, 255, 255, 200), 0.5f) : base.GetAlpha(lightColor);
    }

    public override void SetStaticDefaults() {
        Item.ResearchUnlockCount = 1;
        ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<OldViperChestplate>();
    }

    public override void SetThrowerDefaults() {
        Item.SetSizeValues(38, 24);

        Item.SetShopValues(ItemRarityColor.Lime7, Item.sellPrice(gold: 6, silver: 40));

        int defense = 22;
        Item.defense = defense;

        if (EternalHorror.CanEternalHorrorExistInAWorld) {
            Item.rare = ItemRarityID.Red;

            Item.defense = 33;
        }
    }

    public override void ModifyTooltips(List<TooltipLine> tooltips) {
        Helper.ReplaceWithLegendaryOcramTooltip<ViperChestplate>(tooltips);
    }

    public override void UpdateEquip(Player player) {
        if (EternalHorror.CanEternalHorrorExistInAWorld) {
            ApplyEquipEffects_Legendary(player);
        }
        else {
            ApplyEquipEffects(player);
        }

        Helper.ReplaceWithLegendaryOcramVariant<ViperChestplate>(Item);
    }

    public override void UpdateVanity(Player player) {
        Helper.ReplaceWithLegendaryOcramVariant<ViperChestplate>(Item);
    }

    public override void UpdateInventory(Player player) {
        Helper.ReplaceWithLegendaryOcramVariant<ViperChestplate>(Item);
    }

    public static void ApplyEquipEffects(Player player) {
        player.GetDamage(DamageClass.Throwing) += 0.1f;
        player.ThrownVelocity += 0.2f;
        player.GetAttackSpeed(DamageClass.Throwing) += 0.15f;
    }

    public static void ApplyEquipEffects_Legendary(Player player) {
        player.GetDamage(DamageClass.Throwing) += 0.15f;
        player.ThrownVelocity += 0.3f;
        player.GetAttackSpeed(DamageClass.Throwing) += 0.23f;
    }
}

[AutoloadEquip(EquipType.Legs)]
public sealed class ViperLegs : ThoriumItem_ThrowerBase {
    public override Color? GetAlpha(Color lightColor) {
        return EternalHorror.CanEternalHorrorExistInAWorld ? Color.Lerp(Item.GetDefaultAlpha(lightColor), new Color(255, 255, 255, 200), 0.5f) : base.GetAlpha(lightColor);
    }

    public override void SetStaticDefaults() {
        Item.ResearchUnlockCount = 1;
        ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<OldViperLegs>();
    }

    public override void SetThrowerDefaults() {
        Item.SetSizeValues(26, 18);

        Item.SetShopValues(ItemRarityColor.Lime7, Item.sellPrice(gold: 4));

        int defense = 18;
        Item.defense = defense;

        if (EternalHorror.CanEternalHorrorExistInAWorld) {
            Item.rare = ItemRarityID.Red;

            Item.defense = 27;
        }
    }

    public override void ModifyTooltips(List<TooltipLine> tooltips) {
        Helper.ReplaceWithLegendaryOcramTooltip<ViperChestplate>(tooltips);
    }

    public override void UpdateEquip(Player player) {
        if (EternalHorror.CanEternalHorrorExistInAWorld) {
            ApplyEquipEffects_Legendary(player);
        }
        else {
            ApplyEquipEffects(player);
        }

        Helper.ReplaceWithLegendaryOcramVariant<ViperLegs>(Item);
    }

    public override void UpdateVanity(Player player) {
        Helper.ReplaceWithLegendaryOcramVariant<ViperLegs>(Item);
    }

    public override void UpdateInventory(Player player) {
        Helper.ReplaceWithLegendaryOcramVariant<ViperLegs>(Item);
    }

    public static void ApplyEquipEffects(Player player) {
        player.GetDamage(DamageClass.Throwing) += 0.2f;
        player.GetCritChance(DamageClass.Throwing) += 25f;
        player.moveSpeed += 0.15f;
    }

    public static void ApplyEquipEffects_Legendary(Player player) {
        player.GetDamage(DamageClass.Throwing) += 0.3f;
        player.GetCritChance(DamageClass.Throwing) += 38f;
        player.moveSpeed += 0.23f;
    }
}

