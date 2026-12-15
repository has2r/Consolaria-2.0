using Consolaria.Content.NPCs.Bosses.EternalHorror;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Consolaria.Content.Items.Armor.Magic {
    [AutoloadEquip(EquipType.Body)]
    public class AncientPhantasmalRobe : ModItem {
        public override Color? GetAlpha(Color lightColor) {
            return EternalHorror.CanEternalHorrorExistInAWorld ? Color.Lerp(Item.GetDefaultAlpha(lightColor), new Color(255, 255, 255, 200), 0.5f) : base.GetAlpha(lightColor);
        }

        public override void Load() {
            string robeTexture = "Consolaria/Content/Items/Armor/Magic/AncientPhantasmalRobe_Extension";
            if (Main.netMode != NetmodeID.Server)
                EquipLoader.AddEquipTexture(Mod, robeTexture, EquipType.Legs, this);
        }

        public override void SetStaticDefaults() {
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<PhantasmalRobe>();
        }

        public override void SetDefaults() {
            int width = 34; int height = 22;
            Item.Size = new Vector2(width, height);

            Item.value = Item.sellPrice(gold: 5);
            Item.rare = ItemRarityID.Lime;

            Item.defense = 16;

            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                Item.rare = ItemRarityID.Red;

                Item.defense = 24;

                Item.value = Item.sellPrice(gold: 15);
            }
        }

        public override void SetMatch(bool male, ref int equipSlot, ref bool robes) {
            equipSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
            robes = true;
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips) {
            Helper.ReplaceWithLegendaryOcramTooltip<AncientPhantasmalRobe>(tooltips);
        }

        public override void UpdateEquip(Player player) {
            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                player.statManaMax2 += 70;

                player.manaCost -= 0.23f;

                player.GetDamage(DamageClass.Magic) += 0.23f;
            }
            else {
                player.statManaMax2 += 70;

                player.GetDamage(DamageClass.Magic) += 0.15f;
            }

            Helper.ReplaceWithLegendaryOcramVariant<AncientPhantasmalRobe>(Item);
        }

        public override void UpdateVanity(Player player) {
            Helper.ReplaceWithLegendaryOcramVariant<AncientPhantasmalRobe>(Item);
        }

        public override void UpdateInventory(Player player) {
            Helper.ReplaceWithLegendaryOcramVariant<AncientPhantasmalRobe>(Item);
        }
    }
}