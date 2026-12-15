using Microsoft.Xna.Framework;

using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;

namespace Consolaria.Content.Items.Vanity.Developer;

[AutoloadEquip(EquipType.Body)]
[Autoload(false)]
sealed class Has2rJacket : ModItem {
    public override void SetStaticDefaults() {
        ItemID.Sets.ItemsThatShouldNotBeInInventory[Item.type] = true;

        ArmorIDs.Body.Sets.HidesHands[Item.bodySlot] = false;
        CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
    }

    public override void SetDefaults() {
        int width = 32; int height = 30;
        Item.Size = new Vector2(width, height);

        Item.rare = ItemRarityID.Cyan;
        Item.value = Item.buyPrice(gold: 5);
        Item.vanity = true;
    }
}
