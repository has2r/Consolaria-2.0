using Consolaria.Content.NPCs.Bosses.EternalHorror;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;

namespace Consolaria.Content.Crossmod.Thorium.Armor;

[AutoloadEquip(EquipType.Head)]
public sealed class OldSeraphimHelmet : ThoriumItem_HealerBase {
    public override Color? GetAlpha(Color lightColor) {
        return EternalHorror.CanEternalHorrorExistInAWorld ? Color.Lerp(Item.GetDefaultAlpha(lightColor), new Color(255, 255, 255, 200), 0.5f) : base.GetAlpha(lightColor);
    }

    public override void SetStaticDefaults() {
        Item.ResearchUnlockCount = 1;
        ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<SeraphimHelmet>();
    }

    public override void SetHealerDefaults() {
        Item.SetSizeValues(22, 20);

        Item.SetShopValues(ItemRarityColor.Lime7, Item.sellPrice(gold: 5));

        int defense = 16;
        Item.defense = defense;

        if (EternalHorror.CanEternalHorrorExistInAWorld) {
            Item.rare = ItemRarityID.Red;

            Item.defense = 24;
        }
    }

    public override void ModifyTooltips(List<TooltipLine> tooltips) {
        Helper.ReplaceWithLegendaryOcramTooltip<OldSeraphimHelmet>(tooltips);
    }

    public override void UpdateEquip(Player player) {
        if (EternalHorror.CanEternalHorrorExistInAWorld) {
            SeraphimHelmet.ApplyEquipEffects_Legendary(player);
        }
        else {
            SeraphimHelmet.ApplyEquipEffects(player);
        }

        Helper.ReplaceWithLegendaryOcramVariant<OldSeraphimHelmet>(Item);
    }

    public override void UpdateVanity(Player player) {
        Helper.ReplaceWithLegendaryOcramVariant<OldSeraphimHelmet>(Item);
    }

    public override void UpdateInventory(Player player) {
        Helper.ReplaceWithLegendaryOcramVariant<OldSeraphimHelmet>(Item);
    }

    public override bool IsArmorSet(Item head, Item body, Item legs)
        => (body.type == ModContent.ItemType<SeraphimChestplate>() || body.type == ModContent.ItemType<OldSeraphimChestplate>())
        && (legs.type == ModContent.ItemType<SeraphimLegs>() || legs.type == ModContent.ItemType<OldSeraphimLegs>());

    public override void UpdateArmorSet(Player player) {
        player.setBonus = SeraphimHelmet.SetBonusText.WithFormatArgs(EternalHorror.CanEternalHorrorExistInAWorld ? 12 : 4).ToString();

        player.GetModPlayer<ThoriumPlayer_Consolaria>().IsSeraphimSetBonusActive = true;
    }

    public override void ArmorSetShadows(Player player) {
        if (EternalHorror.CanEternalHorrorExistInAWorld) {
            player.armorEffectDrawShadow = true;
            player.armorEffectDrawOutlines = true;
        }
        else {
            player.armorEffectDrawShadow = true;
        }
    }
}

[AutoloadEquip(EquipType.Body)]
public sealed class OldSeraphimChestplate : ThoriumItem_HealerBase {
    public override Color? GetAlpha(Color lightColor) {
        return EternalHorror.CanEternalHorrorExistInAWorld ? Color.Lerp(Item.GetDefaultAlpha(lightColor), new Color(255, 255, 255, 200), 0.5f) : base.GetAlpha(lightColor);
    }

    public override void SetStaticDefaults() {
        Item.ResearchUnlockCount = 1;
        ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<SeraphimChestplate>();
    }

    public override void SetHealerDefaults() {
        Item.SetSizeValues(30, 22);

        Item.SetShopValues(ItemRarityColor.Lime7, Item.sellPrice(gold: 6, silver: 40));

        int defense = 22;
        Item.defense = defense;

        if (EternalHorror.CanEternalHorrorExistInAWorld) {
            Item.rare = ItemRarityID.Red;

            Item.defense = 33;
        }
    }

    public override void ModifyTooltips(List<TooltipLine> tooltips) {
        Helper.ReplaceWithLegendaryOcramTooltip<OldSeraphimChestplate>(tooltips);
    }

    public override void UpdateEquip(Player player) {
        if (EternalHorror.CanEternalHorrorExistInAWorld) {
            SeraphimChestplate.ApplyEquipEffects_Legendary(player);
        }
        else {
            SeraphimChestplate.ApplyEquipEffects(player);
        }

        Helper.ReplaceWithLegendaryOcramVariant<OldSeraphimChestplate>(Item);
    }

    public override void UpdateVanity(Player player) {
        Helper.ReplaceWithLegendaryOcramVariant<OldSeraphimChestplate>(Item);
    }

    public override void UpdateInventory(Player player) {
        Helper.ReplaceWithLegendaryOcramVariant<OldSeraphimChestplate>(Item);
    }
}

[AutoloadEquip(EquipType.Legs)]
public sealed class OldSeraphimLegs : ThoriumItem_HealerBase {
    public override Color? GetAlpha(Color lightColor) {
        return EternalHorror.CanEternalHorrorExistInAWorld ? Color.Lerp(Item.GetDefaultAlpha(lightColor), new Color(255, 255, 255, 200), 0.5f) : base.GetAlpha(lightColor);
    }

    public override void SetStaticDefaults() {
        Item.ResearchUnlockCount = 1;
        ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<SeraphimLegs>();
    }

    public override void SetHealerDefaults() {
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
        Helper.ReplaceWithLegendaryOcramTooltip<OldSeraphimLegs>(tooltips);
    }

    public override void UpdateEquip(Player player) {
        if (EternalHorror.CanEternalHorrorExistInAWorld) {
            SeraphimLegs.ApplyEquipEffects_Legendary(player);
        }
        else {
            SeraphimLegs.ApplyEquipEffects(player);
        }

        Helper.ReplaceWithLegendaryOcramVariant<OldSeraphimLegs>(Item);
    }

    public override void UpdateVanity(Player player) {
        Helper.ReplaceWithLegendaryOcramVariant<OldSeraphimLegs>(Item);
    }

    public override void UpdateInventory(Player player) {
        Helper.ReplaceWithLegendaryOcramVariant<OldSeraphimLegs>(Item);
    }
}

