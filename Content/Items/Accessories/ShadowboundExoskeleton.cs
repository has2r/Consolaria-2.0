using Consolaria.Common.Particles;
using Consolaria.Content.NPCs.Bosses.EternalHorror;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Drawing;
using Terraria.GameContent.Prefixes;
using Terraria.Graphics.Renderers;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;

namespace Consolaria.Content.Items.Accessories {
    public class ShadowboundExoskeleton : ModItem {
        public static int ItemMeleeDamage => /*EternalHorror.CanEternalHorrorExistInAWorld ? 270 : */90;
        public override LocalizedText Tooltip 
            => base.Tooltip.WithFormatArgs(ItemMeleeDamage, Language.GetTextValue(Main.ReversedUpDownArmorSetBonuses ? "Key.DOWN" : "Key.UP"));

        public override void Load() {
            On_Item.GetPrefixCategories += On_Item_GetPrefixCategories;
        }

        private List<PrefixCategory> On_Item_GetPrefixCategories(On_Item.orig_GetPrefixCategories orig, Item self) {
            List<PrefixCategory> result = orig(self);
            if (self.type == ModContent.ItemType<ShadowboundExoskeleton>()) {
                result.Clear();
                result.Add(PrefixCategory.Accessory);
            }
            return result;
        }

        public override void SetStaticDefaults() {

        }

        public override void SetDefaults() {
            int width = 30; int height = width;
            Item.Size = new Vector2(width, height);

            Item.value = Item.sellPrice(gold: 4);
            Item.rare = ItemRarityID.Lime;

            Item.expert = true;

            Item.DamageType = DamageClass.Generic;
            Item.damage = ItemMeleeDamage;
            Item.knockBack = 13f;

            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                Item.rare = ItemRarityID.Red;

                Item.damage = 270;
                Item.knockBack = 18f;

                Item.crit = 25;

                Item.value = Item.sellPrice(gold: 12);
            }

            Item.accessory = true;
        }

        //public override void ModifyTooltips(List<TooltipLine> tooltips) {
        //    Player localPlayer = Main.LocalPlayer;

        //    int index = tooltips.FindIndex(x => x.Name == "Tooltip0");
        //    if (index != -1) {
        //        tooltips[index].Text = tooltips[index].Text.Replace("90", (90 * player);
        //    }
        //}

        public override void UpdateAccessory(Player player, bool hideVisual) {
            player.GetModPlayer<RocketJumpPlayer>().ocramJump = true;

            UpdateInventory(player);
        }

        public override void UpdateVanity(Player player) {
            UpdateInventory(player);
        }

        public override void UpdateInventory(Player player) {
            if (Item.rare == ItemRarityID.Red || !EternalHorror.CanEternalHorrorExistInAWorld) {
                return;
            }
            int type = Item.type;
            Helper.ChangeItemType(Item, ModContent.ItemType<ShadowboundExoskeleton>());
            //Helper.AfterItemSwap(type, Item.type);
        }
    }

    internal class RocketJumpPlayer : ModPlayer {
        public bool ocramJump;

        private readonly float rocketJumpKnockBack = 6f;

        private bool rocketJumped;
        private int rocketTimer, rocketCooldown;

        private int _hitCooldown;

        public override void ResetEffects()
            => ocramJump = false;

        public override void UpdateEquips() {
            if (_hitCooldown > 0) {
                _hitCooldown--;
                if (EternalHorror.CanEternalHorrorExistInAWorld) {
                    _hitCooldown--;
                }
            }

            if (ocramJump) {
                if (rocketTimer > 0/* && ((Player.gravDir == 1f && Player.velocity.Y < 0f) || (Player.gravDir == -1f && Player.velocity.Y > 0f))*/) {
                    Player.noFallDmg = true;

                    if (_hitCooldown <= 0) {
                        Rectangle rectangle = new Rectangle((int)((double)Player.position.X + (double)Player.velocity.X * 0.5 - 4.0), (int)((double)Player.position.Y + (double)Player.velocity.Y * 0.5 - 4.0), Player.width + 8, Player.height + 8);
                        rectangle.Inflate(8 * 3, 8 * 3);
                        for (int i = 0; i < 200; i++) {
                            NPC nPC = Main.npc[i];
                            if (!nPC.active || nPC.dontTakeDamage || nPC.friendly || (nPC.aiStyle == 112 && !(nPC.ai[2] <= 1f)) || !Player.CanNPCBeHitByPlayerOrPlayerProjectile(nPC))
                                continue;

                            Rectangle rect = nPC.getRect();
                            if (rectangle.Intersects(rect) && (nPC.noTileCollide || Player.CanHit(nPC))) {
                                /*
                                float num = 30f * meleeDamage;
                                float num2 = 9f;
                                */
                                float num = Player.GetTotalDamage(DamageClass.Generic).ApplyTo(EternalHorror.CanEternalHorrorExistInAWorld ? 270 : 90);
                                float num2 = Player.GetTotalKnockback(DamageClass.Generic).ApplyTo(EternalHorror.CanEternalHorrorExistInAWorld ? 18f : 13f);
                                bool crit = false;

                                // Knockback glove and buff moved to UpdateEquips and Update
                                /*
                                if (kbGlove)
                                    num2 *= 2f;

                                if (kbBuff)
                                    num2 *= 1.5f;
                                */

                                if (Main.rand.Next(100) < (Player.GetTotalCritChance(DamageClass.Generic) + (EternalHorror.CanEternalHorrorExistInAWorld ? 25 : 0)))
                                    crit = true;

                                int num3 = Player.direction;
                                if (Player.velocity.X < 0f)
                                    num3 = -1;

                                if (Player.velocity.X > 0f)
                                    num3 = 1;

                                if (Player.whoAmI == Main.myPlayer)
                                    Player.ApplyDamageToNPC(nPC, (int)num, num2, num3, crit, DamageClass.Generic);

                                //eocDash = 10;
                                //dashDelay = 30;
                                //Player.velocity.X = -num3 * 9;
                                //Player.velocity.Y = -4f;
                                Player.GiveImmuneTimeForCollisionAttack(Player.longInvince ? 60 : 30);
                                //eocHit = i;
                                _hitCooldown = 5;
                            }
                        }
                    }

                    if (Player.gravDir == -1f) Player.height = -6;
                    if (Main.netMode != NetmodeID.Server) {
                        float size = (Player.jump / 50f + 1f) / 2f;
                        for (int i = 0; i < 2; i++) {
                            int getDustType() => Main.rand.NextBool() ? DustID.Shadowflame : Main.rand.NextBool(3) ? DustID.CorruptTorch : DustID.DemonTorch;
                            if (Main.rand.Next(3) == 0) {
                                var dust = Dust.NewDust(new Vector2(Player.position.X, Player.position.Y + (Player.height / 2)), Player.width, 19, getDustType(), Player.velocity.X * 0.3f, Player.velocity.Y * 0.3f, 100, default, 1.75f * size);
                                Main.dust[dust].velocity *= 0.5f * size;
                                Main.dust[dust].fadeIn = ((0.3f + Main.rand.NextFloat() * 0.15f) + 2f) * size;
                                Main.dust[dust].velocity += Main.rand.NextVector2Circular(2f, 2f);
                                Main.dust[dust].noGravity = true;
                                //Main.dust[dust].velocity.Y -= 2f * Main.rand.NextFloatDirection();
                            }
                            if (Main.rand.Next(3) == 0) {
                                var dust2 = Dust.NewDust(new Vector2(Player.position.X, Player.position.Y + Player.height / 2), Player.width, 32, getDustType(), Player.velocity.X * 0.3f, Player.velocity.Y * 0.3f, 120, default, 1.75f * size);
                                Main.dust[dust2].velocity *= 0.5f * size;
                                Main.dust[dust2].fadeIn = ((0.3f + Main.rand.NextFloat() * 0.15f) + 2f) * size;
                                Main.dust[dust2].noGravity = true;
                                Main.dust[dust2].velocity += Main.rand.NextVector2Circular(2f, 2f);
                                //Main.dust[dust2].velocity.Y -= 2f * Main.rand.NextFloatDirection();
                            }
                        }
                    }
                }
                if (rocketCooldown > 50) {
                    rocketJumped = false;
                    rocketCooldown = 0;
                }

                if (rocketJumped) {
                    rocketTimer++;
                    rocketCooldown++;
                    if (EternalHorror.CanEternalHorrorExistInAWorld) {
                        rocketTimer++;
                        rocketCooldown++;
                        rocketTimer++;
                        rocketCooldown++;
                    }
                }
                else rocketTimer = 0;
            }
        }

        public void DoRocketJump(bool down = false) {
            if (rocketJumped)
                return;

            if (EternalHorror.CanEternalHorrorExistInAWorld) {
                Player.wingTime = Player.wingTimeMax;
            }

            Vector2 dustPos = new(Player.position.X, Player.position.Y + Player.height / 2);
            Player.velocity.Y = -18 * (down ? -1 : 1);

            Player.gravity *= 0f;

            Spawn_DeadCellsDownDashExplosion(Player, new ParticleOrchestraSettings() {
                PositionInWorld = Player.GetPlayerCorePoint(),
                MovementVector = Player.velocity
            });

            if (Main.netMode != NetmodeID.Server) {
                for (int i = 0; i < 30; i++) {
                    int getDustType() => Main.rand.NextBool(3) ? DustID.Shadowflame : Main.rand.NextBool(3) ? DustID.CorruptTorch : DustID.DemonTorch;
                    int dust = Dust.NewDust(dustPos, Player.width, 4, getDustType(), 0f, -1.5f, 100, default, 1.25f);
                    Main.dust[dust].noGravity = true;
                    Main.dust[dust].velocity *= 4f;
                    Main.dust[dust].fadeIn = ((0.3f + Main.rand.NextFloat() * 0.15f) + 1f);
                    dust = Dust.NewDust(dustPos, Player.width, 4, getDustType(), 0f, -1.5f, 50, default, 1.5f);
                    Main.dust[dust].velocity *= 2.5f;
                    if (Main.dust[dust].position != Player.Center)
                        Main.dust[dust].velocity = Player.DirectionTo(Main.dust[dust].position).RotatedBy(MathHelper.PiOver4 * Main.rand.NextFloatDirection()) * 5f;
                    Main.dust[dust].fadeIn = ((0.3f + Main.rand.NextFloat() * 0.15f) + 1f);
                    if (Main.rand.NextBool()) {
                        Main.dust[dust].noGravity = true;
                    }
                    //else {
                    //    Main.dust[dust].noLightEmittence = Main.dust[dust].noLight = true;
                    //}
                }
                for (int g = 0; g < 6; g++) {
                    int goreIndex = Gore.NewGore(Player.GetSource_Misc("Rocket_Jump"), dustPos, default, Main.rand.Next(61, 64), 1f);
                    Main.gore[goreIndex].GetAlpha(new Color(75, 0, 130, 100));
                }
            }

            //for (int _npc = 0; _npc < Main.maxNPCs; _npc++) {
            //    NPC npc = Main.npc[_npc];
            //    if (npc.CanBeChasedBy() && npc.Distance(Player.position) <= 120) {
            //        npc.SimpleStrikeNPC(ShadowboundExoskeleton.ItemMeleeDamage, Player.direction, false, rocketJumpKnockBack, DamageClass.Melee, false, 0, false);
            //        npc.AddBuff(BuffID.ShadowFlame, EternalHorror.CanEternalHorrorExistInAWorld ? 360 : 180);
            //    }
            //}

            SoundEngine.PlaySound(SoundID.Item14 with { Pitch = 0.1f, Volume = 0.7f }, Player.position);
            rocketJumped = true;
        }

        private static void Spawn_DeadCellsDownDashExplosion(Player player, ParticleOrchestraSettings settings) {
            //IL_0017: Unknown result type (might be due to invalid IL or missing references)
            Vector2 positionInWorld = settings.PositionInWorld;
            //SoundEngine.PlayTrackedSound(SoundID.DD2_MonkStaffGroundImpact, positionInWorld);
            float x = settings.MovementVector.X;
            Point point = (positionInWorld + new Vector2(0f - x, -160f)).ToTileCoordinates();
            Point point2 = (positionInWorld + new Vector2(x, 160f)).ToTileCoordinates();
            int num = point.X / 2 + point2.X / 2;
            int num2 = (int)x / 2;
            bool flag = settings.UniqueInfoPiece == 1;
            flag = true;
            float num3 = (flag ? 0.675f : 0.55f);
            float num4 = (flag ? 2f : 1f);
            float num5 = (flag ? 3f : 2f);
            for (int i = 0; i < 40; i++) {
                Vector2 value = Main.rand.NextVector2Circular(5f, 3f);
                if (value.Y > 0f) {
                    value.Y *= -1f;
                }
                if (flag) {
                    value *= 1.5f;
                }
                Dust dust = Dust.CloneDust(Dust.NewDustPerfect(positionInWorld + Main.rand.NextVector2Circular(10f, 0f), 306, value, 0, 
                    Main.hslToRgb(num3 + 0.1f, 1f, 0.5f), 1.9f + 0.8f * Main.rand.NextFloat()));
                dust.scale -= 0.6f;
                dust.color = Color.White;
            }
            float num6 = 40f;
            int num7 = 3;

            int num8 = 10;

            if (!Main.dedServ) {
                for (int i = 0; i < num8; i++) {
                    if (num8 > 0 && Main.rand.Next(3) != 0) {
                        //float num9 = (float)Math.Abs(num - j) / (num6 / 2f);
                        float num9 = 1f;

                        //Gore gore = Gore.NewGoreDirect(player.GetSource_FromThis(), positionInWorld, Vector2.Zero, 61 + Main.rand.Next(3), 1f - (float)num7 * 0.15f + num9 * 0.5f);
                        //gore.velocity.Y -= 0.1f + (float)num7 * 0.5f + num9 * (float)num7 * 1f;
                        //gore.velocity.Y *= Main.rand.NextFloat();
                        ////gore.position = new Vector2(j * 16 + 20, k * 16);

                        PrettySparkleParticle prettySparkleParticle = ParticlePools.PrettySparkleParticlePool.RequestParticle();
                        int num10 = Main.rand.Next(20, 40);
                        prettySparkleParticle.ColorTint = Main.hslToRgb(num3 + 0.1f * Main.rand.NextFloat(), 1f, 0.5f, 0);
                        float maxOffsetX = 100f;
                        prettySparkleParticle.LocalPosition = positionInWorld + new Vector2(Main.rand.NextFloatDirection() * maxOffsetX, 0f);
                        prettySparkleParticle.Rotation = (float)Math.PI / 2f;
                        prettySparkleParticle.Scale = new Vector2(num4 + Main.rand.NextFloat() * num5, 0.7f + Main.rand.NextFloat() * 0.7f);
                        prettySparkleParticle.Scale *= 1f - MathF.Abs(prettySparkleParticle.LocalPosition.X - positionInWorld.X) / 100f;
                        prettySparkleParticle.Scale *= 2f;
                        prettySparkleParticle.Velocity = new Vector2(0f, settings.MovementVector.Y / Main.rand.NextFloat(2f, 4f));
                        prettySparkleParticle.FadeInNormalizedTime = 0.1f;
                        prettySparkleParticle.FadeOutNormalizedTime = 0.95f;
                        prettySparkleParticle.TimeToLive = num10;
                        prettySparkleParticle.FadeOutEnd = num10;
                        prettySparkleParticle.FadeInEnd = num10 / 2;
                        prettySparkleParticle.FadeOutStart = num10 / 2;
                        prettySparkleParticle.AdditiveAmount = 0.35f;
                        prettySparkleParticle.DrawVerticalAxis = false;
                        Main.ParticleSystem_World_OverPlayers.Add(prettySparkleParticle);
                    }
                }
            }

            //for (int j = point.X; j <= point2.X; j++) {
            //    for (int k = point.Y; k <= point2.Y; k++) {
            //        if (Vector2.Distance(positionInWorld, new Vector2(j * 16, k * 16)) > (float)num2) {
            //            continue;
            //        }
            //        Tile tileSafely = Framing.GetTileSafely(j, k);
            //        if (!tileSafely.active() || !Main.tileSolid[tileSafely.type] || (Main.tileSolidTop[tileSafely.type] && tileSafely.frameY != 0) || (Main.tileFrameImportant[tileSafely.type] && !Main.tileSolidTop[tileSafely.type])) {
            //            continue;
            //        }
            //        Tile tileSafely2 = Framing.GetTileSafely(j, k - 1);
            //        if (tileSafely2.active() && Main.tileSolid[tileSafely2.type] && !Main.tileSolidTop[tileSafely2.type]) {
            //            continue;
            //        }
            //        int num8 = WorldGen.KillTile_GetTileDustAmount(fail: true, tileSafely);
            //        for (int l = 0; l < num8; l++) {
            //            Dust obj = Main.dust[WorldGen.KillTile_MakeTileDust(j, k, tileSafely)];
            //            obj.velocity.Y -= 3f + (float)num7 * 1.5f;
            //            obj.velocity.Y *= Main.rand.NextFloat();
            //            obj.velocity.Y *= 0.75f;
            //            obj.scale += (float)num7 * 0.03f;
            //        }
            //        if (num7 >= 2) {
            //            for (int m = 0; m < num8 - 1; m++) {
            //                Dust obj2 = Main.dust[WorldGen.KillTile_MakeTileDust(j, k, tileSafely)];
            //                obj2.velocity.Y -= 1f + (float)num7;
            //                obj2.velocity.Y *= Main.rand.NextFloat();
            //                obj2.velocity.Y *= 0.75f;
            //            }
            //        }
            //        if (num8 > 0 && Main.rand.Next(3) != 0) {
            //            float num9 = (float)Math.Abs(num - j) / (num6 / 2f);
            //            Gore gore = Gore.NewGoreDirect(positionInWorld, Vector2.Zero, 61 + Main.rand.Next(3), 1f - (float)num7 * 0.15f + num9 * 0.5f);
            //            gore.velocity.Y -= 0.1f + (float)num7 * 0.5f + num9 * (float)num7 * 1f;
            //            gore.velocity.Y *= Main.rand.NextFloat();
            //            gore.position = new Vector2(j * 16 + 20, k * 16);
            //            PrettySparkleParticle prettySparkleParticle = _poolPrettySparkle.RequestParticle();
            //            int num10 = Main.rand.Next(20, 40);
            //            prettySparkleParticle.ColorTint = Main.hslToRgb(num3 + 0.1f * Main.rand.NextFloat(), 1f, 0.5f, 0);
            //            prettySparkleParticle.LocalPosition = gore.position;
            //            prettySparkleParticle.Rotation = (float)Math.PI / 2f;
            //            prettySparkleParticle.Scale = new Vector2(num4 + Main.rand.NextFloat() * num5, 0.7f + Main.rand.NextFloat() * 0.7f);
            //            prettySparkleParticle.Velocity = new Vector2(0f, -2f);
            //            prettySparkleParticle.FadeInNormalizedTime = 0.1f;
            //            prettySparkleParticle.FadeOutNormalizedTime = 0.95f;
            //            prettySparkleParticle.TimeToLive = num10;
            //            prettySparkleParticle.FadeOutEnd = num10;
            //            prettySparkleParticle.FadeInEnd = num10 / 2;
            //            prettySparkleParticle.FadeOutStart = num10 / 2;
            //            prettySparkleParticle.AdditiveAmount = 0.35f;
            //            prettySparkleParticle.DrawVerticalAxis = false;
            //            Main.ParticleSystem_World_OverPlayers.Add(prettySparkleParticle);
            //        }
            //    }
            //}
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
            int inputKey = 1;
            if (Main.ReversedUpDownArmorSetBonuses)
                inputKey = 0;
            bool down = keyDir == (inputKey == 0 ? 1 : 0);
            //if (!EternalHorror.CanEternalHorrorExistInAWorld)
            {
                down = false;
            }
            if (keyDir == inputKey || down) {
                if (ocramJump) {
                    DoRocketJump(down);

                    if (Helper.IsClient()) {
                        ModPacket packet = Mod.GetPacket();
                        packet.Write((byte)Consolaria.MessageType.ExoJump);
                        packet.Write((byte)Player.whoAmI);
                        packet.Send();
                    }
                }
            }
        }
    }
}