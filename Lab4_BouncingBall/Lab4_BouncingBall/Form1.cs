using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab4_BouncingBall
{
    public partial class Form1 : Form
    {
        private float ballX = 120f;
        private float ballY = 120f;
        private float vx = 5f;
        private float vy = 4f;
        private const int BallDiameter = 44;

        private readonly Rectangle arena = new Rectangle(20, 70, 740, 340);

        public Form1()
        {
            InitializeComponent();

            this.Text = "Lab 4 - Bouncing Ball Animation";
            this.ClientSize = new Size(780, 430);
            this.DoubleBuffered = true;
            this.StartPosition = FormStartPosition.CenterScreen;

            if (timerBall != null)
            {
                timerBall.Interval = 20;
                timerBall.Tick -= timerBall_Tick;
                timerBall.Tick += timerBall_Tick;
            }

            if (trkSpeed != null)
            {
                trkSpeed.Minimum = 1;
                trkSpeed.Maximum = 20;
                trkSpeed.Value = 6;
                trkSpeed.Scroll -= trkSpeed_Scroll;
                trkSpeed.Scroll += trkSpeed_Scroll;
            }

            UpdateSpeedLabel();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            timerBall.Start();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            timerBall.Stop();
        }

        private void trkSpeed_Scroll(object sender, EventArgs e)
        {
            UpdateSpeedLabel();
        }

        private void UpdateSpeedLabel()
        {
            if (lblSpeed != null && trkSpeed != null)
            {
                lblSpeed.Text = $"Speed: {trkSpeed.Value}";
            }
        }

        private void timerBall_Tick(object sender, EventArgs e)
        {
            float speed = trkSpeed != null ? trkSpeed.Value : 6f;

            // Normalize direction so changing the slider adjusts speed smoothly
            double magnitude = Math.Sqrt(vx * vx + vy * vy);
            if (magnitude > 0.0001)
            {
                vx = (float)(vx / magnitude * speed);
                vy = (float)(vy / magnitude * speed);
            }

            ballX += vx;
            ballY += vy;

            // Bounce off left/right edges
            if (ballX <= arena.Left)
            {
                ballX = arena.Left;
                vx = Math.Abs(vx);
            }
            else if (ballX + BallDiameter >= arena.Right)
            {
                ballX = arena.Right - BallDiameter;
                vx = -Math.Abs(vx);
            }

            // Bounce off top/bottom edges
            if (ballY <= arena.Top)
            {
                ballY = arena.Top;
                vy = Math.Abs(vy);
            }
            else if (ballY + BallDiameter >= arena.Bottom)
            {
                ballY = arena.Bottom - BallDiameter;
                vy = -Math.Abs(vy);
            }

            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Draw bounding box
            g.FillRectangle(Brushes.WhiteSmoke, arena);
            using (Pen borderPen = new Pen(Color.SlateGray, 2))
            {
                g.DrawRectangle(borderPen, arena);
            }

            // Draw ball
            g.FillEllipse(Brushes.DodgerBlue, ballX, ballY, BallDiameter, BallDiameter);
            g.DrawEllipse(Pens.Navy, ballX, ballY, BallDiameter, BallDiameter);
        }
    }
}