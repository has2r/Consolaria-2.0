using Consolaria.Content.NPCs.Bosses.EternalHorror;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Consolaria.Content.Items.Armor.Summon {
    [AutoloadEquip(EquipType.Head)]
    public class AncientWarlockHood : ModItem {
        public override Color? GetAlpha(Color lightColor) {
            return EternalHorror.CanEternalHorrorExistInAWorld ? Color.Lerp(Item.GetDefaultAlpha(lightColor), new Color(255, 255, 255, 200), 0.5f) : base.GetAlpha(lightColor);
        }

        public override void SetStaticDefaults()
           => ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<WarlockHood>();

        public override void SetDefaults() {
            int width = 30; int height = 26;
            Item.Size = new Vector2(width, height);

            Item.value = Item.sellPrice(gold: 6, silver: 40);
            Item.rare = ItemRarityID.Lime;

            Item.defense = 6;

            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                Item.rare = ItemRarityID.Red;

                Item.defense = 9;

                Item.value = Item.sellPrice(gold: 19, silver: 20);
            }
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips) {
            Helper.ReplaceWithLegendaryOcramTooltip<AncientWarlockHood>(tooltips);
        }

        public override void UpdateEquip(Player player) {
            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                player.maxMinions += 1;
                player.whipRangeMultiplier += 0.23f;
                player.GetDamage(DamageClass.Summon) += 0.27f;
            }
            else {
                player.maxMinions += 1;
                player.GetDamage(DamageClass.Summon) += 0.2f;
            }

            Helper.ReplaceWithLegendaryOcramVariant<AncientWarlockHood>(Item);
        }

        public override void UpdateVanity(Player player) {
            Helper.ReplaceWithLegendaryOcramVariant<AncientWarlockHood>(Item);
        }

        public override void UpdateInventory(Player player) {
            Helper.ReplaceWithLegendaryOcramVariant<AncientWarlockHood>(Item);
        }

        public override bool IsArmorSet(Item head, Item body, Item legs)
            => (body.type == ModContent.ItemType<WarlockRobe>() || body.type == ModContent.ItemType<AncientWarlockRobe>())
            && (legs.type == ModContent.ItemType<WarlockLeggings>() || legs.type == ModContent.ItemType<AncientWarlockLeggings>());

        public override void ArmorSetShadows(Player player) {
            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                player.armorEffectDrawOutlines = true;
                player.armorEffectDrawShadow = true;
            }
            else {
                player.armorEffectDrawShadow = true;
            }
        }

        public override void UpdateArmorSet(Player player) {
            player.setBonus = WarlockHood.SetBonusText.ToString();
            player.GetModPlayer<WarlockPlayer>().necroHealing = true;
        }
    }
}