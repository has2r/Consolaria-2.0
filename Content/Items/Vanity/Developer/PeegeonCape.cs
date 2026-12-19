using Consolaria.Content.Dusts;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace Consolaria.Content.Items.Vanity.Developer;

sealed class PeegeonCapeWingsLogic : ModPlayer {
    private static string WingsTextureName => "Consolaria/Assets/Textures/Empty";
    private static string WingsLayerName => $"{nameof(PeegeonCape)}_Wings";

    internal static int _wingsSlot = -1;

    public override void SetStaticDefaults() {
        ArmorIDs.Wing.Sets.Stats[_wingsSlot] = new WingStats(150, 7f);
    }

    public override void Load() {
        _wingsSlot = EquipLoader.AddEquipTexture(Mod, WingsTextureName, EquipType.Wings, name: WingsLayerName);
    }

    public bool IsWingsActive;

    private bool flapSound;

    public override void ResetEffects() {
        IsWingsActive = false;
    }

    public override void FrameEffects() {
        if (IsWingsActive) {
            Player.wingTimeMax = 150;

            if ((Player.IsGrounded() && Player.releaseJump) || (Player.autoJump && Player.justJumped)) {
                Player.wingTime = Player.wingTimeMax;
            }
        }

        bool flag24 = false;
        for (int i = 13; i < 20; i++) {
            if (!Player.armor[i].IsEmpty() && Player.armor[i].wingSlot > 0) {
                flag24 = true;
            }
        }

        bool flag23 = Player.wingsLogic == _wingsSlot;
        if (flag23 && !flag24) {
            Player.flapSound = true;

            bool flag22 = Player.wingFrame == 3 && Player.wingTime != Player.wingTimeMax;
            if (flag22) {
                if (!flapSound)
                    SoundEngine.PlaySound(SoundID.Item24, Player.position);

                flapSound = true;
            }
            else {
                flapSound = false;
            }
        }

        bool flag21 = false;
        if (Player.controlJump && Player.wingTime != Player.wingTimeMax && Player.jump == 0 && Player.velocity.Y != 0f)
            flag21 = true;

        if (flag21 && flag23) {
            if (Main.rand.NextBool(1)) {
                int num = 4;
                if (Player.direction == 1)
                    num = -60;
                int num2 = Dust.NewDust(new Vector2(Player.position.X + (float)(Player.width / 4) + (float)num / 2 - num / 8,
                    Player.position.Y + (float)(Player.height / 2)), 30, 30,
                    ModContent.DustType<SnowDust2>(), 0f, 0f, 100, new Color(57, 57, 71), 0.6f);
                Main.dust[num2].fadeIn = 1.1f;
                Main.dust[num2].noGravity = true;
                Main.dust[num2].noLight = true;
                Main.dust[num2].velocity *= 0.3f;
                Main.dust[num2].shader = GameShaders.Armor.GetSecondaryShader(Player.cWings, Player);
                Main.dust[num2].position += Main.dust[num2].position.DirectionTo(Player.GetPlayerCorePoint()) * 10f * Main.rand.NextFloat(0.5f, 1f);
                Main.dust[num2].position += Player.velocity * 0.375f * Main.rand.NextFloat();
                Main.dust[num2].velocity += Player.velocity * Main.rand.NextFloat();
            }
        }
    }

    public override void PostUpdate() {
        if (!IsWingsActive) {
            return;
        }
        bool flag3 = Player.CanVisuallyHoldItem(Player.HeldItem);
        bool flag4 = false;
        if (flag3 && Player.inventory[Player.selectedItem].holdStyle == 1 && (!Player.wet || !Player.inventory[Player.selectedItem].noWet) && (!Player.happyFunTorchTime || Player.inventory[Player.selectedItem].createTile != 4)) {
            flag4 = true;
        }
        else if (flag3 && Player.inventory[Player.selectedItem].holdStyle == 2 && (!Player.wet || !Player.inventory[Player.selectedItem].noWet)) {
            flag4 = true;
        }
        else if (flag3 && Player.inventory[Player.selectedItem].holdStyle == 3) {
            flag4 = true;
        }
        else if (flag3 && Player.inventory[Player.selectedItem].holdStyle == 5) {
            flag4 = true;
        }
        else if (flag3 && Player.inventory[Player.selectedItem].holdStyle == 7) {
            flag4 = true;
        }
        else if (flag3 && Player.inventory[Player.selectedItem].holdStyle == 4 && Player.IsGrounded() && Player.gravDir == 1f) {
            flag4 = true;
        }
        bool flag = !flag4 && !Player.sandStorm && Player.swimTime <= 0 && Player.itemAnimation <= 0 && !Player.pulley &&
                    !Player.shieldRaised && !Player.mount.Active && Player.grappling[0] <= 0 && !(Player.wet && Player.ShouldFloatInWater);
        if (flag && Player.velocity.Y != 0f) {
            if (Player.velocity.Y > 0f) {
                if (Player.controlJump) {
                    Player.bodyFrame.Y = Player.bodyFrame.Height * 6;
                }
                else {
                    Player.bodyFrame.Y = Player.bodyFrame.Height * 5;
                }
            }
            else {
                Player.bodyFrame.Y = Player.bodyFrame.Height * 6;
            }
        }
    }
}

[AutoloadEquip(EquipType.Back)]
[Autoload(false)]
sealed class PeegeonCape : ModItem {
    public override void SetStaticDefaults() {
        ItemID.Sets.ItemsThatShouldNotBeInInventory[Item.type] = true;

        // DisplayName.SetDefault("Peegeon's Cape");
        // Tooltip.SetDefault("Allows flight\n'Great for impersonating RoA devs?' Sure!");

        Item.ResearchUnlockCount = 1;

        //ArmorIDs.Wing.Sets.Stats[_wingsSlot] = new WingStats(150, 7f);
    }

    public override void SetDefaults() {
        int width = 24; int height = 24;
        Item.Size = new Vector2(width, height);

        Item.accessory = true;

        Item.rare = ItemRarityID.Cyan;
        Item.value = Item.buyPrice(gold: 5);
        //Item.vanity = true;
    }

    public override void UpdateAccessory(Player player, bool hideVisual) {
        //player.GetModPlayer<PeegeonCapeWingsLogic>().IsWingsActive = true;

        //player.noFallDmg = true;
        //player.wings = -1;
        //player.wingsLogic = _wingsSlot;
    }
}