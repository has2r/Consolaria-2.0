using Consolaria.Content.NPCs.Bosses.EternalHorror;
using Microsoft.Xna.Framework;

using System;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Consolaria.Content.Items.Weapons.Melee {
    public class TizonaData : ModPlayer {
        public bool TizonaIsUsed { get; internal set; }

        public override void PostUpdate() {
            if (Player.inventory[Player.selectedItem].type == ModContent.ItemType<Tizona>() && Player.ItemAnimationJustStarted) {
                TizonaIsUsed = !TizonaIsUsed;
            }
        }
    }

    public class Tizona : ModItem {
        public override Color? GetAlpha(Color lightColor) {
            return EternalHorror.CanEternalHorrorExistInAWorld ? Color.Lerp(Item.GetDefaultAlpha(lightColor), new Color(255, 255, 255, 200), 0.5f) : base.GetAlpha(lightColor);
        }

        public override void SetStaticDefaults()
            => Item.ResearchUnlockCount = 1;

        public override void SetDefaults() {
            int width = 50; int height = width;
            Item.Size = new Vector2(width, height);

            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = Item.useAnimation = 26;

            Item.noMelee = true;
            Item.autoReuse = true;
            Item.shootsEveryUse = true;

            Item.DamageType = DamageClass.Melee;
            Item.damage = 87;
            Item.knockBack = 5;

            Item.value = Item.buyPrice(gold: 5, silver: 50);
            Item.rare = ItemRarityID.Lime;
            Item.UseSound = SoundID.Item1;

            Item.shoot = ModContent.ProjectileType<Projectiles.Friendly.TizonaProjectile>();
            Item.shootSpeed = 14f;

            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                Item.rare = ItemRarityID.Red;
                Item.useTime = Item.useAnimation = 16;

                Item.damage = 200;
                Item.crit = 20;

                Item.knockBack = 6.5f;

                Item.value = Item.buyPrice(gold: 16, silver: 50);
            }
        }

        public override void UpdateInventory(Player player) {
            if (Item.rare == ItemRarityID.Red || !EternalHorror.CanEternalHorrorExistInAWorld) {
                return;
            }
            int type = Item.type;
            Helper.ChangeItemType(Item, ModContent.ItemType<Tizona>());
            //Helper.AfterItemSwap(type, Item.type);
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
            float adjustedItemScale = player.GetAdjustedItemScale(Item);
            Projectile.NewProjectile(source, player.MountedCenter, new Vector2(player.direction, 0f), type, damage, knockback, player.whoAmI, player.direction * player.gravDir, player.itemAnimationMax * 1.75f, adjustedItemScale);
            //NetMessage.SendData(MessageID.PlayerControls, -1, -1, null, player.whoAmI);
            if (player.GetModPlayer<TizonaData>().TizonaIsUsed) {
                float projectilesCount = 3;
                float rotation = MathHelper.ToRadians(45);
                for (int i = 0; i < projectilesCount; i++) {
                    Vector2 perturbedSpeed = velocity.RotatedBy((MathHelper.Lerp(0, rotation, i / Math.Clamp(projectilesCount - 1, 1, projectilesCount)) - 0.5f) * -player.direction * player.gravDir) * 1.1f;
                    Projectile.NewProjectile(source, position, perturbedSpeed, ModContent.ProjectileType<Projectiles.Friendly.TizonaShoot>(), 
                        (int)(damage * 1.5f), knockback / 2, player.whoAmI, player.direction * player.gravDir, 32f, (projectilesCount - 1 - i) * 12f);
                    //NetMessage.SendData(MessageID.PlayerControls, -1, -1, null, player.whoAmI);
                }
            }
            return false;
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
            => target.AddBuff(BuffID.ShadowFlame, 180);

        public override void OnHitPvp(Player player, Player target, Player.HurtInfo hurtInfo)
            => target.AddBuff(BuffID.ShadowFlame, 180);
    }
}