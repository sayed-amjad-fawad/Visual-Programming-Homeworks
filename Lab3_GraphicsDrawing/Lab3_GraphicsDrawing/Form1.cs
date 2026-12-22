using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab3_GraphicsDrawing
{
    public partial class Form1 : Form
    {
        private Timer animationTimer;
        private int carX = -150;   // Start off-screen to the left
        private int carSpeed = 4;  // Pixels per tick

        public Form1()
        {
            InitializeComponent();

            // Form setup
            this.Text = "Lab 3 - Graphics Drawing";
            this.ClientSize = new Size(800, 450);
            this.DoubleBuffered = true; // Prevents flickering during animation
            this.StartPosition = FormStartPosition.CenterScreen;

            // Animation timer setup
            animationTimer = new Timer();
            animationTimer.Interval = 20; // ~50 FPS
            animationTimer.Tick += AnimationTimer_Tick;
            animationTimer.Start();
        }

        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            carX += carSpeed;

            // Wrap the car back to the left once it leaves the right edge
            if (carX > this.ClientSize.Width + 20)
            {
                carX = -160;
            }

            // Redraw the form
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // 1. Sky and Grass Background
            g.Clear(Color.SkyBlue);
            g.FillRectangle(Brushes.ForestGreen, 0, 290, this.ClientSize.Width, this.ClientSize.Height - 290);

            // 2. Sun (with rays)
            DrawSun(g, 660, 40, 70);

            // 3. Road (with dashed center line)
            DrawRoad(g, 0, 340, this.ClientSize.Width, 85);

            // 4. House
            DrawHouse(g, 140, 175);

            // 5. Tree
            DrawTree(g, 480, 170);

            // 6. Animated Car
            DrawCar(g, carX, 325);
        }

        private void DrawSun(Graphics g, int x, int y, int diameter)
        {
            g.FillEllipse(Brushes.Gold, x, y, diameter, diameter);
            using (Pen rayPen = new Pen(Color.Gold, 3))
            {
                int cx = x + diameter / 2;
                int cy = y + diameter / 2;
                int r1 = diameter / 2 + 8;
                int r2 = diameter / 2 + 22;

                for (int angle = 0; angle < 360; angle += 30)
                {
                    double rad = angle * Math.PI / 180.0;
                    float x1 = cx + (float)(Math.Cos(rad) * r1);
                    float y1 = cy + (float)(Math.Sin(rad) * r1);
                    float x2 = cx + (float)(Math.Cos(rad) * r2);
                    float y2 = cy + (float)(Math.Sin(rad) * r2);
                    g.DrawLine(rayPen, x1, y1, x2, y2);
                }
            }
        }

        private void DrawRoad(Graphics g, int x, int y, int width, int height)
        {
            // Asphalt
            g.FillRectangle(Brushes.DimGray, x, y, width, height);

            // Top and bottom curb lines
            using (Pen curbPen = new Pen(Color.White, 3))
            {
                g.DrawLine(curbPen, x, y + 2, width, y + 2);
                g.DrawLine(curbPen, x, y + height - 2, width, y + height - 2);
            }

            // Dashed yellow center line
            using (Pen dashPen = new Pen(Color.Yellow, 4))
            {
                dashPen.DashPattern = new float[] { 8, 6 };
                g.DrawLine(dashPen, x, y + height / 2, width, y + height / 2);
            }
        }

        private void DrawHouse(Graphics g, int x, int y)
        {
            // Main walls
            g.FillRectangle(Brushes.Bisque, x, y + 50, 180, 115);
            g.DrawRectangle(Pens.SaddleBrown, x, y + 50, 180, 115);

            // Roof (triangle)
            Point[] roof =
            {
                new Point(x - 15, y + 50),
                new Point(x + 90, y - 15),
                new Point(x + 195, y + 50)
            };
            g.FillPolygon(Brushes.Firebrick, roof);
            g.DrawPolygon(Pens.DarkRed, roof);

            // Door
            g.FillRectangle(Brushes.SaddleBrown, x + 72, y + 100, 36, 65);
            g.FillEllipse(Brushes.Gold, x + 98, y + 132, 6, 6); // Doorknob

            // Windows
            g.FillRectangle(Brushes.LightCyan, x + 22, y + 78, 34, 34);
            g.DrawRectangle(Pens.SaddleBrown, x + 22, y + 78, 34, 34);
            g.DrawLine(Pens.SaddleBrown, x + 39, y + 78, x + 39, y + 112);
            g.DrawLine(Pens.SaddleBrown, x + 22, y + 95, x + 56, y + 95);

            g.FillRectangle(Brushes.LightCyan, x + 124, y + 78, 34, 34);
            g.DrawRectangle(Pens.SaddleBrown, x + 124, y + 78, 34, 34);
            g.DrawLine(Pens.SaddleBrown, x + 141, y + 78, x + 141, y + 112);
            g.DrawLine(Pens.SaddleBrown, x + 124, y + 95, x + 158, y + 95);
        }

        private void DrawTree(Graphics g, int x, int y)
        {
            // Trunk
            g.FillRectangle(Brushes.SaddleBrown, x + 35, y + 90, 28, 80);

            // Leaves (overlapping circles)
            g.FillEllipse(Brushes.DarkGreen, x, y + 30, 65, 65);
            g.FillEllipse(Brushes.DarkGreen, x + 35, y + 30, 65, 65);
            g.FillEllipse(Brushes.Green, x + 18, y, 65, 65);
        }

        private void DrawCar(Graphics g, int x, int y)
        {
            // Car body
            g.FillRectangle(Brushes.Crimson, x, y + 20, 120, 32);
            g.DrawRectangle(Pens.DarkRed, x, y + 20, 120, 32);

            // Car roof / cabin
            Point[] cabin =
            {
                new Point(x + 22, y + 20),
                new Point(x + 38, y),
                new Point(x + 86, y),
                new Point(x + 102, y + 20)
            };
            g.FillPolygon(Brushes.Crimson, cabin);
            g.DrawPolygon(Pens.DarkRed, cabin);

            // Windows
            g.FillRectangle(Brushes.LightBlue, x + 40, y + 4, 20, 14);
            g.FillRectangle(Brushes.LightBlue, x + 64, y + 4, 20, 14);

            // Headlight
            g.FillEllipse(Brushes.Yellow, x + 112, y + 26, 8, 8);

            // Wheels
            g.FillEllipse(Brushes.Black, x + 18, y + 40, 26, 26);
            g.FillEllipse(Brushes.Silver, x + 25, y + 47, 12, 12);

            g.FillEllipse(Brushes.Black, x + 78, y + 40, 26, 26);
            g.FillEllipse(Brushes.Silver, x + 85, y + 47, 12, 12);
        }
    }
}