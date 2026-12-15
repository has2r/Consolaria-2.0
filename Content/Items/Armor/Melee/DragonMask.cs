using Consolaria.Content.Items.Weapons.Melee;
using Consolaria.Content.NPCs.Bosses.EternalHorror;
using Consolaria.Content.Projectiles.Friendly;

using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Consolaria.Content.Items.Armor.Melee {
    [AutoloadEquip(EquipType.Head)]
    public class DragonMask : ModItem {
        public override Color? GetAlpha(Color lightColor) {
            return EternalHorror.CanEternalHorrorExistInAWorld ? Color.Lerp(Item.GetDefaultAlpha(lightColor), new Color(255, 255, 255, 200), 0.5f) : base.GetAlpha(lightColor);
        }

        public static LocalizedText SetBonusText {
            get; private set;
        }

        public override void SetStaticDefaults() {
            ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<AncientDragonMask>();
            SetBonusText = this.GetLocalization("SetBonus");
        }

        public override void SetDefaults() {
            int width = 30; int height = 26;
            Item.Size = new Vector2(width, height);

            Item.value = Item.sellPrice(gold: 6, silver: 40);
            Item.rare = ItemRarityID.Lime;

            Item.defense = 18;

            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                Item.rare = ItemRarityID.Red;

                Item.defense = 27;

                Item.value = Item.sellPrice(gold: 19, silver: 20);
            }
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips) {
            Helper.ReplaceWithLegendaryOcramTooltip<DragonMask>(tooltips);
        }

        public override void UpdateEquip(Player player) {
            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                player.GetDamage(DamageClass.Melee) += 0.23f;
                player.GetAttackSpeed(DamageClass.Melee) += 0.15f;

                player.lifeRegen += 2;
                player.aggro += 300;
            }
            else {
                player.GetDamage(DamageClass.Melee) += 0.15f;
                player.GetAttackSpeed(DamageClass.Melee) += 0.15f;
            }

            Helper.ReplaceWithLegendaryOcramVariant<DragonMask>(Item);
        }

        public override void UpdateVanity(Player player) {
            Helper.ReplaceWithLegendaryOcramVariant<DragonMask>(Item);
        }

        public override void UpdateInventory(Player player) {
            Helper.ReplaceWithLegendaryOcramVariant<DragonMask>(Item);
        }

        public override bool IsArmorSet(Item head, Item body, Item legs)
            => (body.type == ModContent.ItemType<DragonBreastplate>() || body.type == ModContent.ItemType<AncientDragonBreastplate>())
            && (legs.type == ModContent.ItemType<DragonGreaves>() || legs.type == ModContent.ItemType<AncientDragonGreaves>());

        public override void ArmorSetShadows(Player player) {
            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                player.armorEffectDrawShadow = true;
                player.armorEffectDrawOutlines = true;
            }
            else {
                player.armorEffectDrawShadow = true;
            }
        }

        public override void UpdateArmorSet(Player player) {
            player.setBonus = SetBonusText.ToString();
            player.GetModPlayer<DragonPlayer>().dragonBurst = true;
        }

        public override void Load() {
            On_Player.UpdateArmorLights += On_Player_UpdateArmorLights;
            On_PlayerDrawSet.BoringSetup_End += On_PlayerDrawSet_BoringSetup_End;
        }

        private void On_PlayerDrawSet_BoringSetup_End(On_PlayerDrawSet.orig_BoringSetup_End orig, ref PlayerDrawSet self) {
            int num4 = 3;

            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                if (self.drawPlayer.head == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(DragonMask), EquipType.Head) ||
                    self.drawPlayer.head == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(AncientDragonMask), EquipType.Head)) {
                    byte b10 = (byte)(62.5f * (float)(1 + num4));
                    self.colorArmorHead = self.drawPlayer.GetImmuneAlphaPure(new Color(b10, b10, b10, 255), self.shadow);
                }

                if (self.drawPlayer.body == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(DragonBreastplate), EquipType.Body) ||
                    self.drawPlayer.body == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(AncientDragonBreastplate), EquipType.Body)) {
                    byte b10 = (byte)(62.5f * (float)(1 + num4));
                    self.colorArmorBody = self.drawPlayer.GetImmuneAlphaPure(new Color(b10, b10, b10, 255), self.shadow);
                }

                if (self.drawPlayer.legs == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(DragonGreaves), EquipType.Legs) ||
                    self.drawPlayer.body == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(AncientDragonGreaves), EquipType.Legs)) {
                    byte b10 = (byte)(62.5f * (float)(1 + num4));
                    self.colorArmorLegs = self.drawPlayer.GetImmuneAlphaPure(new Color(b10, b10, b10, 255), self.shadow);
                }
            }

            orig(ref self);
        }

        private void On_Player_UpdateArmorLights(On_Player.orig_UpdateArmorLights orig, Player self) {
            orig(self);

            if (self.vortexStealthActive)
                return;

            if (!EternalHorror.CanEternalHorrorExistInAWorld) {
                return;
            }

            Vector3 color = new Color(132, 122, 224).ToVector3() * MathHelper.Lerp(0.333f, 0.5f, 0.5f * 0.625f);
            float num = 0f;
            float num2 = 0f;
            float num3 = 0f;
            if (self.head == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(DragonMask), EquipType.Head) ||
                self.head == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(AncientDragonMask), EquipType.Head)) {
                num = color.X;
                num2 = color.Y;
                num3 = color.Z;
            }

            float num4 = 0f;
            float num5 = 0f;
            float num6 = 0f;
            if (self.body == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(DragonBreastplate), EquipType.Body) ||
                self.body == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(AncientDragonBreastplate), EquipType.Body)) {
                num4 = color.X;
                num5 = color.Y;
                num6 = color.Z;
            }

            float num7 = 0f;
            float num8 = 0f;
            float num9 = 0f;
            if (self.legs == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(DragonGreaves), EquipType.Legs) ||
                self.body == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(AncientDragonGreaves), EquipType.Legs)) {
                num7 = color.X;
                num8 = color.Y;
                num9 = color.Z;
            }

            if (num != 0f || num2 != 0f || num3 != 0f) {
                float num10 = 1f;
                if (num == num4 && num2 == num5 && num3 == num6)
                    num10 += 0.5f;

                if (num == num7 && num2 == num8 && num3 == num9)
                    num10 += 0.5f;

                Vector2 spinningpoint = new Vector2(self.width / 2 + 8 * self.direction, 2f);
                if (self.fullRotation != 0f)
                    spinningpoint = spinningpoint.RotatedBy(self.fullRotation, self.fullRotationOrigin);

                int i = (int)(self.position.X + spinningpoint.X) / 16;
                int j = (int)(self.position.Y + spinningpoint.Y) / 16;
                Lighting.AddLight(i, j, num * num10, num2 * num10, num3 * num10);
            }

            if (num4 != 0f || num5 != 0f || num6 != 0f) {
                float num11 = 1f;
                if (num4 == num && num5 == num2 && num6 == num3)
                    num11 += 0.5f;

                if (num4 == num7 && num5 == num8 && num6 == num9)
                    num11 += 0.5f;

                Vector2 spinningpoint2 = new Vector2(self.width / 2 + 8, self.height / 2);
                if (self.fullRotation != 0f)
                    spinningpoint2 = spinningpoint2.RotatedBy(self.fullRotation, self.fullRotationOrigin);

                int i2 = (int)(self.position.X + spinningpoint2.X) / 16;
                int j2 = (int)(self.position.Y + spinningpoint2.Y) / 16;
                Lighting.AddLight(i2, j2, num4 * num11, num5 * num11, num6 * num11);
            }

            if (num7 != 0f || num8 != 0f || num9 != 0f) {
                float num12 = 1f;
                if (num7 == num4 && num8 == num5 && num9 == num6)
                    num12 += 0.5f;

                if (num7 == num && num8 == num2 && num9 == num3)
                    num12 += 0.5f;

                Vector2 spinningpoint3 = new Vector2(self.width / 2 + 8 * self.direction, (float)self.height * 0.75f);
                if (self.fullRotation != 0f)
                    spinningpoint3 = spinningpoint3.RotatedBy(self.fullRotation, self.fullRotationOrigin);

                int i3 = (int)(self.position.X + spinningpoint3.X) / 16;
                int j3 = (int)(self.position.Y + spinningpoint3.Y) / 16;
                Lighting.AddLight(i3, j3, num7 * num12, num8 * num12, num9 * num12);
            }
        }
    }

    public class DragonPlayer : ModPlayer {
        public bool dragonBurst;

        private bool startFlames;
        private int burstTimer;

        public override void ResetEffects()
            => dragonBurst = false;

        public override void PostHurt(Player.HurtInfo info) {
            if (dragonBurst && !startFlames) {
                startFlames = true;
                SoundEngine.PlaySound(SoundID.DD2_PhantomPhoenixShot with { Volume = 0.8f, MaxInstances = 3 }, Player.Center);
            }
        }

        public override void PostUpdate() {
            if (!dragonBurst) return;

            if (startFlames) {
                burstTimer++;
                Vector2 cursorPosition = new Vector2(Main.MouseWorld.X, Main.MouseWorld.Y - 40);
                Vector2 velocity = new Vector2(cursorPosition.X - Player.position.X, cursorPosition.Y - Player.position.Y);
                int xOffset = 5;
                Vector2 position = new Vector2(Player.direction > 0 ? Player.Center.X + xOffset : Player.Center.X - xOffset, Player.Center.Y - 5);
                velocity.Normalize();
                velocity *= 5.75f;
                float rotation = MathHelper.ToRadians(15);
                float projectilesCount = 5;
                ushort type = (ushort)ModContent.ProjectileType<ShadowflameBurst>();

                int damage = (int)Player.GetTotalDamage(DamageClass.Melee).ApplyTo(EternalHorror.CanEternalHorrorExistInAWorld ? 360 : 180);
                float knockBack = Player.GetTotalDamage(DamageClass.Melee).ApplyTo(2.5f);

                if (burstTimer % 5 == 0) {
                    for (int i = 0; i < projectilesCount; i++) {
                        Vector2 perturbedSpeed = velocity.RotatedBy(MathHelper.Lerp(-rotation, rotation, i / (projectilesCount))) * 1.15f;
                        Projectile.NewProjectile(Player.GetSource_Misc("Dragon Armor"), position, new Vector2(perturbedSpeed.X + Main.rand.NextFloat(-0.25f, 0.25f), perturbedSpeed.Y), type,
                            damage, knockBack, Player.whoAmI, 0, i);
                    }
                }
                if (velocity.X < 0.3f) Player.direction = -1;
                else Player.direction = 1;
            }

            if (burstTimer >= 30) {
                startFlames = false;
                burstTimer = 0;
            }
        }
    }
}