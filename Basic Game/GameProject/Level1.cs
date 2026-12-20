using EZInput;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WMPLib;

namespace GameProject
{
    public partial class Level1 : Form
    {
        WindowsMediaPlayer bgMusic;
        WindowsMediaPlayer sfxPlayer;
        Bullet bullet;
        Player1 player;
        Enemy enemy;
        Damage damage;
        PictureBox e1;
        PictureBox b;
        bool isHintsShown = false;
        bool isShowLeft = false;
        bool isShowRight = false;
        bool isShowUp = false;
        bool isShowDown = false;
        int count = 0;
        int icount = 0;
        public Level1()
        {
            InitializeComponent();
            bullet = new Bullet();
            enemy = new Enemy();
            damage = new Damage();
            player = new Player1();
            e1 = new PictureBox();
            b = new PictureBox();
            bgMusic = new WindowsMediaPlayer();
            sfxPlayer = new WindowsMediaPlayer();
            bgMusic.URL = "background.mp3";
            bgMusic.settings.setMode("loop", true);
            bgMusic.controls.play();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            lbltxt.Visible = true;
        }
        private async void timer1_Tick(object sender, EventArgs e)
        {
            SoundPlayer shootSound = new SoundPlayer("laser.wav");
            sfxPlayer.URL = "explosion.mp3";
            if (Keyboard.IsKeyPressed(Key.UpArrow))
            {
                player.MoveUp(player1);
                if(!isShowUp)
                {
                    lbltxt.Visible = false;
                    lbltxt.Text = "Press Down Arrow to move down";
                    lbltxt.Visible = true;
                    isShowUp = true;
                }
            }
            if(Keyboard.IsKeyPressed(Key.DownArrow))
            {
                player.MoveDown(player1);
                if(!isShowDown)
                {
                    lbltxt.Visible = false;
                    lbltxt.Text = "Press Left Arrow to move left";
                    lbltxt.Visible = true;
                    isShowDown = true;
                }
            }
            if (Keyboard.IsKeyPressed(Key.LeftArrow))
            {
                player.MoveLeft(player1);
                if(!isShowLeft)
                {
                    lbltxt.Visible = false;
                    lbltxt.Text = "Press Right Arrow to move right";
                    lbltxt.Visible = true;
                    isShowLeft = true;
                }
            }
            if (Keyboard.IsKeyPressed(Key.RightArrow))
            {
                player.MoveRight(player1);
                if(!isShowRight)
                {
                    lbltxt.Visible = false;
                    lbltxt.Text = "Press Space to shoot";
                    lbltxt.Visible = true;
                    isShowRight = true;
                }
            }
            if(Keyboard.IsKeyPressed(Key.Space))
            {
                b = bullet.FireBullet(player1, this);
                this.Controls.Add(b);
                if(!isHintsShown)
                {
                    lbltxt.Visible = false;
                    lbltxt.Text = "Hit the enemies to win the level";
                    lbltxt.Visible = true;
                    await Task.Delay(4000);
                    lbltxt.Visible = false;
                    isHintsShown = true;
                }
                shootSound.Play();
            }
            if (isHintsShown && icount == 0)
            {
                e1 = enemy.GetEnemyLevel1();
                this.Controls.Add(e1);
                icount++;
            }
            bullet.MoveBullets();
            if(b.Bounds.IntersectsWith(e1.Bounds))
            {
                PictureBox d = damage.ShowDamage1(this);
                d.Location = e1.Location;
                this.Controls.Add(d);
                await Task.Delay(2000);
                this.Controls.Remove(d);
                bullet.HitBullet(this);
                enemy.RemoveEnemies(this);
                sfxPlayer.controls.play();
                count++;
            }
            if (count > 2)
            {
                GameWin form = new GameWin();
                form.Show();
            }
            bullet.RemoveBullet(this);
        }
    }
}
