using Consolaria.Content.NPCs.Bosses.EternalHorror;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Consolaria.Content.Items.Armor.Ranged {
    [AutoloadEquip(EquipType.Head)]
    public class AncientTitanHelmet : ModItem {
        public override Color? GetAlpha(Color lightColor) {
            return EternalHorror.CanEternalHorrorExistInAWorld ? Color.Lerp(Item.GetDefaultAlpha(lightColor), new Color(255, 255, 255, 200), 0.5f) : base.GetAlpha(lightColor);
        }

        public override void SetStaticDefaults()
            => ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<TitanHelmet>();

        public override void SetDefaults() {
            int width = 30; int height = 26;
            Item.Size = new Vector2(width, height);

            Item.value = Item.sellPrice(gold: 6, silver: 40);
            Item.rare = ItemRarityID.Lime;

            Item.defense = 14;

            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                Item.rare = ItemRarityID.Red;

                Item.defense = 21;

                Item.value = Item.sellPrice(gold: 19, silver: 20);
            }
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips) {
            Helper.ReplaceWithLegendaryOcramTooltip<AncientTitanHelmet>(tooltips);
        }

        public override void UpdateEquip(Player player) {
            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                player.GetCritChance(DamageClass.Ranged) += 15;
                player.GetDamage(DamageClass.Ranged) += 0.15f;
            }
            else {
                player.GetCritChance(DamageClass.Ranged) += 10;
                player.GetDamage(DamageClass.Ranged) += 0.1f;
            }

            Helper.ReplaceWithLegendaryOcramVariant<AncientTitanHelmet>(Item);
        }

        public override void UpdateVanity(Player player) {
            Helper.ReplaceWithLegendaryOcramVariant<AncientTitanHelmet>(Item);
        }

        public override void UpdateInventory(Player player) {
            Helper.ReplaceWithLegendaryOcramVariant<AncientTitanHelmet>(Item);
        }

        public override bool IsArmorSet(Item head, Item body, Item legs)
            => (body.type == ModContent.ItemType<TitanMail>() || body.type == ModContent.ItemType<AncientTitanMail>())
            && (legs.type == ModContent.ItemType<TitanLeggings>() || legs.type == ModContent.ItemType<AncientTitanLeggings>());

        public override void ArmorSetShadows(Player player) {
            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                player.armorEffectDrawShadow = true;
                player.armorEffectDrawOutlinesForbidden = true;
            }
            else {
                player.armorEffectDrawOutlinesForbidden = true;
            }
        }

        public override void UpdateArmorSet(Player player) {
            player.setBonus = TitanHelmet.SetBonusText.ToString();
            player.GetModPlayer<TitanPlayer>().titanPower = true;
        }
    }
}