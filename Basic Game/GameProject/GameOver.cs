using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GameProject
{
    public partial class GameOver : Form
    {
        public GameOver()
        {
            InitializeComponent();
        }

        private void btnEasy_Click(object sender, EventArgs e)
        {
            Level1 form = new Level1();
            form.Show();
        }

        private void btnMedium_Click(object sender, EventArgs e)
        {
            Level2 form = new Level2();
            form.Show();
        }

        private void btnDificult_Click(object sender, EventArgs e)
        {
            Level3 form = new Level3();
            form.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            StartForm form = new StartForm();
            form.Show();
        }
    }
}
