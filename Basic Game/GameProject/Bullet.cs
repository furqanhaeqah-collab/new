using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GameProject
{
    public class Bullet
    {
        List<PictureBox> Fire;
        public Bullet()
        {
            Fire = new List<PictureBox>();
        }
        public PictureBox FireBullet(PictureBox player1, Form form)
        {
            Image fire = Properties.Resources.laserRed13;
            PictureBox bullet = new PictureBox();
            bullet.Image = fire;
            bullet.Height = 40;
            bullet.Width = 10;
            bullet.SizeMode = PictureBoxSizeMode.StretchImage;
            bullet.BackColor = Color.Transparent;
            bullet.Left = player1.Left + (player1.Width / 2) - 5;
            bullet.Top = player1.Top;
            Fire.Add(bullet);
            return bullet;
        }
        public void MoveBullets()
        {
            foreach (PictureBox fire1 in Fire)
            {
                fire1.Top -= 10;
            }
        }
        public void RemoveBullet(Form Level1)
        {
            for (int i = Fire.Count - 1; i >= 0; i--)
            {
                if (Fire[i].Bottom < 0)
                {
                    PictureBox b = Fire[i];
                    Level1.Controls.Remove(b);
                    b.Dispose();
                    Fire.RemoveAt(i);
                }
            }
        }
        public List<PictureBox> GetBullet()
        {
            return Fire;
        }
        public void HitBullet(Form Level1)
        {
            for (int i = Fire.Count - 1; i >= 0; i--)
            {
                PictureBox b = Fire[i];
                Level1.Controls.Remove(b);
                b.Dispose();
                Fire.RemoveAt(i);
            }
        }
    }
}
