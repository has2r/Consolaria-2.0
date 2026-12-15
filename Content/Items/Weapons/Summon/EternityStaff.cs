using Consolaria.Content.Items.Weapons.Melee;
using Consolaria.Content.NPCs.Bosses.EternalHorror;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Consolaria.Content.Items.Weapons.Summon {
    public class EternityStaff : ModItem {
        public override Color? GetAlpha(Color lightColor) {
            return EternalHorror.CanEternalHorrorExistInAWorld ? Color.Lerp(Item.GetDefaultAlpha(lightColor), new Color(255, 255, 255, 200), 0.5f) : base.GetAlpha(lightColor);
        }

        public override void SetStaticDefaults() {

            ItemID.Sets.GamepadWholeScreenUseRange[Item.type] = true;
            ItemID.Sets.LockOnIgnoresCollision[Item.type] = true;

            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults() {
            int width = 36; int height = 40;
            Item.Size = new Vector2(width, height);

            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = Item.useAnimation = 36;

            Item.mana = 10;
            Item.noMelee = true;

            Item.DamageType = DamageClass.Summon;
            Item.damage = 36;
            Item.knockBack = 4f;

            Item.value = Item.sellPrice(gold: 5, silver: 75);
            Item.rare = ItemRarityID.Lime;
            Item.UseSound = SoundID.Item44;

            Item.shoot = ModContent.ProjectileType<Projectiles.Friendly.EyeOfEternity>();
            Item.buffType = ModContent.BuffType<Buffs.EyeOfEternity>();

            Item.autoReuse = true;

            Item.reuseDelay = 2;

            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                Item.rare = ItemRarityID.Red;

                Item.damage = 108;

                Item.value = Item.sellPrice(gold: 17, silver: 25);
            }
        }

        public override void UpdateInventory(Player player) {
            if (Item.rare == ItemRarityID.Red || !EternalHorror.CanEternalHorrorExistInAWorld) {
                return;
            }
            int type = Item.type;
            Helper.ChangeItemType(Item, ModContent.ItemType<EternityStaff>());
            //Helper.AfterItemSwap(type, Item.type);
        }

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
            => position = Main.MouseWorld;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
            player.AddBuff(Item.buffType, 2);
            var projectile = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, Main.myPlayer);
            projectile.originalDamage = Item.damage;
            return false;
        }
    }
}