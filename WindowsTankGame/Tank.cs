using System;
using System.Drawing;
using System.Collections.Generic;

namespace WindowsTankGame
{
    /// <summary>
    /// 坦克基底類別
    /// </summary>
    public abstract class Tank
    {
        public float X { get; set; }
        public float Y { get; set; }
        public Direction Direction { get; set; }
        public float Speed { get; set; }
        public int Health { get; set; }
        public bool IsAlive { get; set; }
        public int ShootCooldown { get; set; }
        public int MaxShootCooldown { get; set; }

        public const int Size = 32;

        protected Tank(float x, float y)
        {
            X = x;
            Y = y;
            Direction = Direction.Up;
            Speed = 2f;
            Health = 1;
            IsAlive = true;
            MaxShootCooldown = 20;
            ShootCooldown = 0;
        }

        public virtual void Update()
        {
            if (ShootCooldown > 0)
                ShootCooldown--;
        }

        public virtual bool CanShoot()
        {
            return ShootCooldown <= 0;
        }

        public virtual Bullet Shoot(bool isPlayer)
        {
            if (!CanShoot()) return null;

            ShootCooldown = MaxShootCooldown;

            float bulletX = X + Size / 2 - Bullet.Size / 2;
            float bulletY = Y + Size / 2 - Bullet.Size / 2;

            switch (Direction)
            {
                case Direction.Up:
                    bulletY = Y - Bullet.Size;
                    break;
                case Direction.Down:
                    bulletY = Y + Size;
                    break;
                case Direction.Left:
                    bulletX = X - Bullet.Size;
                    break;
                case Direction.Right:
                    bulletX = X + Size;
                    break;
            }

            return new Bullet(bulletX, bulletY, Direction, isPlayer);
        }

        public void Move(Direction dir, GameMap map, List<Tank> otherTanks)
        {
            Direction = dir;
            float newX = X;
            float newY = Y;

            switch (dir)
            {
                case Direction.Up:
                    newY -= Speed;
                    break;
                case Direction.Down:
                    newY += Speed;
                    break;
                case Direction.Left:
                    newX -= Speed;
                    break;
                case Direction.Right:
                    newX += Speed;
                    break;
            }

            // 邊界檢查
            if (newX < 0 || newX + Size > map.PixelWidth ||
                newY < 0 || newY + Size > map.PixelHeight)
                return;

            // 地圖碰撞檢查
            Rectangle newBounds = new Rectangle((int)newX, (int)newY, Size, Size);
            if (map.IsColliding(newBounds))
                return;

            // 其他坦克碰撞檢查
            foreach (var tank in otherTanks)
            {
                if (tank != this && tank.IsAlive)
                {
                    Rectangle otherBounds = new Rectangle((int)tank.X, (int)tank.Y, Size, Size);
                    if (newBounds.IntersectsWith(otherBounds))
                        return;
                }
            }

            X = newX;
            Y = newY;
        }

        public Rectangle GetBounds()
        {
            return new Rectangle((int)X, (int)Y, Size, Size);
        }

        public abstract void Draw(Graphics g);

        protected void DrawTankBody(Graphics g, Color bodyColor, Color trackColor)
        {
            // 履帶
            using (Brush trackBrush = new SolidBrush(trackColor))
            {
                switch (Direction)
                {
                    case Direction.Up:
                    case Direction.Down:
                        g.FillRectangle(trackBrush, X, Y, 8, Size);
                        g.FillRectangle(trackBrush, X + Size - 8, Y, 8, Size);
                        break;
                    case Direction.Left:
                    case Direction.Right:
                        g.FillRectangle(trackBrush, X, Y, Size, 8);
                        g.FillRectangle(trackBrush, X, Y + Size - 8, Size, 8);
                        break;
                }
            }

            // 車身
            using (Brush bodyBrush = new SolidBrush(bodyColor))
            {
                g.FillRectangle(bodyBrush, X + 6, Y + 6, Size - 12, Size - 12);
            }

            // 砲塔
            using (Brush turretBrush = new SolidBrush(Color.FromArgb(bodyColor.R / 2, bodyColor.G / 2, bodyColor.B / 2)))
            {
                g.FillEllipse(turretBrush, X + 8, Y + 8, Size - 16, Size - 16);
            }

            // 砲管
            using (Brush barrelBrush = new SolidBrush(Color.DarkGray))
            {
                switch (Direction)
                {
                    case Direction.Up:
                        g.FillRectangle(barrelBrush, X + Size / 2 - 2, Y, 4, Size / 2);
                        break;
                    case Direction.Down:
                        g.FillRectangle(barrelBrush, X + Size / 2 - 2, Y + Size / 2, 4, Size / 2);
                        break;
                    case Direction.Left:
                        g.FillRectangle(barrelBrush, X, Y + Size / 2 - 2, Size / 2, 4);
                        break;
                    case Direction.Right:
                        g.FillRectangle(barrelBrush, X + Size / 2, Y + Size / 2 - 2, Size / 2, 4);
                        break;
                }
            }
        }
    }

    /// <summary>
    /// 玩家坦克
    /// </summary>
    public class PlayerTank : Tank
    {
        public int Lives { get; set; }
        public int PowerLevel { get; set; }

        public PlayerTank(float x, float y) : base(x, y)
        {
            Lives = 3;
            PowerLevel = 1;
            Speed = 2.5f;
        }

        public override void Draw(Graphics g)
        {
            if (!IsAlive) return;

            Color bodyColor = Color.FromArgb(255, 200, 100);
            Color trackColor = Color.FromArgb(100, 80, 40);
            DrawTankBody(g, bodyColor, trackColor);
        }
    }

    /// <summary>
    /// 敵人坦克類型
    /// </summary>
    public enum EnemyType
    {
        Basic,      // 基本坦克
        Fast,       // 快速坦克
        Power,      // 強力坦克
        Armor       // 裝甲坦克
    }

    /// <summary>
    /// 敵人坦克
    /// </summary>
    public class EnemyTank : Tank
    {
        public EnemyType Type { get; set; }
        private Random random;
        private int moveTimer;
        private int directionChangeInterval;

        public EnemyTank(float x, float y, EnemyType type) : base(x, y)
        {
            Type = type;
            random = new Random(Guid.NewGuid().GetHashCode());
            moveTimer = 0;
            directionChangeInterval = random.Next(30, 90);
            Direction = Direction.Down;

            switch (type)
            {
                case EnemyType.Basic:
                    Speed = 1.5f;
                    Health = 1;
                    break;
                case EnemyType.Fast:
                    Speed = 3f;
                    Health = 1;
                    break;
                case EnemyType.Power:
                    Speed = 2f;
                    Health = 1;
                    MaxShootCooldown = 10;
                    break;
                case EnemyType.Armor:
                    Speed = 1f;
                    Health = 4;
                    break;
            }
        }

        public void UpdateAI(GameMap map, List<Tank> allTanks, PlayerTank player)
        {
            base.Update();
            moveTimer++;

            // 隨機改變方向
            if (moveTimer >= directionChangeInterval)
            {
                moveTimer = 0;
                directionChangeInterval = random.Next(30, 90);

                // 有機率朝向玩家
                if (player != null && player.IsAlive && random.NextDouble() < 0.4)
                {
                    float dx = player.X - X;
                    float dy = player.Y - Y;

                    if (Math.Abs(dx) > Math.Abs(dy))
                    {
                        Direction = dx > 0 ? Direction.Right : Direction.Left;
                    }
                    else
                    {
                        Direction = dy > 0 ? Direction.Down : Direction.Up;
                    }
                }
                else
                {
                    Direction = (Direction)random.Next(4);
                }
            }

            // 嘗試移動
            Move(Direction, map, allTanks);
        }

        public override void Draw(Graphics g)
        {
            if (!IsAlive) return;

            Color bodyColor;
            Color trackColor = Color.FromArgb(60, 60, 60);

            switch (Type)
            {
                case EnemyType.Basic:
                    bodyColor = Color.Gray;
                    break;
                case EnemyType.Fast:
                    bodyColor = Color.FromArgb(100, 150, 200);
                    break;
                case EnemyType.Power:
                    bodyColor = Color.FromArgb(200, 100, 100);
                    break;
                case EnemyType.Armor:
                    bodyColor = Color.FromArgb(100, 200, 100);
                    break;
                default:
                    bodyColor = Color.Gray;
                    break;
            }

            DrawTankBody(g, bodyColor, trackColor);

            // 裝甲坦克顯示血量
            if (Type == EnemyType.Armor && Health > 1)
            {
                using (Font font = new Font("Arial", 8, FontStyle.Bold))
                using (Brush brush = new SolidBrush(Color.White))
                {
                    g.DrawString(Health.ToString(), font, brush, X + Size / 2 - 4, Y + Size / 2 - 6);
                }
            }
        }
    }
}
