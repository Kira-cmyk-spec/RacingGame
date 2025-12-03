using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RacingGame
{
    public partial class Form1 : Form
    {
        private Point pos;
        private bool dragging, lose=false;
        private int countscore = 0;

        public Form1()
        {
            InitializeComponent();
            pictureBox1.MouseDown += MouseClickDown;
            pictureBox1.MouseUp += MouseClickUp;
            pictureBox1.MouseMove += MouseClickMove;
            pictureBox3.MouseDown += MouseClickDown;
            pictureBox3.MouseUp += MouseClickUp;
            pictureBox3.MouseMove += MouseClickMove;
            Fail.Visible = false;
            restart.Visible = false;
            KeyPreview = true;
        }

        private void MouseClickDown(object sender, MouseEventArgs e)
        {
            dragging = true;
            pos.X = e.X;
            pos.Y = e.Y;
        }
        private void MouseClickUp(object sender, MouseEventArgs e)
        {
            dragging = false;
        }
        private void MouseClickMove(object sender, MouseEventArgs e)
        {
            if (dragging)
            {
                Point CurrPoint = PointToScreen(new Point(e.X, e.Y));
                this.Location = new Point(CurrPoint.X - pos.X+ pictureBox1.Left, CurrPoint.Y - pos.Y);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Escape)
            { 
                this.Close();
            }
        }

       

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
           
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            int speed = 5;
            pictureBox1.Left -= speed;
            pictureBox3.Left -= speed;
            int carspeed = 5;
            enemy1.Left -= carspeed;
            enemy2.Left -= carspeed;
            enemy3.Left -= carspeed;
            enemy4.Left -= carspeed;

            money.Left -= speed;
            if (money.Left <= -840)
            {
                money.Left = 1000;
                Random rand = new Random();
                money.Top = rand.Next(12, 495);
            }

            if (pictureBox1.Left <= -840)
            {
                pictureBox1.Left = 0;
                pictureBox3.Left = 840;
            }
            if(enemy1.Left <= -840)
            {
                enemy1.Left = 1100;
                Random rand = new Random();
                enemy1.Top = rand.Next(12, 495);
            }
            if (enemy2.Left <= -840)
            {
                enemy2.Left = 1500;           
                Random rand = new Random();
                enemy2.Top = rand.Next(12, 495);
            }
            if (enemy3.Left <= -840)
            {
                enemy3.Left = 2000;
                Random rand = new Random();
                enemy3.Top = rand.Next(12, 495);
            }
            if (enemy4.Left <= -840)
            {
                enemy4.Left = 1000;
                Random rand = new Random();
                enemy4.Top = rand.Next(12, 495);
            }

            if(player.Bounds.IntersectsWith(enemy1.Bounds) || player.Bounds.IntersectsWith(enemy2.Bounds) || player.Bounds.IntersectsWith(enemy3.Bounds) || player.Bounds.IntersectsWith(enemy4.Bounds) )
            {
                timer.Enabled = false;
                Fail.Visible = true;
                restart.Visible = true;
                lose = true;
            }
            if(player.Bounds.IntersectsWith(money.Bounds))
            {
                countscore++;
                score.Text = "score: " + countscore.ToString();
                money.Left = 1000;
                Random rand = new Random();
                money.Top = rand.Next(12, 495);
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (lose) return;
            int speed = 20;
            if((e.KeyCode == Keys.Left || e.KeyCode == Keys.A) && player.Left > 10)
            {
                player.Left -= speed;
            }
            else if ((e.KeyCode == Keys.Right || e.KeyCode == Keys.D) && player.Right < 830)
            {
                player.Left += speed;
            }
            else if ((e.KeyCode == Keys.Down || e.KeyCode == Keys.S) && player.Bottom < 620)
            {
                player.Top += speed;
            }
            else if ((e.KeyCode == Keys.Up || e.KeyCode == Keys.W) && player.Top > 20)
            {
                player.Top -= speed;
            }
        }
        
        private void restart_Click(object sender, EventArgs e)
        {
            enemy2.Left = 1500;
            enemy1.Left = 1100;
            enemy4.Left = 1000;
            enemy3.Left = 2000;
            Fail.Visible = false;
            restart.Visible = false; 
            timer.Enabled = true;
            lose = false;
            countscore = 0;
            score.Text = "score: 0";
            money.Left = 1000;
            Random rand = new Random();
            money.Top = rand.Next(12, 495);

        }
    }
}
