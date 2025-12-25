using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsTankGame
{
    public partial class Form1 : Form
    {
        private GameEngine gameEngine;
        private Timer gameTimer;
        private BufferedGraphicsContext context;
        private BufferedGraphics buffer;
        private HashSet<Keys> pressedKeys;

        public Form1()
        {
            InitializeComponent();
            InitializeGame();
        }

        private void InitializeGame()
        {
            // 設定表單屬性
            this.Text = "坦克大決戰 - Battle City";
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.KeyPreview = true;

            // 設定遊戲區域大小 (26x26 tiles * 16 pixels + HUD區域)
            this.ClientSize = new Size(26 * 16 + 100, 26 * 16);

            // 初始化遊戲引擎
            gameEngine = new GameEngine();
            pressedKeys = new HashSet<Keys>();

            // 設定雙緩衝
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | 
                          ControlStyles.UserPaint | 
                          ControlStyles.OptimizedDoubleBuffer, true);

            context = BufferedGraphicsManager.Current;
            context.MaximumBuffer = new Size(this.ClientSize.Width + 1, this.ClientSize.Height + 1);
            buffer = context.Allocate(this.CreateGraphics(), this.ClientRectangle);

            // 設定遊戲計時器 (約60 FPS)
            gameTimer = new Timer();
            gameTimer.Interval = 16;
            gameTimer.Tick += GameTimer_Tick;
            gameTimer.Start();

            // 註冊事件
            this.KeyDown += Form1_KeyDown;
            this.KeyUp += Form1_KeyUp;
            this.Paint += Form1_Paint;
            this.Resize += Form1_Resize;
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            if (buffer != null)
            {
                buffer.Dispose();
                context.MaximumBuffer = new Size(this.ClientSize.Width + 1, this.ClientSize.Height + 1);
                buffer = context.Allocate(this.CreateGraphics(), this.ClientRectangle);
            }
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            // 處理持續按鍵的移動
            HandleMovement();

            // 更新遊戲
            gameEngine.Update();

            // 重繪
            this.Invalidate();
        }

        private void HandleMovement()
        {
            if (gameEngine.State != GameState.Playing) return;

            if (pressedKeys.Contains(Keys.Up) || pressedKeys.Contains(Keys.W))
            {
                gameEngine.PlayerMove(Direction.Up);
            }
            else if (pressedKeys.Contains(Keys.Down) || pressedKeys.Contains(Keys.S))
            {
                gameEngine.PlayerMove(Direction.Down);
            }
            else if (pressedKeys.Contains(Keys.Left) || pressedKeys.Contains(Keys.A))
            {
                gameEngine.PlayerMove(Direction.Left);
            }
            else if (pressedKeys.Contains(Keys.Right) || pressedKeys.Contains(Keys.D))
            {
                gameEngine.PlayerMove(Direction.Right);
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            pressedKeys.Add(e.KeyCode);

            switch (e.KeyCode)
            {
                case Keys.Enter:
                    if (gameEngine.State == GameState.Title || 
                        gameEngine.State == GameState.GameOver)
                    {
                        gameEngine.StartGame();
                    }
                    break;

                case Keys.Space:
                case Keys.J:
                    gameEngine.PlayerShoot();
                    break;

                case Keys.P:
                case Keys.Escape:
                    if (gameEngine.State == GameState.Playing)
                    {
                        gameEngine.State = GameState.Paused;
                    }
                    else if (gameEngine.State == GameState.Paused)
                    {
                        gameEngine.State = GameState.Playing;
                    }
                    break;
            }
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            pressedKeys.Remove(e.KeyCode);
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            // 使用雙緩衝繪製
            gameEngine.Draw(buffer.Graphics);
            buffer.Render(e.Graphics);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            gameTimer?.Stop();
            gameTimer?.Dispose();
            buffer?.Dispose();
            base.OnFormClosing(e);
        }
    }
}
