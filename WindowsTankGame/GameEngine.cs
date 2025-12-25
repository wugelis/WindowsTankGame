using System;
using System.Collections.Generic;
using System.Drawing;

namespace WindowsTankGame
{
    /// <summary>
    /// 爆炸效果類別
    /// </summary>
    public class Explosion
    {
        public float X { get; set; }
        public float Y { get; set; }
        public int Frame { get; set; }
        public int MaxFrames { get; set; }
        public int Size { get; set; }
        public bool IsActive => Frame < MaxFrames;

        public Explosion(float x, float y, int size = 32)
        {
            X = x;
            Y = y;
            Frame = 0;
            MaxFrames = 15;
            Size = size;
        }

        public void Update()
        {
            Frame++;
        }

        public void Draw(Graphics g)
        {
            if (!IsActive) return;

            float progress = (float)Frame / MaxFrames;
            int currentSize = (int)(Size * (1 + progress * 0.5f));
            int alpha = (int)(255 * (1 - progress));

            float drawX = X - currentSize / 2;
            float drawY = Y - currentSize / 2;

            // 外圈
            using (Brush brush = new SolidBrush(Color.FromArgb(alpha, 255, 100, 0)))
            {
                g.FillEllipse(brush, drawX, drawY, currentSize, currentSize);
            }

            // 內圈
            int innerSize = currentSize * 2 / 3;
            float innerX = X - innerSize / 2;
            float innerY = Y - innerSize / 2;
            using (Brush brush = new SolidBrush(Color.FromArgb(alpha, 255, 200, 0)))
            {
                g.FillEllipse(brush, innerX, innerY, innerSize, innerSize);
            }

            // 中心
            int coreSize = currentSize / 3;
            float coreX = X - coreSize / 2;
            float coreY = Y - coreSize / 2;
            using (Brush brush = new SolidBrush(Color.FromArgb(alpha, 255, 255, 200)))
            {
                g.FillEllipse(brush, coreX, coreY, coreSize, coreSize);
            }
        }
    }

    /// <summary>
    /// 道具類型
    /// </summary>
    public enum PowerUpType
    {
        Star,       // 升級武器
        Tank,       // 額外生命
        Shield,     // 護盾
        Bomb,       // 炸掉所有敵人
        Clock,      // 凍結敵人
        Shovel      // 強化基地
    }

    /// <summary>
    /// 道具類別
    /// </summary>
    public class PowerUp
    {
        public float X { get; set; }
        public float Y { get; set; }
        public PowerUpType Type { get; set; }
        public bool IsActive { get; set; }
        public int BlinkTimer { get; set; }

        public const int Size = 32;

        public PowerUp(float x, float y, PowerUpType type)
        {
            X = x;
            Y = y;
            Type = type;
            IsActive = true;
            BlinkTimer = 0;
        }

        public void Update()
        {
            BlinkTimer++;
        }

        public Rectangle GetBounds()
        {
            return new Rectangle((int)X, (int)Y, Size, Size);
        }

        public void Draw(Graphics g)
        {
            if (!IsActive) return;

            // 閃爍效果
            if ((BlinkTimer / 10) % 2 == 0)
            {
                Color bgColor = Color.FromArgb(60, 60, 60);
                using (Brush brush = new SolidBrush(bgColor))
                {
                    g.FillRectangle(brush, X, Y, Size, Size);
                }

                Color iconColor;
                string icon;

                switch (Type)
                {
                    case PowerUpType.Star:
                        iconColor = Color.Yellow;
                        icon = "★";
                        break;
                    case PowerUpType.Tank:
                        iconColor = Color.Green;
                        icon = "T";
                        break;
                    case PowerUpType.Shield:
                        iconColor = Color.Cyan;
                        icon = "S";
                        break;
                    case PowerUpType.Bomb:
                        iconColor = Color.Red;
                        icon = "B";
                        break;
                    case PowerUpType.Clock:
                        iconColor = Color.White;
                        icon = "C";
                        break;
                    case PowerUpType.Shovel:
                        iconColor = Color.Orange;
                        icon = "W";
                        break;
                    default:
                        iconColor = Color.White;
                        icon = "?";
                        break;
                }

                using (Font font = new Font("Arial", 16, FontStyle.Bold))
                using (Brush brush = new SolidBrush(iconColor))
                {
                    g.DrawString(icon, font, brush, X + 4, Y + 4);
                }
            }
        }
    }

    /// <summary>
    /// 遊戲狀態
    /// </summary>
    public enum GameState
    {
        Title,
        Playing,
        Paused,
        GameOver,
        LevelComplete
    }

    /// <summary>
    /// 遊戲引擎類別
    /// </summary>
    public class GameEngine
    {
        public GameState State { get; set; }
        public GameMap Map { get; private set; }
        public PlayerTank Player { get; private set; }
        public List<EnemyTank> Enemies { get; private set; }
        public List<Bullet> Bullets { get; private set; }
        public List<Explosion> Explosions { get; private set; }
        public List<PowerUp> PowerUps { get; private set; }
        public int Score { get; private set; }
        public int Level { get; private set; }
        public int EnemiesRemaining { get; private set; }
        public int EnemiesOnScreen { get; private set; }
        public int MaxEnemiesOnScreen { get; set; }
        public int SpawnTimer { get; set; }
        public int FreezeTimer { get; set; }
        public int ShieldTimer { get; set; }
        public int LevelCompleteTimer { get; set; }

        private Random random;
        private Point[] spawnPoints;

        public GameEngine()
        {
            random = new Random();
            Enemies = new List<EnemyTank>();
            Bullets = new List<Bullet>();
            Explosions = new List<Explosion>();
            PowerUps = new List<PowerUp>();
            MaxEnemiesOnScreen = 4;
            spawnPoints = new Point[]
            {
                new Point(0, 0),
                new Point(12 * GameMap.TileSize, 0),
                new Point(24 * GameMap.TileSize, 0)
            };

            State = GameState.Title;
        }

        public void StartGame()
        {
            Score = 0;
            Level = 1;
            LoadLevel(Level);
            Player.Lives = 3;
            State = GameState.Playing;
        }

        public void LoadLevel(int level)
        {
            Level = level;
            Map = GameMap.LoadLevel(level);

            // 重置玩家位置
            if (Player == null)
            {
                Player = new PlayerTank(8 * GameMap.TileSize, 24 * GameMap.TileSize);
            }
            else
            {
                Player.X = 8 * GameMap.TileSize;
                Player.Y = 24 * GameMap.TileSize;
                Player.Direction = Direction.Up;
                Player.IsAlive = true;
            }

            // 清除舊的遊戲物件
            Enemies.Clear();
            Bullets.Clear();
            Explosions.Clear();
            PowerUps.Clear();

            // 設定敵人數量
            EnemiesRemaining = 20;
            EnemiesOnScreen = 0;
            SpawnTimer = 0;
            FreezeTimer = 0;
            ShieldTimer = 100; // 開始時短暫護盾
            LevelCompleteTimer = 0;
        }

        public void Update()
        {
            if (State != GameState.Playing) return;

            // 更新計時器
            if (FreezeTimer > 0) FreezeTimer--;
            if (ShieldTimer > 0) ShieldTimer--;

            // 生成敵人
            SpawnEnemies();

            // 更新玩家
            Player.Update();

            // 更新敵人
            List<Tank> allTanks = new List<Tank> { Player };
            allTanks.AddRange(Enemies);

            foreach (var enemy in Enemies)
            {
                if (enemy.IsAlive && FreezeTimer <= 0)
                {
                    enemy.UpdateAI(Map, allTanks, Player);

                    // 敵人射擊
                    if (enemy.CanShoot() && random.NextDouble() < 0.02)
                    {
                        Bullet bullet = enemy.Shoot(false);
                        if (bullet != null)
                            Bullets.Add(bullet);
                    }
                }
            }

            // 更新子彈
            UpdateBullets();

            // 更新爆炸
            Explosions.ForEach(e => e.Update());
            Explosions.RemoveAll(e => !e.IsActive);

            // 更新道具
            PowerUps.ForEach(p => p.Update());
            CheckPowerUpCollision();

            // 檢查遊戲結束條件
            CheckGameOver();

            // 檢查關卡完成
            CheckLevelComplete();
        }

        private void SpawnEnemies()
        {
            if (EnemiesRemaining <= 0) return;

            EnemiesOnScreen = 0;
            foreach (var enemy in Enemies)
            {
                if (enemy.IsAlive) EnemiesOnScreen++;
            }

            SpawnTimer++;

            if (EnemiesOnScreen < MaxEnemiesOnScreen && SpawnTimer >= 120)
            {
                SpawnTimer = 0;

                // 選擇生成點
                Point spawnPoint = spawnPoints[random.Next(spawnPoints.Length)];

                // 檢查生成點是否被佔用
                Rectangle spawnArea = new Rectangle(spawnPoint.X, spawnPoint.Y, Tank.Size, Tank.Size);
                bool canSpawn = true;

                foreach (var enemy in Enemies)
                {
                    if (enemy.IsAlive && enemy.GetBounds().IntersectsWith(spawnArea))
                    {
                        canSpawn = false;
                        break;
                    }
                }

                if (Player.GetBounds().IntersectsWith(spawnArea))
                    canSpawn = false;

                if (canSpawn)
                {
                    // 根據關卡決定敵人類型
                    EnemyType type;
                    int roll = random.Next(100);
                    if (roll < 40)
                        type = EnemyType.Basic;
                    else if (roll < 60)
                        type = EnemyType.Fast;
                    else if (roll < 80)
                        type = EnemyType.Power;
                    else
                        type = EnemyType.Armor;

                    Enemies.Add(new EnemyTank(spawnPoint.X, spawnPoint.Y, type));
                    EnemiesRemaining--;
                }
            }
        }

        private void UpdateBullets()
        {
            foreach (var bullet in Bullets)
            {
                if (!bullet.IsActive) continue;

                bullet.Update();

                // 邊界檢查
                if (bullet.X < 0 || bullet.X > Map.PixelWidth ||
                    bullet.Y < 0 || bullet.Y > Map.PixelHeight)
                {
                    bullet.IsActive = false;
                    continue;
                }

                // 地圖碰撞
                if (Map.HandleBulletCollision(bullet))
                {
                    bullet.IsActive = false;
                    Explosions.Add(new Explosion(bullet.X + Bullet.Size / 2, bullet.Y + Bullet.Size / 2, 16));
                    continue;
                }

                // 坦克碰撞
                if (bullet.IsPlayerBullet)
                {
                    // 玩家子彈打敵人
                    foreach (var enemy in Enemies)
                    {
                        if (enemy.IsAlive && bullet.GetBounds().IntersectsWith(enemy.GetBounds()))
                        {
                            bullet.IsActive = false;
                            enemy.Health--;

                            if (enemy.Health <= 0)
                            {
                                enemy.IsAlive = false;
                                Explosions.Add(new Explosion(enemy.X + Tank.Size / 2, enemy.Y + Tank.Size / 2));

                                // 加分
                                switch (enemy.Type)
                                {
                                    case EnemyType.Basic: Score += 100; break;
                                    case EnemyType.Fast: Score += 200; break;
                                    case EnemyType.Power: Score += 300; break;
                                    case EnemyType.Armor: Score += 400; break;
                                }

                                // 隨機掉落道具
                                if (random.NextDouble() < 0.15)
                                {
                                    PowerUpType powerType = (PowerUpType)random.Next(6);
                                    PowerUps.Add(new PowerUp(enemy.X, enemy.Y, powerType));
                                }
                            }
                            else
                            {
                                Explosions.Add(new Explosion(bullet.X, bullet.Y, 12));
                            }
                            break;
                        }
                    }
                }
                else
                {
                    // 敵人子彈打玩家
                    if (Player.IsAlive && ShieldTimer <= 0 && 
                        bullet.GetBounds().IntersectsWith(Player.GetBounds()))
                    {
                        bullet.IsActive = false;
                        Explosions.Add(new Explosion(Player.X + Tank.Size / 2, Player.Y + Tank.Size / 2));
                        PlayerDie();
                    }
                }

                // 子彈互相碰撞
                foreach (var otherBullet in Bullets)
                {
                    if (otherBullet != bullet && otherBullet.IsActive &&
                        bullet.IsPlayerBullet != otherBullet.IsPlayerBullet &&
                        bullet.GetBounds().IntersectsWith(otherBullet.GetBounds()))
                    {
                        bullet.IsActive = false;
                        otherBullet.IsActive = false;
                        Explosions.Add(new Explosion(bullet.X, bullet.Y, 12));
                        break;
                    }
                }
            }

            Bullets.RemoveAll(b => !b.IsActive);
        }

        private void PlayerDie()
        {
            Player.Lives--;
            if (Player.Lives > 0)
            {
                // 重生
                Player.X = 8 * GameMap.TileSize;
                Player.Y = 24 * GameMap.TileSize;
                Player.Direction = Direction.Up;
                Player.IsAlive = true;
                Player.PowerLevel = 1;
                ShieldTimer = 100;
            }
            else
            {
                Player.IsAlive = false;
            }
        }

        private void CheckPowerUpCollision()
        {
            foreach (var powerUp in PowerUps)
            {
                if (powerUp.IsActive && Player.IsAlive &&
                    powerUp.GetBounds().IntersectsWith(Player.GetBounds()))
                {
                    powerUp.IsActive = false;
                    ApplyPowerUp(powerUp.Type);
                }
            }
            PowerUps.RemoveAll(p => !p.IsActive);
        }

        private void ApplyPowerUp(PowerUpType type)
        {
            switch (type)
            {
                case PowerUpType.Star:
                    Player.PowerLevel = Math.Min(Player.PowerLevel + 1, 3);
                    Player.Speed = 2.5f + Player.PowerLevel * 0.5f;
                    break;

                case PowerUpType.Tank:
                    Player.Lives++;
                    break;

                case PowerUpType.Shield:
                    ShieldTimer = 300;
                    break;

                case PowerUpType.Bomb:
                    foreach (var enemy in Enemies)
                    {
                        if (enemy.IsAlive)
                        {
                            enemy.IsAlive = false;
                            Explosions.Add(new Explosion(enemy.X + Tank.Size / 2, enemy.Y + Tank.Size / 2));
                            Score += 100;
                        }
                    }
                    break;

                case PowerUpType.Clock:
                    FreezeTimer = 300;
                    break;

                case PowerUpType.Shovel:
                    // 強化基地周圍為鋼鐵
                    for (int x = 11; x <= 14; x++)
                    {
                        Map.SetTile(x, 23, TileType.Steel);
                    }
                    Map.SetTile(11, 24, TileType.Steel);
                    Map.SetTile(11, 25, TileType.Steel);
                    Map.SetTile(14, 24, TileType.Steel);
                    Map.SetTile(14, 25, TileType.Steel);
                    break;
            }
        }

        private void CheckGameOver()
        {
            if (!Player.IsAlive && Player.Lives <= 0)
            {
                State = GameState.GameOver;
            }

            if (Map.BaseDestroyed)
            {
                State = GameState.GameOver;
            }
        }

        private void CheckLevelComplete()
        {
            if (EnemiesRemaining <= 0)
            {
                bool allDead = true;
                foreach (var enemy in Enemies)
                {
                    if (enemy.IsAlive)
                    {
                        allDead = false;
                        break;
                    }
                }

                if (allDead)
                {
                    LevelCompleteTimer++;
                    if (LevelCompleteTimer >= 120)
                    {
                        Level++;
                        LoadLevel(Level);
                    }
                }
            }
        }

        public void PlayerShoot()
        {
            if (State != GameState.Playing || !Player.IsAlive) return;

            Bullet bullet = Player.Shoot(true);
            if (bullet != null)
            {
                bullet.Power = Player.PowerLevel;
                bullet.Speed = 8 + Player.PowerLevel * 2;
                Bullets.Add(bullet);
            }
        }

        public void PlayerMove(Direction direction)
        {
            if (State != GameState.Playing || !Player.IsAlive) return;

            List<Tank> allTanks = new List<Tank>(Enemies);
            Player.Move(direction, Map, allTanks);
        }

        public void Draw(Graphics g)
        {
            // 清空背景
            g.Clear(Color.Black);

            if (State == GameState.Title)
            {
                DrawTitle(g);
                return;
            }

            if (State == GameState.GameOver)
            {
                DrawGameOver(g);
                return;
            }

            // 繪製地圖 (不含草叢)
            Map.Draw(g);

            // 繪製道具
            PowerUps.ForEach(p => p.Draw(g));

            // 繪製坦克
            Player.Draw(g);

            // 繪製護盾效果
            if (ShieldTimer > 0)
            {
                int alpha = (int)(100 + 50 * Math.Sin(ShieldTimer * 0.3));
                using (Pen pen = new Pen(Color.FromArgb(alpha, 100, 200, 255), 2))
                {
                    g.DrawEllipse(pen, Player.X - 4, Player.Y - 4, Tank.Size + 8, Tank.Size + 8);
                }
            }

            foreach (var enemy in Enemies)
            {
                enemy.Draw(g);

                // 凍結效果
                if (FreezeTimer > 0 && enemy.IsAlive)
                {
                    using (Brush brush = new SolidBrush(Color.FromArgb(100, 100, 200, 255)))
                    {
                        g.FillRectangle(brush, enemy.X, enemy.Y, Tank.Size, Tank.Size);
                    }
                }
            }

            // 繪製子彈
            Bullets.ForEach(b => b.Draw(g));

            // 繪製草叢 (在坦克上面)
            Map.DrawBushes(g);

            // 繪製爆炸
            Explosions.ForEach(e => e.Draw(g));

            // 繪製HUD
            DrawHUD(g);

            // 暫停畫面
            if (State == GameState.Paused)
            {
                using (Brush brush = new SolidBrush(Color.FromArgb(150, 0, 0, 0)))
                {
                    g.FillRectangle(brush, 0, 0, Map.PixelWidth, Map.PixelHeight);
                }

                using (Font font = new Font("Arial", 24, FontStyle.Bold))
                using (Brush brush = new SolidBrush(Color.White))
                {
                    string text = "PAUSED";
                    SizeF size = g.MeasureString(text, font);
                    g.DrawString(text, font, brush, 
                        (Map.PixelWidth - size.Width) / 2, 
                        (Map.PixelHeight - size.Height) / 2);
                }
            }
        }

        private void DrawTitle(Graphics g)
        {
            // 使用固定寬度值 (26 tiles * TileSize)，避免 Map 為 null
            int screenWidth = 26 * GameMap.TileSize;

            using (Font titleFont = new Font("Arial", 36, FontStyle.Bold))
            using (Font subFont = new Font("Arial", 16))
            using (Brush yellowBrush = new SolidBrush(Color.Yellow))
            using (Brush whiteBrush = new SolidBrush(Color.White))
            {
                string title = "BATTLE CITY";
                SizeF titleSize = g.MeasureString(title, titleFont);
                g.DrawString(title, titleFont, yellowBrush, 
                    (screenWidth - titleSize.Width) / 2, 100);

                string sub = "坦克大決戰";
                SizeF subSize = g.MeasureString(sub, subFont);
                g.DrawString(sub, subFont, whiteBrush, 
                    (screenWidth - subSize.Width) / 2, 160);

                string start = "按 ENTER 開始遊戲";
                SizeF startSize = g.MeasureString(start, subFont);
                g.DrawString(start, subFont, whiteBrush, 
                    (screenWidth - startSize.Width) / 2, 250);

                string controls = "方向鍵移動, 空白鍵射擊, P暫停";
                SizeF controlsSize = g.MeasureString(controls, subFont);
                g.DrawString(controls, subFont, whiteBrush, 
                    (screenWidth - controlsSize.Width) / 2, 300);
            }
        }

        private void DrawGameOver(Graphics g)
        {
            // 繪製最後的遊戲畫面
            Map.Draw(g);
            Player.Draw(g);
            foreach (var enemy in Enemies)
                enemy.Draw(g);

            // 半透明遮罩
            using (Brush brush = new SolidBrush(Color.FromArgb(180, 0, 0, 0)))
            {
                g.FillRectangle(brush, 0, 0, Map.PixelWidth, Map.PixelHeight);
            }

            using (Font font = new Font("Arial", 36, FontStyle.Bold))
            using (Font subFont = new Font("Arial", 16))
            using (Brush redBrush = new SolidBrush(Color.Red))
            using (Brush whiteBrush = new SolidBrush(Color.White))
            {
                string text = "GAME OVER";
                SizeF size = g.MeasureString(text, font);
                g.DrawString(text, font, redBrush, 
                    (Map.PixelWidth - size.Width) / 2, 150);

                string scoreText = $"分數: {Score}";
                SizeF scoreSize = g.MeasureString(scoreText, subFont);
                g.DrawString(scoreText, subFont, whiteBrush, 
                    (Map.PixelWidth - scoreSize.Width) / 2, 220);

                string levelText = $"關卡: {Level}";
                SizeF levelSize = g.MeasureString(levelText, subFont);
                g.DrawString(levelText, subFont, whiteBrush, 
                    (Map.PixelWidth - levelSize.Width) / 2, 250);

                string restart = "按 ENTER 重新開始";
                SizeF restartSize = g.MeasureString(restart, subFont);
                g.DrawString(restart, subFont, whiteBrush, 
                    (Map.PixelWidth - restartSize.Width) / 2, 320);
            }
        }

        private void DrawHUD(Graphics g)
        {
            int hudX = Map.PixelWidth + 10;
            int hudY = 10;

            using (Font font = new Font("Arial", 12, FontStyle.Bold))
            using (Brush whiteBrush = new SolidBrush(Color.White))
            using (Brush yellowBrush = new SolidBrush(Color.Yellow))
            {
                // 關卡
                g.DrawString($"STAGE {Level}", font, yellowBrush, hudX, hudY);
                hudY += 30;

                // 分數
                g.DrawString($"SCORE", font, whiteBrush, hudX, hudY);
                hudY += 20;
                g.DrawString($"{Score}", font, yellowBrush, hudX, hudY);
                hudY += 30;

                // 生命
                g.DrawString($"LIVES", font, whiteBrush, hudX, hudY);
                hudY += 20;
                for (int i = 0; i < Player.Lives; i++)
                {
                    g.FillRectangle(yellowBrush, hudX + i * 20, hudY, 15, 15);
                }
                hudY += 30;

                // 剩餘敵人
                g.DrawString($"ENEMY", font, whiteBrush, hudX, hudY);
                hudY += 20;
                int enemyCount = EnemiesRemaining;
                foreach (var enemy in Enemies)
                    if (enemy.IsAlive) enemyCount++;

                for (int i = 0; i < enemyCount && i < 20; i++)
                {
                    int ex = hudX + (i % 2) * 20;
                    int ey = hudY + (i / 2) * 15;
                    using (Brush grayBrush = new SolidBrush(Color.Gray))
                    {
                        g.FillRectangle(grayBrush, ex, ey, 15, 12);
                    }
                }
            }
        }
    }
}
