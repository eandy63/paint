using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.ConstrainedExecution;
using System.Windows.Forms;
/*Painting/Drawing application. User can select a shape and drag to size on panel. 
 Can also adjust the size of eraser and free draw using tools -> Size... option. 
Can change color under tools as well. User can save and open files.*/

namespace draw
{
    public partial class Form1 : Form
    {
        //Tools enum for different states. Default color, tool and size
        private enum Tool { None, Circle, Rect, Square, Triangle, FreeDraw, Eraser }
        private Color _strokeColor = Color.Black;
        private int _strokeWidth = 3;
        private Image? _backgroundImage;
        private Tool _tool = Tool.None;
        //Drawing layer bitmap
        private Bitmap? _layer;
        //Sets dragging state
        private bool _dragging = false;
        private Point _dragStart;
        private Point _lastPoint;
        //Constructor
        public Form1()
        {
            InitializeComponent();
            //Initializes and provides double buffering for smoother drawing
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();
        }

        private void Form1_Paint(object sender, PaintEventArgs e) { }
        //Tool button for handlers
        private void CircleButton_Click(object sender, EventArgs e) { _tool = Tool.Circle; SetCursorForTool(); }
        private void RectangleButton_Click(object sender, EventArgs e) { _tool = Tool.Rect; SetCursorForTool(); }
        private void TriangleButton_Click(object sender, EventArgs e) { _tool = Tool.Triangle; SetCursorForTool(); }
        private void SquareButton_Click(object sender, EventArgs e) { _tool = Tool.Square; SetCursorForTool(); }
        private void DrawButton_Click(object sender, EventArgs e) { _tool = Tool.FreeDraw; SetCursorForTool(); }
        private void EraseButton_Click(object sender, EventArgs e) { _tool = Tool.Eraser; SetCursorForTool(); }
        //Helper to invalidate canvas
        private void InvalidateCanvas() => splitContainer1.Panel1.Invalidate();
        //Clears the drawing layer
        private void ClearButton_Click(object sender, EventArgs e)
        {
            EnsureLayer();
            using Graphics? g = Graphics.FromImage(_layer);
            g.Clear(Color.Transparent);
            InvalidateCanvas();
        }
        //Displays message explaining application
        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string rules = "Welcome to Painters App!\n\n" +
                           "Select the tools on the right to paint or use pre-made shapes.\n" +
                           "Click and drag to adjust size. Use tool menu to also adjust size and change color";

            MessageBox.Show(rules, "About Painters App", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        //Clears drawing layer for new file
        private void newFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EnsureLayer();
            using var g = Graphics.FromImage(_layer);
            g.Clear(Color.Transparent);
            _tool = Tool.None;
            InvalidateCanvas();
            //splitContainer1.Panel1.Invalidate();
        }
        //Saves current drawing as PNG
        private void saveFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog { Filter = "PNG Image|*.png", FileName = "drawing.png" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using var bmp = RenderComposite();
                bmp.Save(sfd.FileName, ImageFormat.Png);
            }
        }
        //Opens image file as background
        private void openFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog { Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp" };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                _backgroundImage?.Dispose();

                // Avoid file lock by cloning from a stream
                using var fs = new FileStream(ofd.FileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var tmp = Image.FromStream(fs);
                _backgroundImage = new Bitmap(tmp);

                InvalidateCanvas();
            }
        }
        //Calculates triangle points based on rectangle
        private static Point[] TrianglePoints(Rectangle r)
        {
            return [
        new Point(r.Left + r.Width/2, r.Top),
        new Point(r.Left, r.Bottom),
        new Point(r.Right, r.Bottom)
                   ];
        }
        //Creates rectangle from two points
        private static Rectangle MakeRect(Point a, Point b)
        {
            int x = Math.Min(a.X, b.X);
            int y = Math.Min(a.Y, b.Y);
            int w = Math.Abs(a.X - b.X);
            int h = Math.Abs(a.Y - b.Y);
            return new Rectangle(x, y, Math.Max(1, w), Math.Max(1, h));
        }
        //Creates square rectangle from two points
        private static Rectangle MakeSquareRect(Point a, Point b)
        {
            int dx = b.X - a.X, dy = b.Y - a.Y;
            int s = Math.Max(1, Math.Min(Math.Abs(dx), Math.Abs(dy)));
            int x = a.X + (dx < 0 ? -s : 0);
            int y = a.Y + (dy < 0 ? -s : 0);
            return new Rectangle(x, y, s, s);
        }
        //Draws on the drawing layer
        private void DrawOnLayer(Point a, Point b, bool erase)
        {
            //makes sure layer exists to draw on
            if (_layer == null) return;
            using var g = Graphics.FromImage(_layer);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            //Checks if erasing or drawing
            if (erase)
            {
                //Erase by drawing transparent line using SourceCopy compositing
                g.CompositingMode = CompositingMode.SourceCopy;
                using var eraser = new Pen(Color.Transparent, Math.Max(8, _strokeWidth * 2))
                {
                    StartCap = LineCap.Round,
                    EndCap = LineCap.Round,
                    LineJoin = LineJoin.Round
                };
                g.DrawLine(eraser, a, b);
                g.CompositingMode = CompositingMode.SourceOver;
            }
            //Otherwise draw normally
            else
            {
                using var pen = new Pen(_strokeColor, _strokeWidth)
                {
                    StartCap = LineCap.Round,
                    EndCap = LineCap.Round,
                    LineJoin = LineJoin.Round
                };
                g.DrawLine(pen, a, b);
            }
        }
        //Paint handler for drawing panel
        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {
            //Enables anti-aliasing for smoother shapes
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            //Checks if background image exists
            if (_backgroundImage != null)
                e.Graphics.DrawImage(_backgroundImage, splitContainer1.Panel1.ClientRectangle);
            //Checks if drawing layer exists
            if (_layer != null)
                e.Graphics.DrawImageUnscaled(_layer, 0, 0);
            //Checks if dragging and tool is shape to show preview
            if (_dragging && (_tool == Tool.Circle || _tool == Tool.Rect || _tool == Tool.Triangle || _tool == Tool.Square))
            {
                using var previewPen = new Pen(Color.FromArgb(160, _strokeColor), _strokeWidth)
                { DashStyle = DashStyle.Dash };
                var cur = splitContainer1.Panel1.PointToClient(Cursor.Position);
                var rect = MakeRect(_dragStart, splitContainer1.Panel1.PointToClient(Cursor.Position));
                //Shows preview based on selected tool
                if (_tool == Tool.Circle) e.Graphics.DrawEllipse(previewPen, rect);
                if (_tool == Tool.Rect) e.Graphics.DrawRectangle(previewPen, rect);
                if (_tool == Tool.Triangle) e.Graphics.DrawPolygon(previewPen, TrianglePoints(rect));
                if (_tool == Tool.Square) e.Graphics.DrawRectangle(previewPen, MakeSquareRect(_dragStart, cur));
            }
        }
        //Mouse event handlers for drawing
        private void splitContainer1_Panel1_MouseDown(object sender, MouseEventArgs e)
        {
            //Only respond to left button
            if (e.Button != MouseButtons.Left) return;
            EnsureLayer();
            splitContainer1.Panel1.Focus();
            //Sets dragging state and starting point
            _dragging = true;
            _dragStart = e.Location;
            _lastPoint = e.Location;
            //Handles free draw and eraser tools
            if (_tool == Tool.FreeDraw || _tool == Tool.Eraser)
            {
                DrawOnLayer(_lastPoint, e.Location, _tool == Tool.Eraser);
                InvalidateCanvas();
            }
        }
        //Mouse move handler for drawing
        private void splitContainer1_Panel1_MouseMove(object sender, MouseEventArgs e)
        {
            //Only proceed if dragging
            if (!_dragging) return;
            //Handles free draw and eraser tools
            if (_tool == Tool.FreeDraw || _tool == Tool.Eraser)
            {
                //Draws line segments as mouse moves
                if (Math.Abs(e.X - _lastPoint.X) + Math.Abs(e.Y - _lastPoint.Y) >= 1)
                {
                    DrawOnLayer(_lastPoint, e.Location, _tool == Tool.Eraser);
                    _lastPoint = e.Location;
                    InvalidateCanvas();
                }
            }
            //Handles shape tools
            else
            {
                //Just invalidate to trigger repaint for preview
                InvalidateCanvas();
            }
        }
        //Helper to check if tool is a shape tool
        private static bool IsShapeTool(Tool t) => t == Tool.Circle || t == Tool.Rect || t == Tool.Square || t == Tool.Triangle;
        //Commits the shape to the drawing layer
        private void CommitShape(Graphics g, Pen pen, Point from, Point to)
        {
            var rect = MakeRect(from, to);
            if (_tool == Tool.Circle) g.DrawEllipse(pen, rect);
            if (_tool == Tool.Rect) g.DrawRectangle(pen, rect);
            if (_tool == Tool.Triangle) g.DrawPolygon(pen, TrianglePoints(rect));
            if (_tool == Tool.Square) g.DrawRectangle(pen, MakeSquareRect(from, to));
        }
        //Mouse up handler to finalize drawing
        private void splitContainer1_Panel1_MouseUp(object sender, MouseEventArgs e)
        {
            //Checks if dragging
            if (!_dragging) return;
            _dragging = false;
            //Handles shape tools
            if (IsShapeTool(_tool))
            {
                EnsureLayer();
                using var g = Graphics.FromImage(_layer);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(_strokeColor, _strokeWidth);
                //Commits the shape to the drawing layer
                CommitShape(g, pen, _dragStart, e.Location);
                InvalidateCanvas();
            }
        }
        //Mouse enter/leave handlers to set cursor
        private void splitContainer1_Panel1_MouseEnter(object s, EventArgs e) => SetCursorForTool();
        private void splitContainer1_Panel1_MouseLeave(object s, EventArgs e) => splitContainer1.Panel1.Cursor = Cursors.Default;
        //Form load handler to initialize layer and events
        private void Form1_Load(object sender, EventArgs e)
        {
            //Enable key preview for shortcuts if needed
            this.KeyPreview = true;
            //Handle resize to adjust layer size
            splitContainer1.Panel1.Resize += (s, ev) =>
            {
                EnsureLayer();        
                InvalidateCanvas();
            };
            //Initial layer setup
            EnsureLayer();
        }
        //Size menu item handler to adjust brush size
        private void sizeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Create dropdown for size input
            var drop = new ToolStripDropDown { Padding = Padding.Empty };
            //Panel to hold controls
            var panel = new Panel { Width = 220, Height = 80 };
            //Label, input box, apply button, and error label
            var label = new Label { Left = 8, Top = 8, AutoSize = true, Text = "Brush size (1–64):" };
            var input = new TextBox { Left = 8, Top = 30, Width = 80, Text = _strokeWidth.ToString() };
            var apply = new Button { Left = 100, Top = 28, Width = 80, Text = "Apply" };
            var error = new Label { Left = 8, Top = 58, AutoSize = true, ForeColor = Color.Firebrick };
            //Apply button click handler
            void Apply()
            {
                //Validate input
                if (!int.TryParse(input.Text, out int v) || v < 1 || v > 64)
                {
                    error.Text = "Enter a whole number 1–64.";
                    input.SelectAll();
                    input.Focus();
                    return;
                }
                //Set stroke width and close dropdown
                _strokeWidth = v;
                drop.Close();
                if (_tool == Tool.FreeDraw || _tool == Tool.Eraser) InvalidateCanvas();
            }
            //Event handlers for apply button and input box
            apply.Click += (s, ev) => Apply();
            input.KeyDown += (s, ev) =>
            {
                //Enter applies, Escape cancels
                if (ev.KeyCode == Keys.Enter) { Apply(); ev.SuppressKeyPress = true; }
                if (ev.KeyCode == Keys.Escape) { drop.Close(); ev.SuppressKeyPress = true; }
            };
            //Add controls to panel and panel to dropdown
            panel.Controls.Add(label);
            panel.Controls.Add(input);
            panel.Controls.Add(apply);
            panel.Controls.Add(error);
            drop.Items.Add(new ToolStripControlHost(panel) { Margin = Padding.Empty, Padding = Padding.Empty });
            //Show dropdown below the Size menu item
            var item = (ToolStripMenuItem)sender;
            var pt = new Point(item.Bounds.Left, item.Bounds.Bottom);
            drop.Show(menuStrip1, pt);
        }
        //Color menu item handler to adjust stroke color
        private void colorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Show color dialog to select stroke color
            using var dlg = new ColorDialog { Color = _strokeColor, FullOpen = true };
            //If user selects a color, update stroke color
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                _strokeColor = dlg.Color;    
            }
        }
        //Ensures drawing layer matches panel size
        private void EnsureLayer()
        {
            //Get current panel size
            var sz = splitContainer1.Panel1.ClientSize;
            if (sz.Width <= 0 || sz.Height <= 0) return;
            //If no layer, create new one
            if (_layer == null)
            {
                _layer = new Bitmap(sz.Width, sz.Height, PixelFormat.Format32bppArgb);
                return;
            }
            //If size matches, do nothing
            if (_layer.Width == sz.Width && _layer.Height == sz.Height) return;
            //Otherwise, create new layer and copy old content
            using var old = _layer;
            _layer = new Bitmap(sz.Width, sz.Height, PixelFormat.Format32bppArgb);
            using var g = Graphics.FromImage(_layer);
            g.CompositingMode = CompositingMode.SourceOver;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.DrawImageUnscaled(old, 0, 0);
        }
        //Sets cursor based on selected tool
        private void SetCursorForTool()
        {
            //Determine cursor type
            var cursor = Cursors.Default;
            //Sets cursor based on tool
            switch (_tool)
            {
                case Tool.FreeDraw:
                case Tool.Circle:
                case Tool.Rect:
                case Tool.Square:
                case Tool.Triangle:
                    cursor = Cursors.Cross;    
                    break;
                case Tool.Eraser:
                    cursor = Cursors.No;        
                    break;
                case Tool.None:
                default:
                    cursor = Cursors.Default;
                    break;
            }
            //Apply cursor to panel
            splitContainer1.Panel1.Cursor = cursor;
        }
        //Renders composite image of background and drawing layer
        private Bitmap RenderComposite()
        {
            //Get panel size
            var sz = splitContainer1.Panel1.ClientSize;
            var bmp = new Bitmap(sz.Width, sz.Height, PixelFormat.Format32bppArgb);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            //Draw background image if exists
            if (_backgroundImage != null)
                g.DrawImage(_backgroundImage, new Rectangle(Point.Empty, sz));
            //Draw drawing layer if exists
            if (_layer != null)
                g.DrawImageUnscaled(_layer, 0, 0);

            //Return composite bitmap
            return bmp;
        }
        //The following are empty handlers generated by the designer
        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e){}
        private void domainUpDown1_SelectedItemChanged(object sender, EventArgs e){}
        private void toolsToolStripMenuItem_Click(object sender, EventArgs e){}
        private void fileToolStripMenuItem_Click(object sender, EventArgs e){}
        private void helpToolStripMenuItem_Click(object sender, EventArgs e){}
    }
}
