using Consolaria.Content.NPCs.Bosses.EternalHorror;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Consolaria.Content.Crossmod.Thorium.Armor;

[AutoloadEquip(EquipType.Head)]
public sealed class OldViperHelmet : ThoriumItem_ThrowerBase {
    public override Color? GetAlpha(Color lightColor) {
        return EternalHorror.CanEternalHorrorExistInAWorld ? Color.Lerp(Item.GetDefaultAlpha(lightColor), new Color(255, 255, 255, 200), 0.5f) : base.GetAlpha(lightColor);
    }

    public override void SetStaticDefaults() {
        Item.ResearchUnlockCount = 1;
        ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<ViperHelmet>();
    }

    public override void SetThrowerDefaults() {
        Item.SetSizeValues(28, 24);

        Item.SetShopValues(ItemRarityColor.Lime7, Item.sellPrice(gold: 5));

        int defense = 15;
        Item.defense = defense;

        if (EternalHorror.CanEternalHorrorExistInAWorld) {
            Item.rare = ItemRarityID.Red;

            Item.defense = 23;
        }
    }

    public override void ModifyTooltips(List<TooltipLine> tooltips) {
        Helper.ReplaceWithLegendaryOcramTooltip<OldViperHelmet>(tooltips);
    }

    public override void UpdateEquip(Player player) {
        if (EternalHorror.CanEternalHorrorExistInAWorld) {
            ViperHelmet.ApplyEquipEffects_Legendary(player);
        }
        else {
            ViperHelmet.ApplyEquipEffects(player);
        }

        Helper.ReplaceWithLegendaryOcramVariant<OldViperHelmet>(Item);
    }

    public override void UpdateVanity(Player player) {
        Helper.ReplaceWithLegendaryOcramVariant<OldViperHelmet>(Item);
    }

    public override void UpdateInventory(Player player) {
        Helper.ReplaceWithLegendaryOcramVariant<OldViperHelmet>(Item);
    }

    public override bool IsArmorSet(Item head, Item body, Item legs)
        => (body.type == ModContent.ItemType<ViperChestplate>() || body.type == ModContent.ItemType<OldViperChestplate>())
        && (legs.type == ModContent.ItemType<ViperLegs>() || legs.type == ModContent.ItemType<OldViperLegs>());

    public override void UpdateArmorSet(Player player) {
        player.setBonus = ViperHelmet.SetBonusText.WithFormatArgs(EternalHorror.CanEternalHorrorExistInAWorld ? 33 : 10).ToString();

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
}

[AutoloadEquip(EquipType.Body)]
public sealed class OldViperChestplate : ThoriumItem_ThrowerBase {
    public override Color? GetAlpha(Color lightColor) {
        return EternalHorror.CanEternalHorrorExistInAWorld ? Color.Lerp(Item.GetDefaultAlpha(lightColor), new Color(255, 255, 255, 200), 0.5f) : base.GetAlpha(lightColor);
    }

    public override void SetStaticDefaults() {
        Item.ResearchUnlockCount = 1;
        ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<ViperChestplate>();
    }

    public override void SetThrowerDefaults() {
        Item.SetSizeValues(30, 20);

        Item.SetShopValues(ItemRarityColor.Lime7, Item.sellPrice(gold: 6, silver: 40));

        int defense = 22;
        Item.defense = defense;

        if (EternalHorror.CanEternalHorrorExistInAWorld) {
            Item.rare = ItemRarityID.Red;

            Item.defense = 33;
        }
    }

    public override void ModifyTooltips(List<TooltipLine> tooltips) {
        Helper.ReplaceWithLegendaryOcramTooltip<OldViperChestplate>(tooltips);
    }

    public override void UpdateEquip(Player player) {
        if (EternalHorror.CanEternalHorrorExistInAWorld) {
            ViperChestplate.ApplyEquipEffects_Legendary(player);
        }
        else {
            ViperChestplate.ApplyEquipEffects(player);
        }

        Helper.ReplaceWithLegendaryOcramVariant<OldViperChestplate>(Item);
    }

    public override void UpdateVanity(Player player) {
        Helper.ReplaceWithLegendaryOcramVariant<OldViperChestplate>(Item);
    }

    public override void UpdateInventory(Player player) {
        Helper.ReplaceWithLegendaryOcramVariant<OldViperChestplate>(Item);
    }
}

[AutoloadEquip(EquipType.Legs)]
public sealed class OldViperLegs : ThoriumItem_ThrowerBase {
    public override Color? GetAlpha(Color lightColor) {
        return EternalHorror.CanEternalHorrorExistInAWorld ? Color.Lerp(Item.GetDefaultAlpha(lightColor), new Color(255, 255, 255, 200), 0.5f) : base.GetAlpha(lightColor);
    }

    public override void SetStaticDefaults() {
        Item.ResearchUnlockCount = 1;
        ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<ViperLegs>();
    }

    public override void SetThrowerDefaults() {
        Item.SetSizeValues(22, 18);

        Item.SetShopValues(ItemRarityColor.Lime7, Item.sellPrice(gold: 4));

        int defense = 18;
        Item.defense = defense;

        if (EternalHorror.CanEternalHorrorExistInAWorld) {
            Item.rare = ItemRarityID.Red;

            Item.defense = 27;
        }
    }

    public override void ModifyTooltips(List<TooltipLine> tooltips) {
        Helper.ReplaceWithLegendaryOcramTooltip<OldViperLegs>(tooltips);
    }

    public override void UpdateEquip(Player player) {
        if (EternalHorror.CanEternalHorrorExistInAWorld) {
            ViperLegs.ApplyEquipEffects_Legendary(player);
        }
        else {
            ViperLegs.ApplyEquipEffects(player);
        }

        Helper.ReplaceWithLegendaryOcramVariant<OldViperLegs>(Item);
    }

    public override void UpdateVanity(Player player) {
        Helper.ReplaceWithLegendaryOcramVariant<OldViperLegs>(Item);
    }

    public override void UpdateInventory(Player player) {
        Helper.ReplaceWithLegendaryOcramVariant<OldViperLegs>(Item);
    }
}

