namespace ImageFilters
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pictureBox1   = new System.Windows.Forms.PictureBox();
            this.pictureBox2   = new System.Windows.Forms.PictureBox();
            this.btnOpen       = new System.Windows.Forms.Button();
            this.btnApply      = new System.Windows.Forms.Button();
            this.btnGraph      = new System.Windows.Forms.Button();
            this.cboFilter     = new System.Windows.Forms.ComboBox();
            this.cboMethod     = new System.Windows.Forms.ComboBox();
            this.numWindowSize = new System.Windows.Forms.NumericUpDown();
            this.lblFilter     = new System.Windows.Forms.Label();
            this.lblMethod     = new System.Windows.Forms.Label();
            this.lblWS         = new System.Windows.Forms.Label();
            this.lblStatus     = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWindowSize)).BeginInit();
            this.SuspendLayout();

            // pictureBox1 – original image
            this.pictureBox1.Location  = new System.Drawing.Point(12, 12);
            this.pictureBox1.Size      = new System.Drawing.Size(580, 520);
            this.pictureBox1.SizeMode  = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // pictureBox2 – filtered image
            this.pictureBox2.Location  = new System.Drawing.Point(620, 12);
            this.pictureBox2.Size      = new System.Drawing.Size(580, 520);
            this.pictureBox2.SizeMode  = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // Control panel – row 1
            int cy = 550;

            this.lblFilter.Text     = "Filter:";
            this.lblFilter.Location = new System.Drawing.Point(12, cy + 4);
            this.lblFilter.AutoSize = true;

            this.cboFilter.Location = new System.Drawing.Point(60, cy);
            this.cboFilter.Size     = new System.Drawing.Size(160, 24);
            this.cboFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilter.Items.AddRange(new string[] { "Median Filter", "Midpoint Filter" });
            this.cboFilter.SelectedIndex = 0;
            this.cboFilter.SelectedIndexChanged += new System.EventHandler(this.cboFilter_SelectedIndexChanged);

            this.lblMethod.Text     = "Method:";
            this.lblMethod.Location = new System.Drawing.Point(240, cy + 4);
            this.lblMethod.AutoSize = true;

            this.cboMethod.Location = new System.Drawing.Point(300, cy);
            this.cboMethod.Size     = new System.Drawing.Size(230, 24);
            this.cboMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            // populated by cboFilter_SelectedIndexChanged
            this.cboMethod.Items.AddRange(new string[] {
                "Quick Sort", "Counting Sort", "Kth Smallest", "Running Histogram (Bonus)" });
            this.cboMethod.SelectedIndex = 0;

            this.lblWS.Text     = "Window:";
            this.lblWS.Location = new System.Drawing.Point(550, cy + 4);
            this.lblWS.AutoSize = true;

            this.numWindowSize.Location = new System.Drawing.Point(615, cy);
            this.numWindowSize.Size     = new System.Drawing.Size(60, 24);
            this.numWindowSize.Minimum  = 3;
            this.numWindowSize.Maximum  = 21;
            this.numWindowSize.Value    = 3;
            this.numWindowSize.Increment= 2;

            // Buttons
            this.btnOpen.Text     = "Open Image";
            this.btnOpen.Location = new System.Drawing.Point(700, cy - 2);
            this.btnOpen.Size     = new System.Drawing.Size(100, 30);
            this.btnOpen.Click   += new System.EventHandler(this.btnOpen_Click);

            this.btnApply.Text     = "Apply Filter";
            this.btnApply.Location = new System.Drawing.Point(810, cy - 2);
            this.btnApply.Size     = new System.Drawing.Size(100, 30);
            this.btnApply.Click   += new System.EventHandler(this.btnApply_Click);

            this.btnGraph.Text     = "Show Graph";
            this.btnGraph.Location = new System.Drawing.Point(920, cy - 2);
            this.btnGraph.Size     = new System.Drawing.Size(100, 30);
            this.btnGraph.Click   += new System.EventHandler(this.btnGraph_Click);

            // Status bar
            this.lblStatus.Text      = "No image loaded.";
            this.lblStatus.Location  = new System.Drawing.Point(12, 595);
            this.lblStatus.Size      = new System.Drawing.Size(1180, 20);
            this.lblStatus.ForeColor = System.Drawing.Color.DarkBlue;

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(1212, 625);
            this.Text                = "Image Filters — Noise Reduction";
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                pictureBox1, pictureBox2,
                lblFilter, cboFilter,
                lblMethod, cboMethod,
                lblWS, numWindowSize,
                btnOpen, btnApply, btnGraph,
                lblStatus
            });

            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWindowSize)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Button btnGraph;
        private System.Windows.Forms.ComboBox cboFilter;
        private System.Windows.Forms.ComboBox cboMethod;
        private System.Windows.Forms.NumericUpDown numWindowSize;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.Label lblMethod;
        private System.Windows.Forms.Label lblWS;
        private System.Windows.Forms.Label lblStatus;
    }
}
