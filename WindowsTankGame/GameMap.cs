using System.Drawing;

namespace WindowsTankGame
{
    /// <summary>
    /// 遊戲地圖類別
    /// </summary>
    public class GameMap
    {
        public TileType[,] Tiles { get; private set; }
        public int Width { get; private set; }
        public int Height { get; private set; }
        public const int TileSize = 16;
        public bool BaseDestroyed { get; set; }

        public int PixelWidth => Width * TileSize;
        public int PixelHeight => Height * TileSize;

        public GameMap(int width, int height)
        {
            Width = width;
            Height = height;
            Tiles = new TileType[width, height];
            BaseDestroyed = false;
        }

        public void SetTile(int x, int y, TileType type)
        {
            if (x >= 0 && x < Width && y >= 0 && y < Height)
            {
                Tiles[x, y] = type;
            }
        }

        public TileType GetTile(int x, int y)
        {
            if (x >= 0 && x < Width && y >= 0 && y < Height)
            {
                return Tiles[x, y];
            }
            return TileType.Steel; // 邊界視為不可通過
        }

        public bool IsColliding(Rectangle bounds)
        {
            int startX = bounds.X / TileSize;
            int startY = bounds.Y / TileSize;
            int endX = (bounds.X + bounds.Width - 1) / TileSize;
            int endY = (bounds.Y + bounds.Height - 1) / TileSize;

            for (int x = startX; x <= endX; x++)
            {
                for (int y = startY; y <= endY; y++)
                {
                    TileType tile = GetTile(x, y);
                    if (tile == TileType.Brick || tile == TileType.Steel || 
                        tile == TileType.Water || tile == TileType.Base)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public bool HandleBulletCollision(Bullet bullet)
        {
            Rectangle bounds = bullet.GetBounds();
            int startX = bounds.X / TileSize;
            int startY = bounds.Y / TileSize;
            int endX = (bounds.X + bounds.Width - 1) / TileSize;
            int endY = (bounds.Y + bounds.Height - 1) / TileSize;

            bool hit = false;

            for (int x = startX; x <= endX; x++)
            {
                for (int y = startY; y <= endY; y++)
                {
                    TileType tile = GetTile(x, y);
                    if (tile == TileType.Brick)
                    {
                        SetTile(x, y, TileType.Empty);
                        hit = true;
                    }
                    else if (tile == TileType.Steel)
                    {
                        if (bullet.Power >= 2)
                        {
                            SetTile(x, y, TileType.Empty);
                        }
                        hit = true;
                    }
                    else if (tile == TileType.Base)
                    {
                        SetTile(x, y, TileType.Empty);
                        BaseDestroyed = true;
                        hit = true;
                    }
                }
            }
            return hit;
        }

        public void Draw(Graphics g)
        {
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    DrawTile(g, x, y, Tiles[x, y]);
                }
            }
        }

        public void DrawBushes(Graphics g)
        {
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    if (Tiles[x, y] == TileType.Bush)
                    {
                        DrawTile(g, x, y, TileType.Bush);
                    }
                }
            }
        }

        private void DrawTile(Graphics g, int x, int y, TileType type)
        {
            int px = x * TileSize;
            int py = y * TileSize;

            switch (type)
            {
                case TileType.Empty:
                    // 黑色背景
                    using (Brush brush = new SolidBrush(Color.Black))
                    {
                        g.FillRectangle(brush, px, py, TileSize, TileSize);
                    }
                    break;

                case TileType.Brick:
                    // 紅磚塊
                    using (Brush brush = new SolidBrush(Color.FromArgb(180, 80, 40)))
                    {
                        g.FillRectangle(brush, px, py, TileSize, TileSize);
                    }
                    // 磚塊紋理
                    using (Pen pen = new Pen(Color.FromArgb(100, 50, 20)))
                    {
                        g.DrawLine(pen, px, py + TileSize / 2, px + TileSize, py + TileSize / 2);
                        g.DrawLine(pen, px + TileSize / 2, py, px + TileSize / 2, py + TileSize / 2);
                        g.DrawLine(pen, px, py + TileSize / 2, px, py + TileSize);
                        g.DrawLine(pen, px + TileSize, py, px + TileSize, py + TileSize / 2);
                    }
                    break;

                case TileType.Steel:
                    // 鋼鐵方塊
                    using (Brush brush = new SolidBrush(Color.FromArgb(180, 180, 180)))
                    {
                        g.FillRectangle(brush, px, py, TileSize, TileSize);
                    }
                    // 金屬光澤
                    using (Brush brush = new SolidBrush(Color.FromArgb(220, 220, 220)))
                    {
                        g.FillRectangle(brush, px + 2, py + 2, TileSize / 2 - 2, TileSize / 2 - 2);
                    }
                    using (Brush brush = new SolidBrush(Color.FromArgb(140, 140, 140)))
                    {
                        g.FillRectangle(brush, px + TileSize / 2, py + TileSize / 2, TileSize / 2 - 2, TileSize / 2 - 2);
                    }
                    break;

                case TileType.Water:
                    // 水
                    using (Brush brush = new SolidBrush(Color.FromArgb(40, 80, 160)))
                    {
                        g.FillRectangle(brush, px, py, TileSize, TileSize);
                    }
                    // 波紋
                    using (Pen pen = new Pen(Color.FromArgb(80, 120, 200)))
                    {
                        g.DrawLine(pen, px + 2, py + 4, px + TileSize - 4, py + 4);
                        g.DrawLine(pen, px + 4, py + 10, px + TileSize - 2, py + 10);
                    }
                    break;

                case TileType.Bush:
                    // 草叢
                    using (Brush brush = new SolidBrush(Color.FromArgb(40, 120, 40)))
                    {
                        g.FillRectangle(brush, px, py, TileSize, TileSize);
                    }
                    // 草的紋理
                    using (Brush brush = new SolidBrush(Color.FromArgb(60, 160, 60)))
                    {
                        for (int i = 0; i < 4; i++)
                        {
                            g.FillEllipse(brush, px + (i % 2) * 8, py + (i / 2) * 8, 8, 8);
                        }
                    }
                    break;

                case TileType.Ice:
                    // 冰面
                    using (Brush brush = new SolidBrush(Color.FromArgb(180, 200, 220)))
                    {
                        g.FillRectangle(brush, px, py, TileSize, TileSize);
                    }
                    // 冰的光澤
                    using (Brush brush = new SolidBrush(Color.FromArgb(220, 240, 255)))
                    {
                        g.FillRectangle(brush, px + 2, py + 2, 4, 4);
                        g.FillRectangle(brush, px + 10, py + 8, 4, 4);
                    }
                    break;

                case TileType.Base:
                    // 基地（老鷹圖案）
                    using (Brush brush = new SolidBrush(Color.Black))
                    {
                        g.FillRectangle(brush, px, py, TileSize, TileSize);
                    }
                    // 老鷹簡化圖案
                    using (Brush brush = new SolidBrush(Color.FromArgb(200, 180, 60)))
                    {
                        // 老鷹身體
                        g.FillEllipse(brush, px + 2, py + 4, TileSize - 4, TileSize - 6);
                        // 翅膀
                        Point[] leftWing = { new Point(px + 4, py + 6), new Point(px, py + 2), new Point(px + 6, py + 10) };
                        Point[] rightWing = { new Point(px + TileSize - 4, py + 6), new Point(px + TileSize, py + 2), new Point(px + TileSize - 6, py + 10) };
                        g.FillPolygon(brush, leftWing);
                        g.FillPolygon(brush, rightWing);
                    }
                    break;
            }
        }

        /// <summary>
        /// 載入預設關卡
        /// </summary>
        public static GameMap LoadLevel(int level)
        {
            GameMap map = new GameMap(26, 26);

            // 基地位置 (底部中央)
            map.SetTile(12, 24, TileType.Base);
            map.SetTile(13, 24, TileType.Base);
            map.SetTile(12, 25, TileType.Base);
            map.SetTile(13, 25, TileType.Base);

            // 基地周圍的磚塊保護
            for (int x = 11; x <= 14; x++)
            {
                map.SetTile(x, 23, TileType.Brick);
            }
            map.SetTile(11, 24, TileType.Brick);
            map.SetTile(11, 25, TileType.Brick);
            map.SetTile(14, 24, TileType.Brick);
            map.SetTile(14, 25, TileType.Brick);

            // 根據關卡生成不同的地圖
            switch (level % 3)
            {
                case 1:
                    CreateLevel1(map);
                    break;
                case 2:
                    CreateLevel2(map);
                    break;
                case 0:
                    CreateLevel3(map);
                    break;
            }

            return map;
        }

        private static void CreateLevel1(GameMap map)
        {
            // 磚塊區域
            for (int x = 2; x < 24; x += 4)
            {
                for (int y = 2; y < 20; y += 4)
                {
                    CreateBrickBlock(map, x, y, 2, 2);
                }
            }

            // 鋼鐵區域
            CreateSteelBlock(map, 6, 10, 2, 2);
            CreateSteelBlock(map, 18, 10, 2, 2);

            // 水域
            CreateWaterBlock(map, 12, 8, 2, 4);
        }

        private static void CreateLevel2(GameMap map)
        {
            // 更多的障礙物
            for (int x = 4; x < 22; x += 6)
            {
                CreateBrickBlock(map, x, 4, 2, 4);
                CreateBrickBlock(map, x, 14, 2, 4);
            }

            // 草叢
            CreateBushBlock(map, 8, 8, 4, 4);
            CreateBushBlock(map, 14, 8, 4, 4);

            // 鋼鐵
            CreateSteelBlock(map, 2, 10, 2, 2);
            CreateSteelBlock(map, 22, 10, 2, 2);
        }

        private static void CreateLevel3(GameMap map)
        {
            // 複雜地形
            for (int x = 2; x < 24; x += 3)
            {
                for (int y = 2; y < 20; y += 5)
                {
                    if ((x + y) % 2 == 0)
                        CreateBrickBlock(map, x, y, 2, 3);
                    else
                        CreateSteelBlock(map, x, y, 1, 1);
                }
            }

            // 水域
            CreateWaterBlock(map, 0, 12, 4, 2);
            CreateWaterBlock(map, 22, 12, 4, 2);

            // 冰面
            CreateIceBlock(map, 10, 18, 6, 2);
        }

        private static void CreateBrickBlock(GameMap map, int startX, int startY, int width, int height)
        {
            for (int x = startX; x < startX + width && x < map.Width; x++)
            {
                for (int y = startY; y < startY + height && y < map.Height; y++)
                {
                    map.SetTile(x, y, TileType.Brick);
                }
            }
        }

        private static void CreateSteelBlock(GameMap map, int startX, int startY, int width, int height)
        {
            for (int x = startX; x < startX + width && x < map.Width; x++)
            {
                for (int y = startY; y < startY + height && y < map.Height; y++)
                {
                    map.SetTile(x, y, TileType.Steel);
                }
            }
        }

        private static void CreateWaterBlock(GameMap map, int startX, int startY, int width, int height)
        {
            for (int x = startX; x < startX + width && x < map.Width; x++)
            {
                for (int y = startY; y < startY + height && y < map.Height; y++)
                {
                    map.SetTile(x, y, TileType.Water);
                }
            }
        }

        private static void CreateBushBlock(GameMap map, int startX, int startY, int width, int height)
        {
            for (int x = startX; x < startX + width && x < map.Width; x++)
            {
                for (int y = startY; y < startY + height && y < map.Height; y++)
                {
                    map.SetTile(x, y, TileType.Bush);
                }
            }
        }

        private static void CreateIceBlock(GameMap map, int startX, int startY, int width, int height)
        {
            for (int x = startX; x < startX + width && x < map.Width; x++)
            {
                for (int y = startY; y < startY + height && y < map.Height; y++)
                {
                    map.SetTile(x, y, TileType.Ice);
                }
            }
        }
    }
}
