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

namespace Consolaria.Content.Items.Armor.Magic {
    [AutoloadEquip(EquipType.Head)]
    public class PhantasmalHeadgear : ModItem {
        public override Color? GetAlpha(Color lightColor) {
            return EternalHorror.CanEternalHorrorExistInAWorld ? Color.Lerp(Item.GetDefaultAlpha(lightColor), new Color(255, 255, 255, 200), 0.5f) : base.GetAlpha(lightColor);
        }

        public static LocalizedText SetBonusText {
            get; private set;
        }

        public override void SetStaticDefaults() {
            ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<AncientPhantasmalHeadgear>();
            SetBonusText = this.GetLocalization("SetBonus");
        }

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
            Helper.ReplaceWithLegendaryOcramTooltip<PhantasmalHeadgear>(tooltips);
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

            Helper.ReplaceWithLegendaryOcramVariant<PhantasmalHeadgear>(Item);
        }

        public override void UpdateVanity(Player player) {
            Helper.ReplaceWithLegendaryOcramVariant<PhantasmalHeadgear>(Item);
        }

        public override void UpdateInventory(Player player) {
            Helper.ReplaceWithLegendaryOcramVariant<PhantasmalHeadgear>(Item);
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
            player.setBonus = SetBonusText.ToString();
            player.GetModPlayer<SpectralPlayer>().spectralGuard = true;
        }

        public override void Load() {
            On_Player.UpdateArmorLights += On_Player_UpdateArmorLights;
            On_PlayerDrawSet.BoringSetup_End += On_PlayerDrawSet_BoringSetup_End;
        }

        private void On_PlayerDrawSet_BoringSetup_End(On_PlayerDrawSet.orig_BoringSetup_End orig, ref PlayerDrawSet self) {
            int num4 = 3;

            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                if (self.drawPlayer.head == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(PhantasmalHeadgear), EquipType.Head) ||
                self.drawPlayer.head == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(AncientPhantasmalHeadgear), EquipType.Head)) {
                    byte b10 = (byte)(62.5f * (float)(1 + num4));
                    self.colorArmorHead = self.drawPlayer.GetImmuneAlphaPure(new Color(b10, b10, b10, 255), self.shadow);
                }

                if (self.drawPlayer.body == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(PhantasmalRobe), EquipType.Body) ||
                    self.drawPlayer.body == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(AncientPhantasmalRobe), EquipType.Body)) {
                    byte b10 = (byte)(62.5f * (float)(1 + num4));
                    self.colorArmorBody = self.drawPlayer.GetImmuneAlphaPure(new Color(b10, b10, b10, 255), self.shadow);
                }

                if (self.drawPlayer.legs == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(PhantasmalSubligar), EquipType.Legs) ||
                    self.drawPlayer.body == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(AncientPhantasmalSubligar), EquipType.Legs)) {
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

            Vector3 color = new Color(192, 131, 215).ToVector3() * MathHelper.Lerp(0.333f, 0.5f, 0.5f * 0.625f);
            float num = 0f;
            float num2 = 0f;
            float num3 = 0f;
            if (self.head == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(PhantasmalHeadgear), EquipType.Head) ||
                self.head == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(AncientPhantasmalHeadgear), EquipType.Head)) {
                num = color.X;
                num2 = color.Y;
                num3 = color.Z;
            }

            float num4 = 0f;
            float num5 = 0f;
            float num6 = 0f;
            if (self.body == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(PhantasmalRobe), EquipType.Body) ||
                self.body == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(AncientPhantasmalRobe), EquipType.Body)) {
                num4 = color.X;
                num5 = color.Y;
                num6 = color.Z;
            }

            float num7 = 0f;
            float num8 = 0f;
            float num9 = 0f;
            if (self.legs == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(PhantasmalSubligar), EquipType.Legs) ||
                self.body == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(AncientPhantasmalSubligar), EquipType.Legs)) {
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

    internal class SpectralPlayer : ModPlayer {
        public bool spectralGuard;
        public int absorptionRadius => /*EternalHorror.CanEternalHorrorExistInAWorld ? 600 :*/ 300;

        private bool spectralAura;
        private int absorptionDelay;

        public override void ResetEffects()
            => spectralGuard = false;

        public override void PreUpdate() {
            if (!spectralGuard) return;

            int count =/* EternalHorror.CanEternalHorrorExistInAWorld ? 6 : */3;

            if (Player.ownedProjectileCounts[ModContent.ProjectileType<SpectralSpirit>()] >= count)
                spectralAura = true;
            else spectralAura = false;

            if (Player.statMana < Player.statManaMax2 * 0.75f)
            {
                if (!spectralAura && Player.whoAmI == Main.myPlayer) {
                    int randomPosition = Main.rand.Next(-20, 21);
                    for (int i = 0; i < count; i++)
                        Projectile.NewProjectile(Player.GetSource_Misc("Spectral Armor"), Player.MountedCenter.X + randomPosition, Player.MountedCenter.Y + randomPosition, 0f, 0f, ModContent.ProjectileType<SpectralSpirit>(), 0, 0f, 
                            Player.whoAmI, 1f * i, 0);
                    SoundEngine.PlaySound(SoundID.DD2_BookStaffCast, Player.Center);
                }
            }
            if (absorptionDelay > 0) absorptionDelay--;
            if (spectralAura && absorptionDelay <= 0 && Player.statMana < Player.statManaMax2 && Player.whoAmI == Main.myPlayer) {
                for (int _findNPC = 0; _findNPC < Main.npc.Length; _findNPC++) {
                    NPC npc = Main.npc[_findNPC];
                    if (npc.CanBeChasedBy() && Vector2.Distance(Player.Center, npc.Center) < absorptionRadius) {
                        Projectile.NewProjectile(Player.GetSource_Misc("Spectral Armor"), npc.Center.X, npc.Center.Y, 0f, 0f, ModContent.ProjectileType<ManaDrain>(), 0, 0f, Player.whoAmI);
                        absorptionDelay = 20;
                    }
                }
            }
        }
    }
}