using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GameProject
{
    public class Player1
    {
        public void MoveUp(PictureBox player1)
        {
            player1.Top -= 10;
        }
        public void MoveDown(PictureBox player1)
        {
            player1.Top += 10;
        }
        public void MoveLeft(PictureBox player1)
        {
            player1.Left -= 10;
        }
        public void MoveRight(PictureBox player1)
        {
            player1.Left += 10;
        }
    }
}
