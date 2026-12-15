using Consolaria.Content.Items.Armor.Magic;
using Consolaria.Content.NPCs.Bosses.EternalHorror;
using Consolaria.Content.Projectiles.Friendly;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Graphics;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Consolaria.Content.Items.Armor.Ranged {
    [AutoloadEquip(EquipType.Head)]
    public class TitanHelmet : ModItem {
        public override Color? GetAlpha(Color lightColor) {
            return EternalHorror.CanEternalHorrorExistInAWorld ? Color.Lerp(Item.GetDefaultAlpha(lightColor), new Color(255, 255, 255, 200), 0.5f) : base.GetAlpha(lightColor);
        }

        public static Lazy<Asset<Texture2D>> helmetGlowmask;
        public override void Unload() => helmetGlowmask = null;

        public static LocalizedText SetBonusText {
            get; private set;
        }

        public override void SetStaticDefaults() {
            ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<AncientTitanHelmet>();
            SetBonusText = this.GetLocalization("SetBonus");

            if (!Main.dedServ) {
                helmetGlowmask = new(() => ModContent.Request<Texture2D>(Texture + "_Glow"));
                HeadGlowmask.RegisterData(Item.headSlot, new DrawLayerData() {
                    Texture = ModContent.Request<Texture2D>(Texture + "_Head_Glow")
                });
            }
        }

        public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI)
            => Item.BasicInWorldGlowmask(spriteBatch, helmetGlowmask.Value.Value, new Color(255, 255, 255, 0) * 0.8f, rotation, scale);

        public override void SetDefaults() {
            int width = 30; int height = 26;
            Item.Size = new Vector2(width, height);

            Item.value = Item.sellPrice(gold: 6, silver: 40);
            Item.rare = ItemRarityID.Lime;

            Item.defense = 14;

            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                Item.rare = ItemRarityID.Red;

                Item.defense = 21;

                Item.value = Item.sellPrice(gold: 19, silver: 20);
            }
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips) {
            Helper.ReplaceWithLegendaryOcramTooltip<TitanHelmet>(tooltips);
        }

        public override void UpdateEquip(Player player) {
            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                player.GetCritChance(DamageClass.Ranged) += 15;
                player.GetDamage(DamageClass.Ranged) += 0.15f;
            }
            else {
                player.GetCritChance(DamageClass.Ranged) += 10;
                player.GetDamage(DamageClass.Ranged) += 0.1f;
            }

            Helper.ReplaceWithLegendaryOcramVariant<TitanHelmet>(Item);
        }

        public override void UpdateVanity(Player player) {
            Helper.ReplaceWithLegendaryOcramVariant<TitanHelmet>(Item);
        }

        public override void UpdateInventory(Player player) {
            Helper.ReplaceWithLegendaryOcramVariant<TitanHelmet>(Item);
        }

        public override bool IsArmorSet(Item head, Item body, Item legs)
            => (body.type == ModContent.ItemType<TitanMail>() || body.type == ModContent.ItemType<AncientTitanMail>())
            && (legs.type == ModContent.ItemType<TitanLeggings>() || legs.type == ModContent.ItemType<AncientTitanLeggings>());

        public override void ArmorSetShadows(Player player) {
            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                player.armorEffectDrawShadow = true;
                player.armorEffectDrawOutlinesForbidden = true;
            }
            else {
                player.armorEffectDrawOutlinesForbidden = true;
            }
        }

        public override void UpdateArmorSet(Player player) {
            player.setBonus = Language.GetText("Mods.Consolaria.Items.TitanHelmet.SetBonus").WithFormatArgs(Helper.ArmorSetBonusKey).Value;
            player.GetModPlayer<TitanPlayer>().titanPower = true;
        }

        public override void Load() {
            On_Player.UpdateArmorLights += On_Player_UpdateArmorLights;
            On_PlayerDrawSet.BoringSetup_End += On_PlayerDrawSet_BoringSetup_End;
        }

        private void On_PlayerDrawSet_BoringSetup_End(On_PlayerDrawSet.orig_BoringSetup_End orig, ref PlayerDrawSet self) {
            int num4 = 3;

            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                if (self.drawPlayer.head == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(TitanHelmet), EquipType.Head) ||
                self.drawPlayer.head == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(AncientTitanHelmet), EquipType.Head)) {
                    byte b10 = (byte)(62.5f * (float)(1 + num4));
                    self.colorArmorHead = self.drawPlayer.GetImmuneAlphaPure(new Color(b10, b10, b10, 255), self.shadow);
                }

                if (self.drawPlayer.body == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(TitanMail), EquipType.Body) ||
                    self.drawPlayer.body == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(AncientTitanMail), EquipType.Body)) {
                    byte b10 = (byte)(62.5f * (float)(1 + num4));
                    self.colorArmorBody = self.drawPlayer.GetImmuneAlphaPure(new Color(b10, b10, b10, 255), self.shadow);
                }

                if (self.drawPlayer.legs == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(TitanLeggings), EquipType.Legs) ||
                    self.drawPlayer.body == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(AncientTitanLeggings), EquipType.Legs)) {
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

            Vector3 color = new Color(185, 227, 236).ToVector3() * MathHelper.Lerp(0.333f, 0.5f, 0.5f * 0.625f);
            float num = 0f;
            float num2 = 0f;
            float num3 = 0f;
            if (self.head == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(TitanHelmet), EquipType.Head) ||
                self.head == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(AncientTitanHelmet), EquipType.Head)) {
                num = color.X;
                num2 = color.Y;
                num3 = color.Z;
            }

            float num4 = 0f;
            float num5 = 0f;
            float num6 = 0f;
            if (self.body == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(TitanMail), EquipType.Body) ||
                self.body == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(AncientTitanMail), EquipType.Body)) {
                num4 = color.X;
                num5 = color.Y;
                num6 = color.Z;
            }

            float num7 = 0f;
            float num8 = 0f;
            float num9 = 0f;
            if (self.legs == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(TitanLeggings), EquipType.Legs) ||
                self.body == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(AncientTitanLeggings), EquipType.Legs)) {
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

    internal class TitanPlayer : ModPlayer {
        private static float OPACITYTO => 31f;

        public bool titanPower, titanPower2;
        public float newMaxFallSpeed;

        public float TitanPlayerCopyOpacityValue;

        public float TitanPlayerCopyOpacity => (TitanPlayerCopyOpacityValue - 1f) / (OPACITYTO - 1f);

        public int titanBlastTimer;
        public readonly int titanBlastTimerLimit = 300;

        public override void SaveData(TagCompound tag) {
            tag.Add("titanPower", titanPower);
            tag.Add("titanPower2", titanPower2);
        }

        public override void LoadData(TagCompound tag) {
            titanPower = tag.GetBool("titanPower");
            titanPower2 = tag.GetBool("titanPower2");
        }

        public void ReceivePlayerSync(BinaryReader reader) {
            titanPower2 = reader.ReadBoolean();
        }

        public override void CopyClientState(ModPlayer targetCopy) {
            TitanPlayer clone = targetCopy as TitanPlayer;
            clone.titanPower2 = titanPower2;
        }

        public override void SyncPlayer(int toWho, int fromWho, bool newPlayer) {
            ModPacket packet = Mod.GetPacket();
            packet.Write((byte)Consolaria.MessageType.TitanPower);
            packet.Write((byte)Player.whoAmI);
            packet.Write(titanPower2);
            packet.Send(toWho, fromWho);
        }

        public override void SendClientChanges(ModPlayer clientPlayer) {
            TitanPlayer clone = (TitanPlayer)clientPlayer;

            if (titanPower2 != clone.titanPower2)
                SyncPlayer(toWho: -1, fromWho: Main.myPlayer, newPlayer: false);
        }

        public override void SetControls() {
            for (int i = 0; i < 4; i++) {
                bool JustPressed = false;
                switch (i) {
                    case 0:
                        JustPressed = (Player.controlDown && Player.releaseDown);
                        break;
                    case 1:
                        JustPressed = (Player.controlUp && Player.releaseUp);
                        break;
                }
                if (JustPressed && Player.doubleTapCardinalTimer[i] > 0 && JustPressed && Player.doubleTapCardinalTimer[i] < 15)
                    KeyDoubleTap(i);
            }
        }

        private void KeyDoubleTap(int keyDir) {
            int inputKey = 0;
            if (Main.ReversedUpDownArmorSetBonuses)
                inputKey = 1;
            if (keyDir == inputKey) {
                if (titanPower) {
                    titanPower2 = !titanPower2;
                    SoundStyle style = new($"{nameof(Consolaria)}/Assets/Sounds/TitanBlastReload");
                    SoundEngine.PlaySound(style with { Volume = 0.3f, Pitch = !titanPower2 ? 0.35f : -0.35f }, Player.Center);
                }
            }
        }

        public override void Initialize()
           => titanBlastTimer = titanBlastTimerLimit;

        public override void ResetEffects()
           => titanPower = false;

        public override void PostUpdateEquips() {
            if (titanPower2 && !titanPower) {
                titanPower2 = false;
            }

            if (TitanPlayerCopyOpacityValue > 0f) {
                TitanPlayerCopyOpacityValue = Helper.Approach(TitanPlayerCopyOpacityValue, OPACITYTO, 1f);
            }

            if (!titanPower || titanPower2) return;

            if (titanBlastTimer == titanBlastTimerLimit) {
                newMaxFallSpeed = 24;
                TitanPlayerCopyOpacityValue = 0f;
            }
            if (newMaxFallSpeed > 0) newMaxFallSpeed -= 1;
            Player.maxFallSpeed += newMaxFallSpeed;

            if (titanBlastTimer == 30) {
                SoundStyle style = new($"{nameof(Consolaria)}/Assets/Sounds/TitanBlastReload");
                SoundEngine.PlaySound(style with { Volume = 0.3f, PitchRange = (-0.25f, 0.25f) }, Player.Center);
            }
            if (titanBlastTimer > 0) {
                titanBlastTimer--;
                if (EternalHorror.CanEternalHorrorExistInAWorld) {
                    titanBlastTimer--;
                    titanBlastTimer--;
                }
            }
            if (titanBlastTimer < 0) {
                titanBlastTimer = 0;
            }

            if (titanBlastTimer <= 0 && (TitanPlayerCopyOpacityValue <= 0f)) {
                TitanPlayerCopyOpacityValue = 1f;
            }
        }

        private static bool _isDrawingTitanCopy;

        public override void TransformDrawData(ref PlayerDrawSet drawInfo) {
            if (_isDrawingTitanCopy) {
                for (int i = 0; i < drawInfo.DrawDataCache.Count; i++) {
                    DrawData value = drawInfo.DrawDataCache[i];
                    value.color = value.color.MultiplyRGBA(new Color(255, 168, 53).MultiplyAlpha(0.375f));
                    drawInfo.DrawDataCache[i] = value;
                }
            }
        }

        public override void DrawPlayer(Camera camera) {
            TitanPlayer modPlayer = Player.GetModPlayer<TitanPlayer>();

            if (modPlayer.TitanPlayerCopyOpacity > 0f) {
                _isDrawingTitanCopy = true;

                //Vector2 vector2 = Player.position;
                //float factor = modPlayer.TitanPlayerCopyOpacity;
                //Main.PlayerRenderer.DrawPlayer(camera, Player, vector2, Player.fullRotation, Player.fullRotationOrigin, factor, 1f + factor * 0.5f);
            }

            _isDrawingTitanCopy = false;
        }
    }

    internal class TitanArmorBonuses : GlobalItem {
        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
            TitanPlayer modPlayer = player.GetModPlayer<TitanPlayer>();
            ushort type2 = (ushort)ModContent.ProjectileType<TitanBlast>();

            if (modPlayer.titanPower2) {
                return base.Shoot(item, player, source, position, velocity, type, damage, knockback);
            }

            if (modPlayer.titanPower && player.ownedProjectileCounts[type2] < 1 && item.DamageType == DamageClass.Ranged &&
                modPlayer.titanBlastTimer == 0) {
                SoundEngine.PlaySound(SoundID.DD2_ExplosiveTrapExplode, player.Center);
                int blastDamage = damage * (EternalHorror.CanEternalHorrorExistInAWorld ? 3 : 2);
                //if (!EternalHorror.CanEternalHorrorExistInAWorld) {
                //    if (blastDamage > 500) blastDamage -= (blastDamage - 500) / 2;
                //}
                int proj = Projectile.NewProjectile(player.GetSource_ItemUse(item), player.Center, velocity, type2, blastDamage, 7.5f, player.whoAmI);
                //if (Main.netMode == NetmodeID.Server)
                //    NetMessage.SendData(MessageID.SyncProjectile, -1, -1, null, proj);
                modPlayer.titanBlastTimer = modPlayer.titanBlastTimerLimit;
            }
            return base.Shoot(item, player, source, position, velocity, type, damage, knockback);
        }

        public override bool CanConsumeAmmo(Item weapon, Item ammo, Player player) {
            float dontConsumeAmmoChance = 0f;
            if (weapon.useAmmo >= 0) {
                if (player.armor[0].type == ModContent.ItemType<TitanHelmet>() || player.armor[0].type == ModContent.ItemType<AncientTitanHelmet>())
                    dontConsumeAmmoChance += /*EternalHorror.CanEternalHorrorExistInAWorld ? 0.38f : */0.25f;
                if (player.armor[1].type == ModContent.ItemType<TitanMail>() || player.armor[1].type == ModContent.ItemType<AncientTitanMail>())
                    dontConsumeAmmoChance += /*EternalHorror.CanEternalHorrorExistInAWorld ? 0.30f : */0.2f;
                if (player.armor[2].type == ModContent.ItemType<TitanLeggings>() || player.armor[2].type == ModContent.ItemType<AncientTitanLeggings>())
                    dontConsumeAmmoChance += /*EternalHorror.CanEternalHorrorExistInAWorld ? 0.23f : */0.15f;
                return Main.rand.NextFloat() >= dontConsumeAmmoChance;
            }
            return true;
        }
    }
}