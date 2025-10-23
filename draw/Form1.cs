using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;

namespace draw
{
    public partial class Form1 : Form
    {
        //Fields to track shape drawing
        private bool _showCircle = false;
        //Circle bounds
        private Rectangle _circleBounds = new Rectangle(50, 50, 200, 200);
        public Form1()
        {
            InitializeComponent();

            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();
        }

        private void Form1_Paint(object sender, PaintEventArgs e) { }

        private void helpToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void fileToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void newFileToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void saveFileToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void openFileToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void ClearButton_Click(object sender, EventArgs e)
        {

        }

        private void DrawButton_Click(object sender, EventArgs e)
        {

        }

        private void TriangleButton_Click(object sender, EventArgs e)
        {

        }

        private void SquareButton_Click(object sender, EventArgs e)
        {

        }

        private void CircleButton_Click(object sender, EventArgs e)
        {
            _showCircle = true;
            int d = Math.Min(splitContainer1.Panel1.ClientSize.Width,
                     splitContainer1.Panel1.ClientSize.Height) / 2;
            int x = (splitContainer1.Panel1.ClientSize.Width - d) / 2;
            int y = (splitContainer1.Panel1.ClientSize.Height - d) / 2;
            _circleBounds = new Rectangle(x, y, d, d);
            splitContainer1.Panel1.Invalidate(); // Triggers a repaint
        }

        private void RectangleButton_Click(object sender, EventArgs e)
        {

        }

        private void EraseButton_Click(object sender, EventArgs e)
        {

        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            if (_showCircle)
            {
                Pen pen = new Pen(Color.Red, 3);
                g.DrawEllipse(pen, _circleBounds);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
