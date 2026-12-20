
using EZInput;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gameProject
{
    public partial class Form1 : Form
    {
        List<PictureBox> pictureBoxes = new List<PictureBox>();
        List<PictureBox> enemies = new List<PictureBox>();
        List<PictureBox> explosions = new List<PictureBox>();

        int shootCooldown = 0;
        int enemyCooldown = 0;

        Bitmap bulletImg;
        Image[] enemyImages;

        Random rnd = new Random();

        bool gameOver = false;
        bool gameWon = false;

        int score = 0;
        int winningScore = 100;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            enemyImages = new Image[]
            {
                Properties.Resources.enemy,
                Properties.Resources.enemy2,
                Properties.Resources.enemy3
            };

            bulletImg = new Bitmap(Properties.Resources.bullet);

            for (int x = 0; x < bulletImg.Width; x++)
            {
                for (int y = 0; y < bulletImg.Height; y++)
                {
                    Color c = bulletImg.GetPixel(x, y);

                    if (c.R > 200 && c.G > 200 && c.B > 200)
                    {
                        bulletImg.SetPixel(x, y, Color.Transparent);
                    }
                }
            }

            score = 0;
            this.Text = "GALAXY STRIKE | Score: 0";
        }

        // SCORE SYSTEM
        private void UpdateScore()
        {
            score += 10;

            this.Text = "GALAXY STRIKE | Score: " + score;

            if (score >= winningScore)
            {
                WinGame();
            }
        }

        // EXPLOSION
        private void CreateExplosion(Rectangle area)
        {
            PictureBox ex = new PictureBox();

            ex.Width = 60;
            ex.Height = 60;

            ex.BackColor = Color.Transparent;
            ex.Image = Properties.Resources.explosion;
            ex.SizeMode = PictureBoxSizeMode.StretchImage;

            ex.Left = area.Left + area.Width / 2 - ex.Width / 2;
            ex.Top = area.Top + area.Height / 2 - ex.Height / 2;

            ex.Tag = 8;

            this.Controls.Add(ex);
            ex.BringToFront();

            explosions.Add(ex);
        }

        private void UpdateExplosions()
        {
            for (int i = explosions.Count - 1; i >= 0; i--)
            {
                int left = (int)explosions[i].Tag - 1;

                explosions[i].Tag = left;

                if (left <= 0)
                {
                    this.Controls.Remove(explosions[i]);
                    explosions[i].Dispose();

                    explosions.RemoveAt(i);
                }
            }
        }

        // GAME OVER
        private async void GameOver()
        {
            if (gameOver || gameWon)
                return;

            gameOver = true;

            timer1.Stop();

            await Task.Delay(500);

            PictureBox go = new PictureBox();

            go.Image = Properties.Resources.gameOver;
            go.SizeMode = PictureBoxSizeMode.Zoom;
            go.BackColor = Color.Transparent;

            go.Width = 400;
            go.Height = 300;

            go.Left = (this.ClientSize.Width - go.Width) / 2;
            go.Top = (this.ClientSize.Height - go.Height) / 2;

            this.Controls.Add(go);
            go.BringToFront();
        }

        // YOU WIN
        private async void WinGame()
        {
            if (gameWon || gameOver)
                return;

            gameWon = true;

            timer1.Stop();

            await Task.Delay(500);

            PictureBox win = new PictureBox();

            win.Image = Properties.Resources.wingame;
            win.SizeMode = PictureBoxSizeMode.Zoom;
            win.BackColor = Color.Transparent;

            win.Width = 500;
            win.Height = 350;

            win.Left = (this.ClientSize.Width - win.Width) / 2;
            win.Top = (this.ClientSize.Height - win.Height) / 2;

            this.Controls.Add(win);
            win.BringToFront();
        }

        // GAME TIMER
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (gameOver || gameWon)
            {
                UpdateExplosions();
                return;
            }

            if (shootCooldown > 0)
                shootCooldown--;

            // PLAYER MOVEMENT
            if (Keyboard.IsKeyPressed(Key.LeftArrow))
                player1.Left -= 15;

            if (Keyboard.IsKeyPressed(Key.RightArrow))
                player1.Left += 15;

            if (Keyboard.IsKeyPressed(Key.UpArrow))
                player1.Top -= 15;

            if (Keyboard.IsKeyPressed(Key.DownArrow))
                player1.Top += 15;

            // PLAYER BOUNDARIES
            if (player1.Left < 0)
                player1.Left = 0;

            if (player1.Right > this.ClientSize.Width)
                player1.Left = this.ClientSize.Width - player1.Width;

            if (player1.Top < 0)
                player1.Top = 0;

            if (player1.Bottom > this.ClientSize.Height)
                player1.Top = this.ClientSize.Height - player1.Height;

            // BULLET SHOOTING
            if (Keyboard.IsKeyPressed(Key.Space) && shootCooldown == 0)
            {
                PictureBox bullet = new PictureBox();

                bullet.Width = 10;
                bullet.Height = 20;

                bullet.BackColor = Color.Transparent;
                bullet.Image = bulletImg;
                bullet.SizeMode = PictureBoxSizeMode.StretchImage;

                bullet.Left = player1.Left + (player1.Width / 2) - 5;
                bullet.Top = player1.Top;

                this.Controls.Add(bullet);
                bullet.BringToFront();

                pictureBoxes.Add(bullet);

                shootCooldown = 4;
            }

            // CREATE ENEMIES
            if (enemyCooldown > 0)
                enemyCooldown--;

            if (enemyCooldown == 0)
            {
                PictureBox enemy = new PictureBox();

                enemy.Width = 40;
                enemy.Height = 40;

                enemy.BackColor = Color.Transparent;

                enemy.Image = enemyImages[rnd.Next(enemyImages.Length)];

                enemy.SizeMode = PictureBoxSizeMode.StretchImage;

                enemy.Left = rnd.Next(
                    0,
                    Math.Max(1, this.ClientSize.Width - enemy.Width)
                );

                enemy.Top = -50;

                this.Controls.Add(enemy);
                enemy.BringToFront();

                enemies.Add(enemy);

                enemyCooldown = 40;
            }

            // MOVE BULLETS
            for (int i = pictureBoxes.Count - 1; i >= 0; i--)
            {
                PictureBox b = pictureBoxes[i];

                b.Top -= 40;

                if (b.Bottom < 0)
                {
                    this.Controls.Remove(b);
                    b.Dispose();

                    pictureBoxes.RemoveAt(i);
                }
            }

            // MOVE ENEMIES
            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                enemies[i].Top += 8;

                if (enemies[i].Top > this.ClientSize.Height)
                {
                    this.Controls.Remove(enemies[i]);
                    enemies[i].Dispose();

                    enemies.RemoveAt(i);
                }
            }

            // BULLET HITS ENEMY
            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                for (int j = pictureBoxes.Count - 1; j >= 0; j--)
                {
                    if (enemies[i].Bounds.IntersectsWith(pictureBoxes[j].Bounds))
                    {
                        CreateExplosion(enemies[i].Bounds);

                        this.Controls.Remove(enemies[i]);
                        enemies[i].Dispose();
                        enemies.RemoveAt(i);

                        this.Controls.Remove(pictureBoxes[j]);
                        pictureBoxes[j].Dispose();
                        pictureBoxes.RemoveAt(j);

                        UpdateScore();

                        if (gameWon)
                            return;

                        break;
                    }
                }
            }

            // ENEMY HITS PLAYER
            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                if (enemies[i].Bounds.IntersectsWith(player1.Bounds))
                {
                    CreateExplosion(player1.Bounds);
                    CreateExplosion(enemies[i].Bounds);

                    this.Controls.Remove(enemies[i]);
                    enemies[i].Dispose();
                    enemies.RemoveAt(i);

                    player1.Visible = false;

                    GameOver();

                    return;
                }
            }

            UpdateExplosions();
        }
    }
}
