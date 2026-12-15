using Consolaria.Content.NPCs.Bosses.EternalHorror;
using Consolaria.Content.Projectiles.Friendly;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Consolaria.Content.Items.Weapons.Melee {
    public class Tonbogiri : ModItem {
        public override Color? GetAlpha(Color lightColor) {
            return EternalHorror.CanEternalHorrorExistInAWorld ? Color.Lerp(Item.GetDefaultAlpha(lightColor), new Color(255, 255, 255, 200), 0.5f) : base.GetAlpha(lightColor);
        }

        public override void SetStaticDefaults() {
            ItemID.Sets.SkipsInitialUseSound[Item.type] = true;
            ItemID.Sets.Spears[Item.type] = true;

            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults() {
            int width = 56; int height = width;
            Item.Size = new Vector2(width, height);

            Item.damage = 92;
            Item.DamageType = DamageClass.Melee;

            Item.noUseGraphic = true;
            Item.useTime = Item.useAnimation = 32;

            Item.shoot = ModContent.ProjectileType<TonbogiriSpear>();
            Item.shootSpeed = 57f;

            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 2f;
            Item.crit = 10;

            Item.value = Item.buyPrice(gold: 5, silver: 30);
            Item.rare = ItemRarityID.Lime;

            Item.UseSound = SoundID.DD2_GhastlyGlaivePierce;

            Item.autoReuse = true;
            Item.noMelee = true;
            Item.channel = true;

            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                Item.rare = ItemRarityID.Red;

                Item.useTime = Item.useAnimation = 20;

                Item.damage = 340;
                Item.crit = 25;

                Item.value = Item.buyPrice(gold: 15, silver: 90);
            }
        }

        public override void UpdateInventory(Player player) {
            if (Item.rare == ItemRarityID.Red || !EternalHorror.CanEternalHorrorExistInAWorld) {
                return;
            }
            int type = Item.type;
            Helper.ChangeItemType(Item, ModContent.ItemType<Tonbogiri>());
            //Helper.AfterItemSwap(type, Item.type);
        }

        public override bool CanUseItem(Player player)
            => player.ownedProjectileCounts[Item.shoot] < 1;

        public override bool? UseItem(Player player) {
            if (!Main.dedServ && Item.UseSound.HasValue)
                SoundEngine.PlaySound(Item.UseSound.Value, player.position);
            return null;
        }
    }
}