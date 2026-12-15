using Consolaria.Content.NPCs.Bosses.EternalHorror;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using ReLogic.Content;

using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Consolaria.Content.Items.Armor.Ranged {
    [AutoloadEquip(EquipType.Body)]
    public class TitanMail : ModItem {
        public override Color? GetAlpha(Color lightColor) {
            return EternalHorror.CanEternalHorrorExistInAWorld ? Color.Lerp(Item.GetDefaultAlpha(lightColor), new Color(255, 255, 255, 200), 0.5f) : base.GetAlpha(lightColor);
        }

        public static Lazy<Asset<Texture2D>> mailGlowmask;
        public override void Unload() => mailGlowmask = null;

        public override void SetStaticDefaults() {
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<AncientTitanMail>();

            if (!Main.dedServ) {
                mailGlowmask = new(() => ModContent.Request<Texture2D>(Texture + "_Glow"));
                BodyGlowmask.RegisterData(Item.bodySlot, () => new Color(255, 255, 255, 0) * 0.8f * 0.75f);
            }
        }

        public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI)
            => Item.BasicInWorldGlowmask(spriteBatch, mailGlowmask.Value.Value, new Color(255, 255, 255, 0) * 0.8f * 0.75f, rotation, scale);

        public override void SetDefaults() {
            int width = 34; int height = 22;
            Item.Size = new Vector2(width, height);

            Item.value = Item.sellPrice(gold: 5);
            Item.rare = ItemRarityID.Lime;

            Item.defense = 18;

            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                Item.rare = ItemRarityID.Red;

                Item.defense = 27;

                Item.value = Item.sellPrice(gold: 15);
            }
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips) {
            Helper.ReplaceWithLegendaryOcramTooltip<TitanMail>(tooltips);
        }

        public override void UpdateEquip(Player player) {
            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                player.GetCritChance(DamageClass.Ranged) += 25;
                player.GetDamage(DamageClass.Ranged) += 0.23f;
            }
            else {
                player.GetCritChance(DamageClass.Ranged) += 10;
                player.GetDamage(DamageClass.Ranged) += 0.15f;
            }

            Helper.ReplaceWithLegendaryOcramVariant<TitanMail>(Item);
        }

        public override void UpdateVanity(Player player) {
            Helper.ReplaceWithLegendaryOcramVariant<TitanMail>(Item);
        }

        public override void UpdateInventory(Player player) {
            Helper.ReplaceWithLegendaryOcramVariant<TitanMail>(Item);
        }
    }
}