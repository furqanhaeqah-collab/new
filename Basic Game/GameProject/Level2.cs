using EZInput;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WMPLib;

namespace GameProject
{
    public partial class Level2 : Form
    {
        WindowsMediaPlayer bgMusic;
        WindowsMediaPlayer sfxPlayer;
        WindowsMediaPlayer shootSound;
        Bullet bullet;
        Player1 player;
        Enemy enemy;
        PictureBox e1;
        PictureBox b;
        Damage damage;
        List<PictureBox> enemylist;
        Timer respawnTimer;
        int count = 0;
        public Level2()
        {
            InitializeComponent();
            bullet = new Bullet();
            enemy = new Enemy();
            damage = new Damage();
            player = new Player1();
            e1 = new PictureBox();
            b = new PictureBox();
            enemylist = new List<PictureBox>();
            respawnTimer = new Timer();
            bgMusic = new WindowsMediaPlayer();
            sfxPlayer = new WindowsMediaPlayer();
            shootSound = new WindowsMediaPlayer();
        }
        private void LoadEnemies()
        {
            if (count < 10)
            {
                enemy.GetEnemy1Level2(this);
                enemy.GetEnemy2Level2(this);
                enemy.GetEnemy3Level2(this);
                enemy.GetEnemy4Level2(this);
                enemy.GetEnemy5Level2(this);
                enemylist = enemy.GetEnemiesList();
            }
            else
            {
                Button btn = new Button();
                btn.Text = "Level Completed"; 
                btn.Location = new System.Drawing.Point(250, 150);
                btn.Size = new Size(150, 40);
                btn.Click += btn_Click;
                this.Controls.Add(btn);
            }
        }
        private void btn_Click(object sender, EventArgs e)
        {
            GameWin form = new GameWin();
            form.Show();
        }
        private void RespawnTimer_Tick(object sender, EventArgs e)
        {
            if (enemylist.Count == 0)
            {
                LoadEnemies();
            }
        }
        private void Level2_Load(object sender, EventArgs e)
        {
            LoadEnemies();
            respawnTimer.Interval = 3000;
            respawnTimer.Tick += RespawnTimer_Tick;
            respawnTimer.Start();
        }
        private void timerlevel2_Tick(object sender, EventArgs e)
        {
            bgMusic.URL = "background.mp3";
            bgMusic.settings.setMode("loop", true);
            bgMusic.controls.play();
            if (Keyboard.IsKeyPressed(Key.UpArrow))
            {
                player.MoveUp(player1);
            }
            if (Keyboard.IsKeyPressed(Key.DownArrow))
            {
                player.MoveDown(player1);
            }
            if (Keyboard.IsKeyPressed(Key.LeftArrow))
            {
                player.MoveLeft(player1);
            }
            if (Keyboard.IsKeyPressed(Key.RightArrow))
            {
                player.MoveRight(player1);
            }
            if (Keyboard.IsKeyPressed(Key.Space))
            {
                b = bullet.FireBullet(player1, this);
                this.Controls.Add(b);
                shootSound.URL = "laser.wav";
                shootSound.controls.play();
            }
            bullet.MoveBullets();
            bullet.MoveBullets();
            CheckCollision();
            bullet.RemoveBullet(this);
        }
        private async void CheckCollision()
        {
            for (int i = enemylist.Count - 1; i >= 0; i--)
            {
                PictureBox e = enemylist[i];
                if (b.Bounds.IntersectsWith(e.Bounds))
                {
                    sfxPlayer.URL = "explosion.wav";
                    sfxPlayer.controls.play();
                    PictureBox d = damage.ShowDamage2(this);
                    this.Controls.Add(d);
                    d.Location = e.Location;
                    await Task.Delay(2000);
                    this.Controls.Remove(d);
                    this.Controls.Remove(e);
                    enemylist.RemoveAt(i);
                    this.Controls.Remove(b);
                    count++;
                    break;
                }
            }
        }
    }
}
