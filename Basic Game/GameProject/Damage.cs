using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GameProject
{
    public class Damage
    {
        List<PictureBox> DamageList;
        public Damage()
        {
            DamageList = new List<PictureBox>();
        }
        public PictureBox ShowDamage2(Level2 form)
        {
            PictureBox Damage = new PictureBox();
            Damage.Image = Properties.Resources.playerShip1_damage3;
            Damage.Height = 100;
            Damage.Width = 150;
            Damage.SizeMode = PictureBoxSizeMode.StretchImage;
            Damage.BackColor = Color.Transparent;
            Damage.Top = new Random().Next(0, 5);
            Damage.Left = new Random().Next(0, 100);
            DamageList.Add(Damage);
            return Damage;    
        }
        public PictureBox ShowDamage3(Level3 form)
        {
            PictureBox Damage = new PictureBox();
            Damage.Image = Properties.Resources.playerShip1_damage3;
            Damage.Height = 100;
            Damage.Width = 150;
            Damage.SizeMode = PictureBoxSizeMode.StretchImage;
            Damage.BackColor = Color.Transparent;
            Damage.Top = new Random().Next(0, 5);
            Damage.Left = new Random().Next(0, 100);
            DamageList.Add(Damage);
            return Damage;
        }
        public PictureBox ShowDamage1(Level1 form)
        {
            PictureBox Damage = new PictureBox();
            Damage.Image = Properties.Resources.playerShip1_damage3;
            Damage.Height = 100;
            Damage.Width = 150;
            Damage.SizeMode = PictureBoxSizeMode.StretchImage;
            Damage.BackColor = Color.Transparent;
            Damage.Top = new Random().Next(0, 5);
            Damage.Left = new Random().Next(0, 100);
            DamageList.Add(Damage);
            return Damage;
        }
    }
}
