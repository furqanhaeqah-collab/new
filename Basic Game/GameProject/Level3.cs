using EZInput;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WMPLib;
using static System.Net.Mime.MediaTypeNames;

namespace GameProject
{
    public partial class Level3 : Form
    {
        WindowsMediaPlayer bgMusic;
        WindowsMediaPlayer sfxPlayer;
        WindowsMediaPlayer shootSound;
        GameOver Form = new GameOver();
        Bullet bullet;
        Player1 player;
        Enemy enemy;
        PictureBox e1;
        PictureBox b;
        Damage damage;
        List<PictureBox> enemylist;
        List<PictureBox> bulletlist;
        Timer respawnTimer;
        int count = 0;
        Random rnd = new Random();
        int enemySize = 60;
        int fallSpeed = 3;
        public Level3()
        {
            InitializeComponent(); 
            bullet = new Bullet();
            enemy = new Enemy();
            damage = new Damage();
            player = new Player1();
            e1 = new PictureBox();
            b = new PictureBox();
            enemylist = new List<PictureBox>();
            bulletlist = new List<PictureBox>();
            respawnTimer = new Timer();
            bgMusic = new WindowsMediaPlayer();
            sfxPlayer = new WindowsMediaPlayer();
            shootSound = new WindowsMediaPlayer();
        }
        private void SpawnEnemy()
        {
            for (int i = 0; i < 10; i++)
            {
                int x = rnd.Next(0, ClientSize.Width - enemySize);
                Rectangle area = new Rectangle(x, 0, enemySize, enemySize);
                area.Inflate(10, 60);
                if (enemylist.Any(en => en.Bounds.IntersectsWith(area))) continue;
                PictureBox ship = new PictureBox();
                ship.Size = new Size(enemySize, enemySize);
                ship.Location = new System.Drawing.Point(x, 0); 
                ship.SizeMode = PictureBoxSizeMode.StretchImage;
                ship.BackColor = Color.Transparent;
                ship.Image = Properties.Resources.enemyBlack4;
                this.Controls.Add(ship);
                ship.BringToFront();
                enemylist.Add(ship);
                return;
            }
        }
        private void MoveEnemies()
        {
            for (int i = enemylist.Count - 1; i >= 0; i--)
            {
                enemylist[i].Top += fallSpeed;
                if (enemylist[i].Top > ClientSize.Height)
                {
                    this.Controls.Remove(enemylist[i]);
                    enemylist.RemoveAt(i);
                }
            }
        }
        private void btn_Click(object sender, EventArgs e)
        {
            GameWin form = new GameWin();
            form.Show();
        }
        private void RespawnTimer_Tick(object sender, EventArgs e)
        {
            if (count < 10)
                SpawnEnemy();
            else
            {
                respawnTimer.Stop();
                foreach (var en in enemylist) this.Controls.Remove(en);
                enemylist.Clear();
                Button btn = new Button();
                btn.Text = "Level Completed";
                btn.Location = new System.Drawing.Point(250, 150);
                btn.Size = new Size(150, 40);
                btn.Click += btn_Click;
                this.Controls.Add(btn);
            }
        }
        private void Level3_Load(object sender, EventArgs e)
        {
            respawnTimer.Interval = 1500;
            respawnTimer.Tick += RespawnTimer_Tick;
            respawnTimer.Start();
            SpawnEnemy();
        }
        private void timerlevel3_Tick_1(object sender, EventArgs e)
        {

            bgMusic.URL = "bg.mp3";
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
            MoveEnemies();
            CheckCollision();
            CheckOver();
            bullet.RemoveBullet(this);
        }
        private void CheckOver()
        {
            for (int i = enemylist.Count - 1; i >= 0; i--)
            {
                PictureBox e = enemylist[i];
                if (player1.Bounds.IntersectsWith(e.Bounds))
                {
                    sfxPlayer.URL = "explosion.wav";
                    sfxPlayer.controls.play();
                    this.Controls.Remove(e);
                    enemylist.RemoveAt(i);
                    damage.ShowDamage3(this);
                    Form.Show();
                    break;
                }
            }
        }
        private async void CheckCollision()
        {
            bulletlist = bullet.GetBullet();
            for (int j = bulletlist.Count - 1; j >= 0; j--)
            {
                for (int i = enemylist.Count - 1; i >= 0; i--)
                {
                    PictureBox b = bulletlist[j];
                    PictureBox e = enemylist[i];
                    if (b.Bounds.IntersectsWith(e.Bounds))
                    {
                        sfxPlayer.URL = "explosion.wav";
                        sfxPlayer.controls.play();
                        PictureBox d = damage.ShowDamage3(this);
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
}
