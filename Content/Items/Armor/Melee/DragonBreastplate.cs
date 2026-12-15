using Consolaria.Content.NPCs.Bosses.EternalHorror;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Consolaria.Content.Items.Armor.Melee {
    [AutoloadEquip(EquipType.Body)]
    public class DragonBreastplate : ModItem {
        public override Color? GetAlpha(Color lightColor) {
            return EternalHorror.CanEternalHorrorExistInAWorld ? Color.Lerp(Item.GetDefaultAlpha(lightColor), new Color(255, 255, 255, 200), 0.5f) : base.GetAlpha(lightColor);
        }

        public override void SetStaticDefaults() {
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<AncientDragonBreastplate>();
        }

        public override void SetDefaults() {
            int width = 34; int height = 22;
            Item.Size = new Vector2(width, height);

            Item.value = Item.sellPrice(gold: 5);
            Item.rare = ItemRarityID.Lime;

            Item.defense = 24;

            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                Item.rare = ItemRarityID.Red;

                Item.defense = 36;

                Item.value = Item.sellPrice(gold: 15);
            }
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips) {
            Helper.ReplaceWithLegendaryOcramTooltip<DragonBreastplate>(tooltips);
        }

        public override void UpdateEquip(Player player) {
            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                player.GetCritChance(DamageClass.Melee) += 15;
                player.GetDamage(DamageClass.Melee) += 0.15f;
                player.GetAttackSpeed(DamageClass.Melee) += 0.15f;

                player.lifeRegen += 2;
                player.aggro += 300;
            }
            else {
                player.GetCritChance(DamageClass.Melee) += 10;
                player.GetDamage(DamageClass.Melee) += 0.1f;
                player.GetAttackSpeed(DamageClass.Melee) += 0.15f;
            }

            Helper.ReplaceWithLegendaryOcramVariant<DragonBreastplate>(Item);
        }

        public override void UpdateVanity(Player player) {
            Helper.ReplaceWithLegendaryOcramVariant<DragonBreastplate>(Item);
        }

        public override void UpdateInventory(Player player) {
            Helper.ReplaceWithLegendaryOcramVariant<DragonBreastplate>(Item);
        }
    }
}