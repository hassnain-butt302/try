using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SnakeGame
{
    public partial class Form1 : Form
    {
        private const int cellSize = 20;
        private const int gridWidth = 20;
        private const int gridHeight = 20;

        private List<Point> snake;
        private Point food;
        private string direction = "Right";
        private bool gameOver = false;
        private bool paused = false;

        private int score = 0;
        private int highScore = 0;

        Timer gameTimer = new Timer();
        Random rand = new Random();

        public Form1()
        {
            InitializeComponent();
            StartGame();
        }

        private void StartGame()
        {
            snake = new List<Point>
            {
                new Point(5, 5),
                new Point(4, 5),
                new Point(3, 5)
            };

            direction = "Right";
            score = 0;
            gameOver = false;
            paused = false;

            GenerateFood();

            gameTimer.Interval = 150;
            gameTimer.Tick += GameLoop;
            gameTimer.Start();

            this.Invalidate();
        }

        private void GenerateFood()
        {
            food = new Point(rand.Next(gridWidth), rand.Next(gridHeight));
        }

        private void GameLoop(object sender, EventArgs e)
        {
            if (gameOver || paused) return;

            MoveSnake();
            CheckCollision();
            this.Invalidate();
        }

        private void MoveSnake()
        {
            Point head = snake[0];

            Point newHead = direction switch
            {
                "Up" => new Point(head.X, head.Y - 1),
                "Down" => new Point(head.X, head.Y + 1),
                "Left" => new Point(head.X - 1, head.Y),
                _ => new Point(head.X + 1, head.Y)
            };

            snake.Insert(0, newHead);

            if (newHead == food)
            {
                score += 10;
                if (score > highScore) highScore = score;
                GenerateFood();
            }
            else
            {
                snake.RemoveAt(snake.Count - 1);
            }
        }

        private void CheckCollision()
        {
            Point head = snake[0];

            if (head.X < 0 || head.Y < 0 || head.X >= gridWidth || head.Y >= gridHeight)
                EndGame();

            for (int i = 1; i < snake.Count; i++)
            {
                if (head == snake[i])
                    EndGame();
            }
        }

        private void EndGame()
        {
            gameOver = true;
            gameTimer.Stop();
            MessageBox.Show($"Game Over!\nScore: {score}", "Snake Game");
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            for (int x = 0; x < gridWidth; x++)
            {
                for (int y = 0; y < gridHeight; y++)
                {
                    g.DrawRectangle(Pens.Gray, x * cellSize, y * cellSize, cellSize, cellSize);
                }
            }

            foreach (Point p in snake)
            {
                g.FillRectangle(Brushes.Green, p.X * cellSize, p.Y * cellSize, cellSize, cellSize);
            }

            g.FillRectangle(Brushes.Red, food.X * cellSize, food.Y * cellSize, cellSize, cellSize);

            g.DrawString($"Score: {score}", Font, Brushes.Black, 420, 20);
            g.DrawString($"High Score: {highScore}", Font, Brushes.Black, 420, 50);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Up && direction != "Down") direction = "Up";
            if (keyData == Keys.Down && direction != "Up") direction = "Down";
            if (keyData == Keys.Left && direction != "Right") direction = "Left";
            if (keyData == Keys.Right && direction != "Left") direction = "Right";

            if (keyData == Keys.Space)
                paused = !paused;

            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}