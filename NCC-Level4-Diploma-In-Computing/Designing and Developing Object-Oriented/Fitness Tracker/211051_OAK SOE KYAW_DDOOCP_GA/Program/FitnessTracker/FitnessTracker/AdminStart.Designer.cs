namespace FitnessTracker
{
    partial class AdminStart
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminStart));
            this.btnCurrentAdmin = new System.Windows.Forms.Button();
            this.btnNewAdmin = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // btnCurrentAdmin
            // 
            this.btnCurrentAdmin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnCurrentAdmin.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCurrentAdmin.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCurrentAdmin.ForeColor = System.Drawing.Color.White;
            this.btnCurrentAdmin.Location = new System.Drawing.Point(223, 169);
            this.btnCurrentAdmin.Margin = new System.Windows.Forms.Padding(4);
            this.btnCurrentAdmin.Name = "btnCurrentAdmin";
            this.btnCurrentAdmin.Size = new System.Drawing.Size(197, 69);
            this.btnCurrentAdmin.TabIndex = 0;
            this.btnCurrentAdmin.Text = "Existing Admin";
            this.btnCurrentAdmin.UseVisualStyleBackColor = false;
            this.btnCurrentAdmin.Click += new System.EventHandler(this.btnCurrentAdmin_Click);
            // 
            // btnNewAdmin
            // 
            this.btnNewAdmin.BackColor = System.Drawing.Color.CornflowerBlue;
            this.btnNewAdmin.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnNewAdmin.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNewAdmin.ForeColor = System.Drawing.Color.White;
            this.btnNewAdmin.Location = new System.Drawing.Point(223, 308);
            this.btnNewAdmin.Margin = new System.Windows.Forms.Padding(4);
            this.btnNewAdmin.Name = "btnNewAdmin";
            this.btnNewAdmin.Size = new System.Drawing.Size(197, 69);
            this.btnNewAdmin.TabIndex = 1;
            this.btnNewAdmin.Text = "New Admin";
            this.btnNewAdmin.UseVisualStyleBackColor = false;
            this.btnNewAdmin.Click += new System.EventHandler(this.btnNewAdmin_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(-183, -3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1149, 563);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Black;
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(3, 12);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(125, 51);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 7;
            this.pictureBox2.TabStop = false;
            // 
            // AdminStart
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(956, 559);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.btnNewAdmin);
            this.Controls.Add(this.btnCurrentAdmin);
            this.Controls.Add(this.pictureBox1);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "AdminStart";
            this.Text = "AdminStart";
            this.Load += new System.EventHandler(this.AdminStart_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnCurrentAdmin;
        private System.Windows.Forms.Button btnNewAdmin;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}