using System.Drawing;

namespace WindowsTankGame
{
    /// <summary>
    /// 子彈類別
    /// </summary>
    public class Bullet
    {
        public float X { get; set; }
        public float Y { get; set; }
        public Direction Direction { get; set; }
        public float Speed { get; set; }
        public bool IsPlayerBullet { get; set; }
        public bool IsActive { get; set; }
        public int Power { get; set; } // 威力 (1=普通, 2=可破鋼鐵)

        public const int Size = 8;

        public Bullet(float x, float y, Direction direction, bool isPlayerBullet, int power = 1)
        {
            X = x;
            Y = y;
            Direction = direction;
            Speed = 8f;
            IsPlayerBullet = isPlayerBullet;
            IsActive = true;
            Power = power;
        }

        public void Update()
        {
            if (!IsActive) return;

            switch (Direction)
            {
                case Direction.Up:
                    Y -= Speed;
                    break;
                case Direction.Down:
                    Y += Speed;
                    break;
                case Direction.Left:
                    X -= Speed;
                    break;
                case Direction.Right:
                    X += Speed;
                    break;
            }
        }

        public Rectangle GetBounds()
        {
            return new Rectangle((int)X, (int)Y, Size, Size);
        }

        public void Draw(Graphics g)
        {
            if (!IsActive) return;

            // 子彈顏色
            Color bulletColor = IsPlayerBullet ? Color.Yellow : Color.White;
            using (Brush brush = new SolidBrush(bulletColor))
            {
                g.FillEllipse(brush, X, Y, Size, Size);
            }
        }
    }
}
