using Consolaria.Content.Items.Accessories;
using Consolaria.Content.Items.Armor.Ranged;
using Consolaria.Content.Items.Armor.Summon;
using Consolaria.Content.NPCs.Bosses.EternalHorror;
using Consolaria.Content.NPCs.Bosses.Lepus;
using System.IO;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Consolaria {
    public partial class Consolaria : Mod {
        internal enum MessageType : byte {
            TitanPower,
            EternalHorrorSummon,
            SpawnChocolateEgg,
            WarlockHealEffect,
            ExoJump
        }

        public override void HandlePacket(BinaryReader reader, int whoAmI) {
            MessageType msgType = (MessageType)reader.ReadByte();

            switch (msgType) {
                // This message syncs ExampleStatIncreasePlayer.exampleLifeFruits and ExampleStatIncreasePlayer.exampleManaCrystals
                case MessageType.TitanPower: {
                        byte playerNumber = reader.ReadByte();
                        TitanPlayer examplePlayer = Main.player[playerNumber].GetModPlayer<TitanPlayer>();
                        examplePlayer.ReceivePlayerSync(reader);
                        if (Main.netMode == NetmodeID.Server) {
                            // Forward the changes to the other clients
                            examplePlayer.SyncPlayer(-1, whoAmI, false);
                        }
                    }
                    break;
                case MessageType.EternalHorrorSummon: {
                        byte playerNumber = reader.ReadByte();

                        EternalHorrorSummonHandler.PlayerIndexWhoSummon = playerNumber;

                        EternalHorrorSummonHandler.StartSummoningEternalHorror();
                    }
                    break;
                case MessageType.SpawnChocolateEgg: {
                        byte playerNumber = reader.ReadByte();
                        float x = reader.ReadSingle();
                        float y = reader.ReadSingle();

                        int npc = NPC.NewNPC(Main.player[playerNumber].GetSource_FromThis(), (int)x, (int)y, ModContent.NPCType<ChocolateEgg>());
                        NetMessage.SendData(MessageID.SyncNPC, number: whoAmI);
                        if (Main.netMode == NetmodeID.Server && whoAmI < Main.maxNPCs) {
                            NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, npc, 0f, 0f, 0f, 0, 0, 0);
                        }
                    }
                    break;
                case MessageType.WarlockHealEffect: {
                        byte playerNumber = reader.ReadByte();
                        float x = reader.ReadSingle();
                        float y = reader.ReadSingle();
                        float x2 = reader.ReadSingle();
                        float y2 = reader.ReadSingle();

                        if (Helper.IsServer()) {
                            ModPacket packet = ModContent.GetInstance<Consolaria>().GetPacket();
                            packet.Write((byte)MessageType.WarlockHealEffect);
                            packet.Write((byte)whoAmI);
                            packet.Write(x);
                            packet.Write(y);
                            packet.Write(x2);
                            packet.Write(y2);
                            packet.Send(ignoreClient: whoAmI);
                        }
                        else {
                            WarlockPlayer.Spawn_SnappingStone(new Terraria.GameContent.Drawing.ParticleOrchestraSettings() {
                                PositionInWorld = new Microsoft.Xna.Framework.Vector2(x, y),
                                MovementVector = new Microsoft.Xna.Framework.Vector2(x2, y2)
                            });
                        }

                        //int npc = NPC.NewNPC(Main.player[playerNumber].GetSource_FromThis(), (int)x, (int)y, ModContent.NPCType<ChocolateEgg>());
                        //NetMessage.SendData(MessageID.SyncNPC, number: whoAmI);
                        //if (Main.netMode == NetmodeID.Server && whoAmI < Main.maxNPCs) {
                        //    NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, npc, 0f, 0f, 0f, 0, 0, 0);
                        //}
                    }
                    break;
                case MessageType.ExoJump: {
                        byte playerNumber = reader.ReadByte();
                        RocketJumpPlayer modPlayer = Main.player[playerNumber].GetModPlayer<RocketJumpPlayer>();
                        if (Helper.IsServer()) {
                            ModPacket packet = ModContent.GetInstance<Consolaria>().GetPacket();
                            packet.Write((byte)MessageType.ExoJump);
                            packet.Write((byte)whoAmI);
                            packet.Send(ignoreClient: whoAmI);
                        }
                        else {
                            modPlayer.DoRocketJump();
                        }
                    }
                    break;
                default:
                    Logger.WarnFormat("ExampleMod: Unknown Message type: {0}", msgType);
                    break;
            }
        }
    }
}