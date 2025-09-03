namespace DoAnTriTueNhanTao
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            //this.panel_grid = new System.Windows.Forms.Panel();
            this.panel_grid = new DoAnTriTueNhanTao.DoubleBufferedPanel();
            this.panel_Button = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // panel_grid
            // 
            this.panel_grid.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel_grid.Location = new System.Drawing.Point(0, 0);
            this.panel_grid.Name = "panel_grid";
            this.panel_grid.Size = new System.Drawing.Size(718, 593);
            this.panel_grid.TabIndex = 0;
            this.panel_grid.Paint += new System.Windows.Forms.PaintEventHandler(this.panel_grid_Paint);
            this.panel_grid.MouseClick += new System.Windows.Forms.MouseEventHandler(this.panel_grid_MouseClick);
            // 
            // panel_Button
            // 
            this.panel_Button.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel_Button.Location = new System.Drawing.Point(715, 0);
            this.panel_Button.Name = "panel_Button";
            this.panel_Button.Size = new System.Drawing.Size(200, 593);
            this.panel_Button.TabIndex = 1;
            this.panel_Button.Paint += new System.Windows.Forms.PaintEventHandler(this.panel_Button_Paint);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(915, 593);
            this.Controls.Add(this.panel_Button);
            this.Controls.Add(this.panel_grid);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Resize += new System.EventHandler(this.Form1_Resize);
            this.ResumeLayout(false);

        }

        #endregion

        //private System.Windows.Forms.Panel panel_grid;
        private DoAnTriTueNhanTao.DoubleBufferedPanel panel_grid;
        private System.Windows.Forms.Panel panel_Button;
    }
}

