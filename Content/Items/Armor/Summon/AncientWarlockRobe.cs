using Consolaria.Content.NPCs.Bosses.EternalHorror;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Consolaria.Content.Items.Armor.Summon {
    [AutoloadEquip(EquipType.Body)]
    public class AncientWarlockRobe : ModItem {
        public override Color? GetAlpha(Color lightColor) {
            return EternalHorror.CanEternalHorrorExistInAWorld ? Color.Lerp(Item.GetDefaultAlpha(lightColor), new Color(255, 255, 255, 200), 0.5f) : base.GetAlpha(lightColor);
        }

        public override void Load() {
            string robeTexture = "Consolaria/Content/Items/Armor/Summon/AncientWarlockRobe_Extension";
            if (Main.netMode != NetmodeID.Server)
                EquipLoader.AddEquipTexture(Mod, robeTexture, EquipType.Legs, this);
        }

        public override void SetStaticDefaults() {
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<WarlockRobe>();
        }

        public override void SetDefaults() {
            int width = 34; int height = 22;
            Item.Size = new Vector2(width, height);

            Item.value = Item.sellPrice(gold: 5);
            Item.rare = ItemRarityID.Lime;

            Item.defense = 10;

            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                Item.rare = ItemRarityID.Red;

                Item.defense = 15;

                Item.value = Item.sellPrice(gold: 15);
            }
        }

        public override void SetMatch(bool male, ref int equipSlot, ref bool robes) {
            equipSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
            robes = true;
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips) {
            Helper.ReplaceWithLegendaryOcramTooltip<AncientWarlockRobe>(tooltips);
        }

        public override void UpdateEquip(Player player) {
            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                player.maxMinions += 2;
                player.maxTurrets += 1;
                player.GetDamage(DamageClass.Summon) += 0.27f;
            }
            else {
                player.maxMinions += 1;
                player.GetDamage(DamageClass.Summon) += 0.2f;
            }

            Helper.ReplaceWithLegendaryOcramVariant<AncientWarlockRobe>(Item);
        }

        public override void UpdateVanity(Player player) {
            Helper.ReplaceWithLegendaryOcramVariant<AncientWarlockRobe>(Item);
        }

        public override void UpdateInventory(Player player) {
            Helper.ReplaceWithLegendaryOcramVariant<AncientWarlockRobe>(Item);
        }
    }
}