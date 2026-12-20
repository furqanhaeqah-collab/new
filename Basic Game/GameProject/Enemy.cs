using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GameProject
{
    public class Enemy
    {
        List<PictureBox> enemiesList;
        public Enemy()
        {
            enemiesList = new List<PictureBox>();
        }
        public PictureBox GetEnemyLevel1()
        {
            PictureBox enemy = new PictureBox();
            enemy.Image = Properties.Resources.enemyBlack1;
            enemy.Height = 50;
            enemy.Width = 50;
            enemy.SizeMode = PictureBoxSizeMode.StretchImage;
            enemy.BackColor = Color.Transparent;
            enemy.Top = new Random().Next(0, 5);
            enemy.Left = new Random().Next(0, 100);
            enemiesList.Add(enemy);
            return enemy;
        }
        public PictureBox GetEnemy1Level2(Level2 form)
        {
            PictureBox enemy = new PictureBox();
            enemy.Image = Properties.Resources.enemyBlack1;
            enemy.Height = 50;
            enemy.Width = 50;
            enemy.SizeMode = PictureBoxSizeMode.StretchImage;
            enemy.BackColor = Color.Transparent;
            enemy.Top = new Random().Next(0, 5);
            enemy.Left = new Random().Next(0, 100);
            enemiesList.Add(enemy);
            form.Controls.Add(enemy);
            return enemy;
        }
        public PictureBox GetEnemy2Level2(Level2 form)
        {
            PictureBox enemy = new PictureBox();
            enemy.Image = Properties.Resources.enemyBlack2;
            enemy.Height = 50;
            enemy.Width = 50;
            enemy.SizeMode = PictureBoxSizeMode.StretchImage;
            enemy.BackColor = Color.Transparent;
            enemy.Top = new Random().Next(0, 5);
            enemy.Left = new Random().Next(200, 300) + 50;
            enemiesList.Add(enemy);
            form.Controls.Add(enemy);
            return enemy;
        }
        public PictureBox GetEnemy3Level2(Level2 form)
        {
            PictureBox enemy = new PictureBox();
            enemy.Image = Properties.Resources.enemyBlack3;
            enemy.Height = 50;
            enemy.Width = 50;
            enemy.SizeMode = PictureBoxSizeMode.StretchImage;
            enemy.BackColor = Color.Transparent;
            enemy.Top = new Random().Next(0, 5);
            enemy.Left = new Random().Next(0, 500) + 50;
            enemiesList.Add(enemy);
            form.Controls.Add(enemy);
            return enemy;
        }
        public PictureBox GetEnemy4Level2(Level2 form)
        {
            PictureBox enemy = new PictureBox();
            enemy.Image = Properties.Resources.enemyBlack4;
            enemy.Height = 50;
            enemy.Width = 50;
            enemy.SizeMode = PictureBoxSizeMode.StretchImage;
            enemy.BackColor = Color.Transparent;
            enemy.Top = new Random().Next(0, 5);
            enemy.Left = new Random().Next(0, 400) + 50;
            enemiesList.Add(enemy);
            form.Controls.Add(enemy);
            return enemy;
        }
        public PictureBox GetEnemy5Level2(Level2 form)
        {
            PictureBox enemy = new PictureBox();
            enemy.Image = Properties.Resources.enemyBlack5;
            enemy.Height = 50;
            enemy.Width = 50;
            enemy.SizeMode = PictureBoxSizeMode.StretchImage;
            enemy.BackColor = Color.Transparent;
            enemy.Top = new Random().Next(0, 5);
            enemy.Left = new Random().Next(0, 500) + 50;
            enemiesList.Add(enemy);
            form.Controls.Add(enemy);
            return enemy;
        }
        public PictureBox GetEnemy1Level3(Level3 form)
        {
            PictureBox enemy = new PictureBox();
            enemy.Image = Properties.Resources.enemyBlack1;
            enemy.Height = 50;
            enemy.Width = 50;
            enemy.SizeMode = PictureBoxSizeMode.StretchImage;
            enemy.BackColor = Color.Transparent;
            enemy.Top = new Random().Next(0, 5);
            enemy.Left = new Random().Next(0, 100);
            enemiesList.Add(enemy);
            form.Controls.Add(enemy);
            return enemy;
        }
        public PictureBox GetEnemy2Level3(Level3 form)
        {
            PictureBox enemy = new PictureBox();
            enemy.Image = Properties.Resources.enemyBlack2;
            enemy.Height = 50;
            enemy.Width = 50;
            enemy.SizeMode = PictureBoxSizeMode.StretchImage;
            enemy.BackColor = Color.Transparent;
            enemy.Top = new Random().Next(0, 5);
            enemy.Left = new Random().Next(200, 300) + 50;
            enemiesList.Add(enemy);
            form.Controls.Add(enemy);
            return enemy;
        }
        public PictureBox GetEnemy3Level3(Level3 form)
        {
            PictureBox enemy = new PictureBox();
            enemy.Image = Properties.Resources.enemyBlack3;
            enemy.Height = 50;
            enemy.Width = 50;
            enemy.SizeMode = PictureBoxSizeMode.StretchImage;
            enemy.BackColor = Color.Transparent;
            enemy.Top = new Random().Next(0, 5);
            enemy.Left = new Random().Next(0, 500) + 50;
            enemiesList.Add(enemy);
            form.Controls.Add(enemy);
            return enemy;
        }
        public PictureBox GetEnemy4Level3(Level3 form)
        {
            PictureBox enemy = new PictureBox();
            enemy.Image = Properties.Resources.enemyBlack4;
            enemy.Height = 50;
            enemy.Width = 50;
            enemy.SizeMode = PictureBoxSizeMode.StretchImage;
            enemy.BackColor = Color.Transparent;
            enemy.Top = new Random().Next(0, 5);
            enemy.Left = new Random().Next(0, 400) + 50;
            enemiesList.Add(enemy);
            form.Controls.Add(enemy);
            return enemy;
        }
        public PictureBox GetEnemy5Level3(Level3 form)
        {
            PictureBox enemy = new PictureBox();
            enemy.Image = Properties.Resources.enemyBlack5;
            enemy.Height = 50;
            enemy.Width = 50;
            enemy.SizeMode = PictureBoxSizeMode.StretchImage;
            enemy.BackColor = Color.Transparent;
            enemy.Top = new Random().Next(0, 5);
            enemy.Left = new Random().Next(0, 500) + 50;
            enemiesList.Add(enemy);
            form.Controls.Add(enemy);
            return enemy;
        }
        public List<PictureBox> GetEnemyLevel3(Image img, Level3 form)
        {
            PictureBox enemy = new PictureBox();
            enemy.Image = img;
            enemy.Height = 50;
            enemy.Width = 50;
            enemy.SizeMode = PictureBoxSizeMode.StretchImage;
            enemy.BackColor = Color.Transparent;
            enemy.Top = new Random().Next(0, 5);
            enemy.Left = new Random().Next(0, 500) + 50;
            enemiesList.Add(enemy);
            form.Controls.Add(enemy);
            return enemiesList;
        }
        public List<PictureBox> GetEnemyLevel2(Image img, Level2 form)
        {
            PictureBox enemy = new PictureBox();
            enemy.Image = img;
            enemy.Height = 50;
            enemy.Width = 50;
            enemy.SizeMode = PictureBoxSizeMode.StretchImage;
            enemy.BackColor = Color.Transparent;
            enemy.Top = new Random().Next(0, 5);
            enemy.Left = new Random().Next(0, 500) + 50;
            enemiesList.Add(enemy);
            form.Controls.Add(enemy);
            return enemiesList;
        }
        public List<PictureBox> GetEnemiesList()
        {
            return enemiesList;
        }
        public void RemoveEnemies(Form Level1)
        {
            for (int i = enemiesList.Count - 1; i >= 0; i--)
            {
                PictureBox e = enemiesList[i];
                Level1.Controls.Remove(e);
                e.Dispose();
                enemiesList.RemoveAt(i);
            }
        }
        public bool HitEnemy(Form Level1, PictureBox bullet)
        {
            for (int i = enemiesList.Count - 1; i >= 0; i--)
            {
                if (bullet.Bounds.IntersectsWith(enemiesList[i].Bounds))
                {
                    PictureBox e = enemiesList[i];
                    Level1.Controls.Remove(e);
                    e.Dispose();
                    enemiesList.RemoveAt(i);
                    return true;
                }
            }
            return false;
        }
    }
}
