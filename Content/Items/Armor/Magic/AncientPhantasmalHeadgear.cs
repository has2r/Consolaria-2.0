using Consolaria.Content.NPCs.Bosses.EternalHorror;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Consolaria.Content.Items.Armor.Magic {
    [AutoloadEquip(EquipType.Head)]
    public class AncientPhantasmalHeadgear : ModItem {
        public override Color? GetAlpha(Color lightColor) {
            return EternalHorror.CanEternalHorrorExistInAWorld ? Color.Lerp(Item.GetDefaultAlpha(lightColor), new Color(255, 255, 255, 200), 0.5f) : base.GetAlpha(lightColor);
        }

        public override void SetStaticDefaults()
            => ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<PhantasmalHeadgear>();

        public override void SetDefaults() {
            int width = 30; int height = 26;
            Item.Size = new Vector2(width, height);

            Item.value = Item.sellPrice(gold: 6, silver: 40);
            Item.rare = ItemRarityID.Lime;

            Item.defense = 12;

            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                Item.rare = ItemRarityID.Red;

                Item.defense = 18;

                Item.value = Item.sellPrice(gold: 19, silver: 29);
            }
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips) {
            Helper.ReplaceWithLegendaryOcramTooltip<AncientPhantasmalHeadgear>(tooltips);
        }

        public override void UpdateEquip(Player player) {
            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                player.statManaMax2 += 50;

                player.GetCritChance(DamageClass.Magic) += 15;
                player.GetDamage(DamageClass.Magic) += 0.15f;
            }
            else {
                player.statManaMax2 += 50;

                player.GetCritChance(DamageClass.Magic) += 10;
                player.GetDamage(DamageClass.Magic) += 0.1f;
            }

            Helper.ReplaceWithLegendaryOcramVariant<AncientPhantasmalHeadgear>(Item);
        }

        public override void UpdateVanity(Player player) {
            Helper.ReplaceWithLegendaryOcramVariant<AncientPhantasmalHeadgear>(Item);
        }

        public override void UpdateInventory(Player player) {
            Helper.ReplaceWithLegendaryOcramVariant<AncientPhantasmalHeadgear>(Item);
        }

        public override bool IsArmorSet(Item head, Item body, Item legs)
            => (body.type == ModContent.ItemType<PhantasmalRobe>() || body.type == ModContent.ItemType<AncientPhantasmalRobe>())
            && (legs.type == ModContent.ItemType<PhantasmalSubligar>() || legs.type == ModContent.ItemType<AncientPhantasmalSubligar>());

        public override void ArmorSetShadows(Player player) {
            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                player.armorEffectDrawShadowLokis = true;
                player.armorEffectDrawOutlines = true;
            }
            else {
                player.armorEffectDrawOutlines = true;
            }
        }

        public override void UpdateArmorSet(Player player) {
            player.setBonus = PhantasmalHeadgear.SetBonusText.ToString();
            player.GetModPlayer<SpectralPlayer>().spectralGuard = true;
        }
    }
}