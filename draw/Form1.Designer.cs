namespace draw
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            newFileToolStripMenuItem = new ToolStripMenuItem();
            saveFileToolStripMenuItem = new ToolStripMenuItem();
            openFileToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            aboutToolStripMenuItem = new ToolStripMenuItem();
            toolsToolStripMenuItem = new ToolStripMenuItem();
            sizeToolStripMenuItem = new ToolStripMenuItem();
            colorToolStripMenuItem = new ToolStripMenuItem();
            saveFileDialog1 = new SaveFileDialog();
            openFileDialog1 = new OpenFileDialog();
            splitContainer1 = new SplitContainer();
            flowLayoutPanel1 = new FlowLayoutPanel();
            ClearButton = new Button();
            DrawButton = new Button();
            TriangleButton = new Button();
            SquareButton = new Button();
            CircleButton = new Button();
            RectangleButton = new Button();
            EraseButton = new Button();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, helpToolStripMenuItem, toolsToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { newFileToolStripMenuItem, saveFileToolStripMenuItem, openFileToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(46, 24);
            fileToolStripMenuItem.Text = "File";
            fileToolStripMenuItem.Click += fileToolStripMenuItem_Click;
            // 
            // newFileToolStripMenuItem
            // 
            newFileToolStripMenuItem.Name = "newFileToolStripMenuItem";
            newFileToolStripMenuItem.Size = new Size(155, 26);
            newFileToolStripMenuItem.Text = "New File";
            newFileToolStripMenuItem.Click += newFileToolStripMenuItem_Click;
            // 
            // saveFileToolStripMenuItem
            // 
            saveFileToolStripMenuItem.Name = "saveFileToolStripMenuItem";
            saveFileToolStripMenuItem.Size = new Size(155, 26);
            saveFileToolStripMenuItem.Text = "Save File";
            saveFileToolStripMenuItem.Click += saveFileToolStripMenuItem_Click;
            // 
            // openFileToolStripMenuItem
            // 
            openFileToolStripMenuItem.Name = "openFileToolStripMenuItem";
            openFileToolStripMenuItem.Size = new Size(155, 26);
            openFileToolStripMenuItem.Text = "Open File";
            openFileToolStripMenuItem.Click += openFileToolStripMenuItem_Click;
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { aboutToolStripMenuItem });
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(55, 24);
            helpToolStripMenuItem.Text = "Help";
            helpToolStripMenuItem.Click += helpToolStripMenuItem_Click;
            // 
            // aboutToolStripMenuItem
            // 
            aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            aboutToolStripMenuItem.Size = new Size(133, 26);
            aboutToolStripMenuItem.Text = "About";
            aboutToolStripMenuItem.Click += aboutToolStripMenuItem_Click;
            // 
            // toolsToolStripMenuItem
            // 
            toolsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { sizeToolStripMenuItem, colorToolStripMenuItem });
            toolsToolStripMenuItem.Name = "toolsToolStripMenuItem";
            toolsToolStripMenuItem.Size = new Size(58, 24);
            toolsToolStripMenuItem.Text = "Tools";
            toolsToolStripMenuItem.Click += toolsToolStripMenuItem_Click;
            // 
            // sizeToolStripMenuItem
            // 
            sizeToolStripMenuItem.Name = "sizeToolStripMenuItem";
            sizeToolStripMenuItem.Size = new Size(137, 26);
            sizeToolStripMenuItem.Text = "Size...";
            sizeToolStripMenuItem.Click += sizeToolStripMenuItem_Click;
            // 
            // colorToolStripMenuItem
            // 
            colorToolStripMenuItem.Name = "colorToolStripMenuItem";
            colorToolStripMenuItem.Size = new Size(137, 26);
            colorToolStripMenuItem.Text = "Color...";
            colorToolStripMenuItem.Click += colorToolStripMenuItem_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 28);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Paint += splitContainer1_Panel1_Paint;
            splitContainer1.Panel1.MouseDown += splitContainer1_Panel1_MouseDown;
            splitContainer1.Panel1.MouseEnter += splitContainer1_Panel1_MouseEnter;
            splitContainer1.Panel1.MouseLeave += splitContainer1_Panel1_MouseLeave;
            splitContainer1.Panel1.MouseMove += splitContainer1_Panel1_MouseMove;
            splitContainer1.Panel1.MouseUp += splitContainer1_Panel1_MouseUp;
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(flowLayoutPanel1);
            splitContainer1.Size = new Size(800, 427);
            splitContainer1.SplitterDistance = 721;
            splitContainer1.TabIndex = 1;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(ClearButton);
            flowLayoutPanel1.Controls.Add(DrawButton);
            flowLayoutPanel1.Controls.Add(TriangleButton);
            flowLayoutPanel1.Controls.Add(SquareButton);
            flowLayoutPanel1.Controls.Add(CircleButton);
            flowLayoutPanel1.Controls.Add(RectangleButton);
            flowLayoutPanel1.Controls.Add(EraseButton);
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.Location = new Point(0, 0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(75, 427);
            flowLayoutPanel1.TabIndex = 0;
            flowLayoutPanel1.Paint += flowLayoutPanel1_Paint;
            // 
            // ClearButton
            // 
            ClearButton.Location = new Point(3, 3);
            ClearButton.Name = "ClearButton";
            ClearButton.Size = new Size(72, 55);
            ClearButton.TabIndex = 0;
            ClearButton.Text = "Clear";
            ClearButton.UseVisualStyleBackColor = true;
            ClearButton.Click += ClearButton_Click;
            // 
            // DrawButton
            // 
            DrawButton.BackgroundImage = (Image)resources.GetObject("DrawButton.BackgroundImage");
            DrawButton.BackgroundImageLayout = ImageLayout.Zoom;
            DrawButton.Location = new Point(3, 64);
            DrawButton.Name = "DrawButton";
            DrawButton.Size = new Size(72, 55);
            DrawButton.TabIndex = 1;
            DrawButton.UseVisualStyleBackColor = true;
            DrawButton.Click += DrawButton_Click;
            // 
            // TriangleButton
            // 
            TriangleButton.BackgroundImage = (Image)resources.GetObject("TriangleButton.BackgroundImage");
            TriangleButton.BackgroundImageLayout = ImageLayout.Zoom;
            TriangleButton.Location = new Point(3, 125);
            TriangleButton.Name = "TriangleButton";
            TriangleButton.Size = new Size(72, 55);
            TriangleButton.TabIndex = 2;
            TriangleButton.UseVisualStyleBackColor = true;
            TriangleButton.Click += TriangleButton_Click;
            // 
            // SquareButton
            // 
            SquareButton.BackgroundImage = (Image)resources.GetObject("SquareButton.BackgroundImage");
            SquareButton.BackgroundImageLayout = ImageLayout.Zoom;
            SquareButton.Location = new Point(3, 186);
            SquareButton.Name = "SquareButton";
            SquareButton.Size = new Size(72, 55);
            SquareButton.TabIndex = 3;
            SquareButton.UseVisualStyleBackColor = true;
            SquareButton.Click += SquareButton_Click;
            // 
            // CircleButton
            // 
            CircleButton.BackgroundImage = (Image)resources.GetObject("CircleButton.BackgroundImage");
            CircleButton.BackgroundImageLayout = ImageLayout.Zoom;
            CircleButton.Location = new Point(3, 247);
            CircleButton.Name = "CircleButton";
            CircleButton.Size = new Size(72, 55);
            CircleButton.TabIndex = 4;
            CircleButton.UseVisualStyleBackColor = true;
            CircleButton.Click += CircleButton_Click;
            // 
            // RectangleButton
            // 
            RectangleButton.BackgroundImage = (Image)resources.GetObject("RectangleButton.BackgroundImage");
            RectangleButton.BackgroundImageLayout = ImageLayout.Zoom;
            RectangleButton.Location = new Point(3, 308);
            RectangleButton.Name = "RectangleButton";
            RectangleButton.Size = new Size(72, 55);
            RectangleButton.TabIndex = 5;
            RectangleButton.UseVisualStyleBackColor = true;
            RectangleButton.Click += RectangleButton_Click;
            // 
            // EraseButton
            // 
            EraseButton.BackgroundImage = (Image)resources.GetObject("EraseButton.BackgroundImage");
            EraseButton.BackgroundImageLayout = ImageLayout.Zoom;
            EraseButton.Location = new Point(3, 369);
            EraseButton.Name = "EraseButton";
            EraseButton.Size = new Size(72, 55);
            EraseButton.TabIndex = 6;
            EraseButton.UseVisualStyleBackColor = true;
            EraseButton.Click += EraseButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 455);
            Controls.Add(splitContainer1);
            Controls.Add(menuStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Painters App";
            Load += Form1_Load;
            Paint += Form1_Paint;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            flowLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem newFileToolStripMenuItem;
        private ToolStripMenuItem saveFileToolStripMenuItem;
        private ToolStripMenuItem openFileToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private SaveFileDialog saveFileDialog1;
        private OpenFileDialog openFileDialog1;
        private SplitContainer splitContainer1;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button ClearButton;
        private Button DrawButton;
        private Button TriangleButton;
        private Button SquareButton;
        private Button CircleButton;
        private Button RectangleButton;
        private Button EraseButton;
        private ToolStripMenuItem toolsToolStripMenuItem;
        private ToolStripMenuItem sizeToolStripMenuItem;
        private ToolStripMenuItem colorToolStripMenuItem;
    }
}
