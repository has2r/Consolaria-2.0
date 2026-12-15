using Microsoft.Xna.Framework;

using Terraria;
using Terraria.WorldBuilding;

namespace Consolaria.Common {
    public static class WorldGenHelper {
        public static bool TryStructureLocation(int[] tileType, int width, int height, ref int i, ref int j, int startX = -1, int endX = -1, int startY = -1, int endY = -1) {
            int minValue = int.MaxValue;
            int maxValue = int.MinValue;
            for (int i1 = (startX == -1 ? 0 : startX); i1 < (endX == -1 ? Main.maxTilesX : endX); ++i1) {
                for (int j1 = (startY == -1 ? 0 : startY); j1 < (endY == -1 ? Main.maxTilesY : endY); ++j1) {
                    Tile tileSafely = Framing.GetTileSafely(i1, j1);
                    if (tileSafely.TileType == (int)tileType.GetValue(0) || (tileType.Length != 1 && tileSafely.TileType == (int)tileType.GetValue(1))) {
                        if (i1 < minValue)
                            minValue = i1;
                        if (i1 > maxValue)
                            maxValue = i1;
                    }
                }
            }
            for (int index1 = 0; index1 < 1000; ++index1) {
                int x = WorldGen.genRand.Next(minValue, maxValue - width);
                int y = WorldGen.genRand.Next((int)GenVars.rockLayerLow, (int)GenVars.rockLayer + 100);
                Rectangle rectangle = new(x, y, width, height);
                if (GenVars.structures.CanPlace(rectangle, 0)) {
                    bool flag = true;
                    for (int index2 = 0; index2 < 1000; ++index2) {
                        Chest chest;
                        if ((chest = Main.chest[index2]) != null && rectangle.Contains(chest.x, chest.y)) {
                            flag = false;
                            break;
                        }
                    }
                    if (flag) {
                        i = x;
                        j = y;
                        return true;
                    }
                }
            }
            return false;
        }

        public static int GetWorldSize() {
            int worldSize = 1;
            if (Main.maxTilesX <= 4200) worldSize = 1;
            else if (Main.maxTilesX <= 6400) worldSize = 2;
            else if (Main.maxTilesX <= 8400) worldSize = 3;

            return worldSize;
        }
    }
}