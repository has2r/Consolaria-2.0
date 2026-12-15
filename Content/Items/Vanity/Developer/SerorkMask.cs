using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using ReLogic.Content;

using System;

using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Creative;
using Terraria.Graphics.Renderers;
using Terraria.ID;
using Terraria.ModLoader;

namespace Consolaria.Content.Items.Vanity.Developer;

sealed class SerorkVisuals : ModSystem {
    internal static Asset<Texture2D> _maskGlowTexture1 = null!,
                                _maskGlowTexture2 = null!;
    internal static Asset<Texture2D> _helmetGlowTexture1 = null!;

    internal static Asset<Texture2D> _legsGlowTexture = null!,
                                    _legsGlowTexture2 = null!;

    internal static Asset<Texture2D> _bodyGlowTexture = null!,
                                    _bodyGlowTexture2 = null!;

    public override void SetStaticDefaults() {
        if (Main.dedServ) {
            return;
        }

        _maskGlowTexture1 = ModContent.Request<Texture2D>($"Consolaria/Content/Items/Vanity/Developer/{nameof(SerorkMask)}" + "_Head_Glow");
        _maskGlowTexture2 = ModContent.Request<Texture2D>($"Consolaria/Content/Items/Vanity/Developer/{nameof(SerorkMask)}" + "_Head_Glow2");

        _helmetGlowTexture1 = ModContent.Request<Texture2D>($"Consolaria/Content/Items/Vanity/Developer/{nameof(SerorkHelmet)}" + "_Head_Glow");

        _legsGlowTexture = ModContent.Request<Texture2D>($"Consolaria/Content/Items/Vanity/Developer/{nameof(SerorkGreaves)}" + "_Legs_Glow");
        _legsGlowTexture2 = ModContent.Request<Texture2D>($"Consolaria/Content/Items/Vanity/Developer/{nameof(SerorkGreaves)}" + "_Legs_Glow2");

        _bodyGlowTexture = ModContent.Request<Texture2D>($"Consolaria/Content/Items/Vanity/Developer/{nameof(SerorkBreastplate)}" + "_Body_Glow");
        _bodyGlowTexture2 = ModContent.Request<Texture2D>($"Consolaria/Content/Items/Vanity/Developer/{nameof(SerorkBreastplate)}" + "_Body_Glow2");
    }

    public static Color EffectGlowColor => Color.Lerp(Color.LightYellow, Color.LightBlue, Helper.Wave(0f, 1f, 5f, 0f));
    public static float GetEffectOpacity(Vector2 position, bool ignoreLighting) {
        float brightness = 1f - Ease.CubeOut(Lighting.GetColor(position.ToTileCoordinates()).ToVector3().Length() / 3f);
        if (ignoreLighting) {
            brightness = 0f;
        }
        return MathHelper.Lerp(0.375f, 0.75f, Ease.SineOut(Helper.Wave(0f, 1f, 0.25f, 0f)));
    }

    public sealed class SerorkVisualsHeadGlowing : PlayerDrawLayer {
        public override Position GetDefaultPosition() => new AfterParent(PlayerDrawLayers.Head);

        protected override void Draw(ref PlayerDrawSet drawInfo) {
            if (drawInfo.hideEntirePlayer) {
                return;
            }

            Player player = drawInfo.drawPlayer;
            if (player.dead || player.invis) {
                return;
            }
            DrawHeadGlowMask(ref drawInfo);
        }

        private static void DrawHeadGlowMask(ref PlayerDrawSet drawInfo) {
            Player player = drawInfo.drawPlayer;
            void drawself<T>(ref PlayerDrawSet drawInfo) where T : ModItem {
                bool mask = typeof(T).Name == nameof(SerorkMask);

                if (player.head == EquipLoader.GetEquipSlot(Consolaria.Instance, typeof(T).Name, EquipType.Head)) {
                    Texture2D glowMaskTexture = mask ? _maskGlowTexture1.Value : _helmetGlowTexture1.Value;
                    Color glowMaskColor = Color.White;
                    glowMaskColor = player.GetImmuneAlphaPure(glowMaskColor, drawInfo.shadow);
                    DrawData drawData = GetHeadGlowMask(ref drawInfo, glowMaskTexture, glowMaskColor);
                    var drawinfo = drawInfo;
                    glowMaskColor = Color.White;
                    glowMaskColor = drawinfo.drawPlayer.GetImmuneAlphaPure(glowMaskColor, (float)drawinfo.shadow);
                    drawData.color = glowMaskColor * 0.25f;
                    drawData.color = Color.Lerp(drawData.color, EffectGlowColor, 0.5f);
                    drawData.color.A = (byte)((float)(int)drawData.color.A * 0.375f);
                    var handler = drawinfo.drawPlayer.GetModPlayer<SerorkVisualsStorage>();
                    float num2 = handler.ghostFade2;
                    for (int l = 0; l < 4; l++) {
                        float num3;
                        float num4;
                        switch (l) {
                            default:
                                num3 = num2;
                                num4 = 0f;
                                break;
                            case 1:
                                num3 = 0f - num2;
                                num4 = 0f;
                                break;
                            case 2:
                                num3 = 0f;
                                num4 = num2;
                                break;
                            case 3:
                                num3 = 0f;
                                num4 = 0f - num2;
                                break;
                        }
                        drawData.position = new Vector2(drawData.position.X + num3, drawData.position.Y + num4);
                        drawData.shader = drawinfo.cHead;
                        drawData.color = drawinfo.drawPlayer.GetImmuneAlphaPure(drawData.color, (float)drawinfo.shadow) * GetEffectOpacity(drawInfo.drawPlayer.GetPlayerCorePoint(), drawInfo.drawPlayer.socialIgnoreLight);
                        drawinfo.DrawDataCache.Add(drawData);
                    }

                    if (mask) {
                        glowMaskTexture = _maskGlowTexture2.Value;
                        drawData = GetHeadGlowMask(ref drawInfo, glowMaskTexture, glowMaskColor);
                        glowMaskColor = Color.White * 0.9f;
                        glowMaskColor = drawinfo.drawPlayer.GetImmuneAlphaPure(glowMaskColor, (float)drawinfo.shadow) * GetEffectOpacity(drawInfo.drawPlayer.GetPlayerCorePoint(), drawInfo.drawPlayer.socialIgnoreLight);
                        drawData.color = glowMaskColor;
                        drawData.shader = drawinfo.cHead;
                        drawinfo.DrawDataCache.Add(drawData);
                    }
                }
            }
            drawself<SerorkMask>(ref drawInfo);
            drawself<SerorkHelmet>(ref drawInfo);
        }

        public static DrawData GetHeadGlowMask(ref PlayerDrawSet drawInfo, Texture2D glowMaskTexture, Color glowMaskColor) {
            Rectangle bodyFrame = drawInfo.drawPlayer.bodyFrame;
            bodyFrame.Width += 2;
            Vector2 helmetOffset = drawInfo.helmetOffset;
            if (drawInfo.drawPlayer.direction == -1) {
                helmetOffset.X -= 2f;
            }
            DrawData item = new(glowMaskTexture,
                helmetOffset + new Vector2((int)(drawInfo.Position.X - Main.screenPosition.X - (float)(drawInfo.drawPlayer.bodyFrame.Width / 2) +
                (float)(drawInfo.drawPlayer.width / 2)),
                (int)(drawInfo.Position.Y - Main.screenPosition.Y + (float)drawInfo.drawPlayer.height -
                (float)drawInfo.drawPlayer.bodyFrame.Height + 4f)) + drawInfo.drawPlayer.headPosition + drawInfo.headVect,
                bodyFrame, glowMaskColor, drawInfo.drawPlayer.headRotation, drawInfo.headVect, 1f, drawInfo.playerEffect) {
            };
            return item;
        }
    }

    private class SerorkVisualsLegsGlowing : PlayerDrawLayer {
        public override Position GetDefaultPosition() => new AfterParent(PlayerDrawLayers.Torso);

        protected override void Draw(ref PlayerDrawSet drawInfo) {
            if (drawInfo.hideEntirePlayer) {
                return;
            }

            Player player = drawInfo.drawPlayer;
            if (player.dead || player.invis) {
                return;
            }
            DrawArmorGlowMask(ref drawInfo);
        }

        private static void DrawArmorGlowMask(ref PlayerDrawSet drawInfo) {
            Player player = drawInfo.drawPlayer;
            if (player.legs == EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(SerorkGreaves), EquipType.Legs)) {
                Texture2D glowMaskTexture = _legsGlowTexture.Value;
                Vector2 drawPos = drawInfo.Position - Main.screenPosition + new Vector2(player.width / 2 - player.legFrame.Width / 2, player.height - player.legFrame.Height + 4f) + player.legPosition;
                Vector2 legsOffset = drawInfo.legsOffset;
                DrawData drawData = new(glowMaskTexture, drawPos.Floor() + legsOffset, player.legFrame, default, player.legRotation, legsOffset, 1f, drawInfo.playerEffect, 0);
                var drawinfo = drawInfo;
                Color glowMaskColor = Color.White;
                glowMaskColor = drawinfo.drawPlayer.GetImmuneAlphaPure(glowMaskColor, (float)drawinfo.shadow);
                drawData.color = glowMaskColor * 0.25f;
                drawData.color = Color.Lerp(drawData.color, EffectGlowColor, 0.5f);
                drawData.color.A = (byte)((float)(int)drawData.color.A * 0.375f);
                var handler = drawinfo.drawPlayer.GetModPlayer<SerorkVisualsStorage>();
                float num2 = handler.ghostFade3;
                for (int l = 0; l < 4; l++) {
                    float num3;
                    float num4;
                    switch (l) {
                        default:
                            num3 = num2;
                            num4 = 0f;
                            break;
                        case 1:
                            num3 = 0f - num2;
                            num4 = 0f;
                            break;
                        case 2:
                            num3 = 0f;
                            num4 = num2;
                            break;
                        case 3:
                            num3 = 0f;
                            num4 = 0f - num2;
                            break;
                    }
                    drawData.position = new Vector2(drawData.position.X + num3, drawData.position.Y + num4);
                    drawData.shader = drawinfo.cLegs;
                    drawData.color = drawinfo.drawPlayer.GetImmuneAlphaPure(drawData.color, (float)drawinfo.shadow) * GetEffectOpacity(drawInfo.drawPlayer.GetPlayerCorePoint(), drawInfo.drawPlayer.socialIgnoreLight);
                    drawinfo.DrawDataCache.Add(drawData);
                }

                glowMaskTexture = _legsGlowTexture2.Value;
                drawData = new(glowMaskTexture, drawPos.Floor() + legsOffset, player.legFrame, default, player.legRotation, legsOffset, 1f, drawInfo.playerEffect, 0);
                glowMaskColor = Color.White * 0.9f;
                glowMaskColor = drawinfo.drawPlayer.GetImmuneAlphaPure(glowMaskColor, (float)drawinfo.shadow) * GetEffectOpacity(drawInfo.drawPlayer.GetPlayerCorePoint(), drawInfo.drawPlayer.socialIgnoreLight);
                drawData.color = glowMaskColor;
                drawData.shader = drawinfo.cLegs;
                drawinfo.DrawDataCache.Add(drawData);
            }
        }
    }

    private class SerorkVisualsStorage : ModPlayer {
        public float ghostFade, ghostFade2, ghostFade3;
        public float ghostDir;

        public override void PostUpdate() {
            //bool flag = false;
            //if (Player.head == EquipLoader.GetEquipSlot(Mod, nameof(SerorkHelmet), EquipType.Head) || Player.head == EquipLoader.GetEquipSlot(Mod, nameof(SerorkMask), EquipType.Head) ||
            //    Player.body == EquipLoader.GetEquipSlot(Mod, nameof(SerorkBreastplate), EquipType.Body) ||
            //    Player.legs == EquipLoader.GetEquipSlot(Mod, nameof(SerorkGreaves), EquipType.Legs)) {
            //    flag = true;
            //}
            //if (!Main.gamePaused && Main.instance.IsActive && flag) {
            //    float maxOffset = 10f;
            //    ghostFade = MathHelper.SmoothStep(ghostFade,
            //        (float)Main.rand.NextFloatDirection() * (float)Math.Floor(Main.rand.NextFloatDirection()) * Main.rand.NextFloat(maxOffset),
            //        0.25f);
            //    ghostFade2 = MathHelper.SmoothStep(ghostFade2,
            //         (float)Main.rand.NextFloatDirection() * (float)Math.Floor(Main.rand.NextFloatDirection()) * Main.rand.NextFloat(maxOffset),
            //         0.25f);
            //    ghostFade3 = MathHelper.SmoothStep(ghostFade3,
            //         (float)Main.rand.NextFloatDirection() * (float)Math.Floor(Main.rand.NextFloatDirection()) * Main.rand.NextFloat(maxOffset),
            //         0.25f);
            //}
        }
    }

    public override void Load() {
        On_LegacyPlayerRenderer.DrawPlayerFull += On_LegacyPlayerRenderer_DrawPlayerFull;
        On_PlayerDrawLayers.DrawPlayer_RenderAllLayers += On_PlayerDrawLayers_DrawPlayer_RenderAllLayers;
        On_PlayerDrawLayers.DrawCompositeArmorPiece += On_PlayerDrawLayers_DrawCompositeArmorPiece;
    }

    private void On_PlayerDrawLayers_DrawCompositeArmorPiece(On_PlayerDrawLayers.orig_DrawCompositeArmorPiece orig, ref PlayerDrawSet drawinfo, CompositePlayerDrawContext context, DrawData data) {
        orig(ref drawinfo, context, data);

        var drawPlayer = drawinfo.drawPlayer;
        //bool flag = ItemLoader.GetItem(ModContent.ItemType<SerorkMask>()).IsVanitySet(drawPlayer.head, drawPlayer.body, drawPlayer.legs);
        bool flag = /*ItemLoader.GetItem(itemType).IsVanitySet(player.head, player.body, player.legs)*/
                    (drawPlayer.head == DevEquipSlotLoader.SerorkMaskSlot || drawPlayer.head == DevEquipSlotLoader.SerorkHelmetSlot) &&
                    drawPlayer.body == DevEquipSlotLoader.SerorkBreasplateSlot &&
                    drawPlayer.legs == DevEquipSlotLoader.SerorkGreavesSlot;
        if (drawPlayer.body != EquipLoader.GetEquipSlot(Consolaria.Instance, nameof(SerorkBreastplate), EquipType.Body)) {
            return;
        }
        switch (context) {
            case CompositePlayerDrawContext.BackShoulder:
            case CompositePlayerDrawContext.BackArm:
            case CompositePlayerDrawContext.FrontArm:
            case CompositePlayerDrawContext.FrontShoulder: {
                    DrawData item2 = data;
                    item2.texture = _bodyGlowTexture.Value;
                    Color glowMaskColor = Color.White;
                    glowMaskColor = drawinfo.drawPlayer.GetImmuneAlphaPure(glowMaskColor, (float)drawinfo.shadow);
                    item2.color = glowMaskColor * 0.25f;
                    item2.color = Color.Lerp(item2.color, EffectGlowColor, 0.5f);
                    item2.color.A = (byte)((float)(int)item2.color.A * 0.375f);
                    var handler = drawPlayer.GetModPlayer<SerorkVisualsStorage>();
                    float num2 = handler.ghostFade;
                    for (int l = 0; l < 4; l++) {
                        float num3;
                        float num4;
                        switch (l) {
                            default:
                                num3 = num2;
                                num4 = 0f;
                                break;
                            case 1:
                                num3 = 0f - num2;
                                num4 = 0f;
                                break;
                            case 2:
                                num3 = 0f;
                                num4 = num2;
                                break;
                            case 3:
                                num3 = 0f;
                                num4 = 0f - num2;
                                break;
                        }
                        item2.position = new Vector2(item2.position.X + num3, item2.position.Y + num4);
                        Rectangle value2 = item2.sourceRect.Value;
                        item2.sourceRect = value2;
                        item2.shader = drawinfo.cBody;
                        item2.color = drawinfo.drawPlayer.GetImmuneAlphaPure(item2.color, (float)drawinfo.shadow) * GetEffectOpacity(drawinfo.drawPlayer.GetPlayerCorePoint(), drawinfo.drawPlayer.socialIgnoreLight);
                        drawinfo.DrawDataCache.Add(item2);
                    }
                    break;
                }

            case CompositePlayerDrawContext.Torso: {
                    DrawData item = data;
                    item.texture = _bodyGlowTexture2.Value;
                    Color glowMaskColor = Color.White * 0.9f;
                    glowMaskColor = drawinfo.drawPlayer.GetImmuneAlphaPure(glowMaskColor, (float)drawinfo.shadow) * GetEffectOpacity(drawinfo.drawPlayer.GetPlayerCorePoint(), drawinfo.drawPlayer.socialIgnoreLight);
                    item.color = glowMaskColor;
                    Rectangle value = item.sourceRect.Value;
                    item.sourceRect = value;
                    item.shader = drawinfo.cBody;
                    drawinfo.DrawDataCache.Add(item);
                    break;
                }
        }
    }

    private void On_PlayerDrawLayers_DrawPlayer_RenderAllLayers(On_PlayerDrawLayers.orig_DrawPlayer_RenderAllLayers orig, ref PlayerDrawSet drawinfo) {
        var drawPlayer = drawinfo.drawPlayer;
        if (!drawPlayer.dead) {
            var handler = drawPlayer.GetModPlayer<SerorkVisualsStorage>();

            Player Player = drawPlayer;
            ref float ghostFade = ref handler.ghostFade;
            ref float ghostFade2 = ref handler.ghostFade2;
            ref float ghostFade3 = ref handler.ghostFade3;
            Mod Mod = Consolaria.Instance;

            bool flag = false;
            if (Player.head == EquipLoader.GetEquipSlot(Mod, nameof(SerorkHelmet), EquipType.Head) || Player.head == EquipLoader.GetEquipSlot(Mod, nameof(SerorkMask), EquipType.Head) ||
                Player.body == EquipLoader.GetEquipSlot(Mod, nameof(SerorkBreastplate), EquipType.Body) ||
                Player.legs == EquipLoader.GetEquipSlot(Mod, nameof(SerorkGreaves), EquipType.Legs)) {
                flag = true;
            }
            if (flag) {
                float maxOffset = 10f;
                ghostFade = MathHelper.SmoothStep(ghostFade,
                    (float)Main.rand.NextFloatDirection() * (float)Math.Floor(Main.rand.NextFloatDirection()) * Main.rand.NextFloat(maxOffset),
                    0.25f);
                ghostFade2 = MathHelper.SmoothStep(ghostFade2,
                     (float)Main.rand.NextFloatDirection() * (float)Math.Floor(Main.rand.NextFloatDirection()) * Main.rand.NextFloat(maxOffset),
                     0.25f);
                ghostFade3 = MathHelper.SmoothStep(ghostFade3,
                     (float)Main.rand.NextFloatDirection() * (float)Math.Floor(Main.rand.NextFloatDirection()) * Main.rand.NextFloat(maxOffset),
                     0.25f);
            }

            //flag = ItemLoader.GetItem(ModContent.ItemType<SerorkMask>()).IsVanitySet(drawPlayer.head, drawPlayer.body, drawPlayer.legs);
            //if (flag && drawinfo.shadow == handler.ghostFade) {
            //    for (int i = 0; i < drawinfo.DrawDataCache.Count; i++) {
            //        DrawData value = drawinfo.DrawDataCache[i];
            //        value.color = Color.Lerp(value.color, EffectGlowColor, 0.5f);
            //        value.color.A = (byte)((float)(int)value.color.A * 0.375f);
            //        drawinfo.DrawDataCache[i] = value;
            //    }
            //}
        }

        //for (int i = 0; i < drawinfo.DrawDataCache.Count; i++) {
        //    if (drawPlayer.body == EquipLoader.GetEquipSlot(RoA.Instance, nameof(SerorkBreastplate), EquipType.Body)) {
        //        DrawData value = drawinfo.DrawDataCache[i];
        //        if (value.shader == drawPlayer.cBody &&
        //            value.color == drawinfo.colorArmorBody) {
        //            value.shader = 0;
        //        }
        //        drawinfo.DrawDataCache[i] = value;
        //    }
        //    if (drawPlayer.head == EquipLoader.GetEquipSlot(RoA.Instance, nameof(SerorkHelmet), EquipType.Head) || 
        //        drawPlayer.head == EquipLoader.GetEquipSlot(RoA.Instance, nameof(SerorkMask), EquipType.Head)) {
        //        DrawData value = drawinfo.DrawDataCache[i];
        //        if (value.shader == drawPlayer.cHead &&
        //            value.color == drawinfo.colorArmorHead) {
        //            value.shader = 0;
        //        }
        //        drawinfo.DrawDataCache[i] = value;
        //    }
        //    if (drawPlayer.legs == EquipLoader.GetEquipSlot(RoA.Instance, nameof(SerorkGreaves), EquipType.Legs)) {
        //        DrawData value = drawinfo.DrawDataCache[i];
        //        if (value.shader == drawPlayer.cLegs &&
        //            value.color == drawinfo.colorArmorLegs) {
        //            value.shader = 0;
        //        }
        //        drawinfo.DrawDataCache[i] = value;
        //    }
        //}

        orig(ref drawinfo);
    }

    private void On_LegacyPlayerRenderer_DrawPlayerFull(On_LegacyPlayerRenderer.orig_DrawPlayerFull orig, LegacyPlayerRenderer self, Terraria.Graphics.Camera camera, Player drawPlayer) {
        Vector2 position = default(Vector2);
        var handler = drawPlayer.GetModPlayer<SerorkVisualsStorage>();
        if (!drawPlayer.dead) {
            if (!drawPlayer.invis) {
                _ = drawPlayer.position;
                //if (!Main.gamePaused)
                //    handler.ghostFade += handler.ghostDir * 0.03f;

                //if ((double)handler.ghostFade < 0.05) {
                //    handler.ghostDir = 1f;
                //    handler.ghostFade = 0.15f;
                //}
                //else if ((double)handler.ghostFade > 0.95) {
                //    handler.ghostDir = -1f;
                //    handler.ghostFade = 0.95f;
                //}

                float num2 = handler.ghostFade;
                for (int l = 0; l < 4; l++) {
                    float num3;
                    float num4;
                    switch (l) {
                        default:
                            num3 = num2;
                            num4 = 0f;
                            break;
                        case 1:
                            num3 = 0f - num2;
                            num4 = 0f;
                            break;
                        case 2:
                            num3 = 0f;
                            num4 = num2;
                            break;
                        case 3:
                            num3 = 0f;
                            num4 = 0f - num2;
                            break;
                    }

                    position = new Vector2(drawPlayer.position.X + num3, drawPlayer.position.Y + drawPlayer.gfxOffY + num4);
                    //self.DrawPlayer(camera, drawPlayer, position, drawPlayer.fullRotation, drawPlayer.fullRotationOrigin, handler.ghostFade);
                }
            }
        }

        orig(self, camera, drawPlayer);
    }
}

[AutoloadEquip(EquipType.Head)]
[Autoload(false)]
sealed class SerorkMask : ModItem {
    public override void SetStaticDefaults() {
        ItemID.Sets.ItemsThatShouldNotBeInInventory[Item.type] = true;

        ArmorIDs.Head.Sets.DrawFullHair[Item.headSlot] = true;
        CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
    }

    public override void SetDefaults() {
        int width = 28; int height = 28;
        Item.Size = new Vector2(width, height);

        Item.rare = ItemRarityID.Cyan;
        Item.value = Item.buyPrice(gold: 5);
        Item.vanity = true;
    }

    public override bool IsVanitySet(int head, int body, int legs)
       => (head == EquipLoader.GetEquipSlot(Mod, nameof(SerorkHelmet), EquipType.Head) || head == EquipLoader.GetEquipSlot(Mod, nameof(SerorkMask), EquipType.Head)) &&
          body == EquipLoader.GetEquipSlot(Mod, nameof(SerorkBreastplate), EquipType.Body) &&
          legs == EquipLoader.GetEquipSlot(Mod, nameof(SerorkGreaves), EquipType.Legs);
}
