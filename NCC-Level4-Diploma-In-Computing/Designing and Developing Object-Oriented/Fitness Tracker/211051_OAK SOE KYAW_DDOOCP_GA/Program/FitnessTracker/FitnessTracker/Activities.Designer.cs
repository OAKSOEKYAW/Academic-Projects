namespace FitnessTracker
{
    partial class Activities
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
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.dashboardToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.accountToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.logoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.activitiesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtM3 = new System.Windows.Forms.TextBox();
            this.txtM2 = new System.Windows.Forms.TextBox();
            this.txtM1 = new System.Windows.Forms.TextBox();
            this.txtFitnessActivityName = new System.Windows.Forms.TextBox();
            this.txtFitnessActivityID = new System.Windows.Forms.TextBox();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.dgvActivity = new System.Windows.Forms.DataGridView();
            this.fitnessActivityIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fitnessActivityNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.metricOneDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.metricTwoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.metricThreeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fitnessActivityTBBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.fitnessDataSet = new FitnessTracker.FitnessDataSet();
            this.btnInsertActivity = new System.Windows.Forms.Button();
            this.fitnessActivityTBTableAdapter = new FitnessTracker.FitnessDataSetTableAdapters.FitnessActivityTBTableAdapter();
            this.goToUserToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActivity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fitnessActivityTBBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fitnessDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.dashboardToolStripMenuItem,
            this.accountToolStripMenuItem,
            this.activitiesToolStripMenuItem,
            this.goToUserToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(8, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(776, 28);
            this.menuStrip1.TabIndex = 3;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // dashboardToolStripMenuItem
            // 
            this.dashboardToolStripMenuItem.Name = "dashboardToolStripMenuItem";
            this.dashboardToolStripMenuItem.Size = new System.Drawing.Size(94, 24);
            this.dashboardToolStripMenuItem.Text = "Dashboard";
            this.dashboardToolStripMenuItem.Click += new System.EventHandler(this.dashboardToolStripMenuItem_Click);
            // 
            // accountToolStripMenuItem
            // 
            this.accountToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.logoutToolStripMenuItem});
            this.accountToolStripMenuItem.Name = "accountToolStripMenuItem";
            this.accountToolStripMenuItem.Size = new System.Drawing.Size(75, 24);
            this.accountToolStripMenuItem.Text = "Account";
            // 
            // logoutToolStripMenuItem
            // 
            this.logoutToolStripMenuItem.Name = "logoutToolStripMenuItem";
            this.logoutToolStripMenuItem.Size = new System.Drawing.Size(125, 24);
            this.logoutToolStripMenuItem.Text = "Logout";
            this.logoutToolStripMenuItem.Click += new System.EventHandler(this.logoutToolStripMenuItem_Click);
            // 
            // activitiesToolStripMenuItem
            // 
            this.activitiesToolStripMenuItem.Name = "activitiesToolStripMenuItem";
            this.activitiesToolStripMenuItem.Size = new System.Drawing.Size(81, 24);
            this.activitiesToolStripMenuItem.Text = "Activities";
            this.activitiesToolStripMenuItem.Click += new System.EventHandler(this.activitiesToolStripMenuItem_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(22, 422);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(156, 20);
            this.label1.TabIndex = 4;
            this.label1.Text = "FitnessActivityID";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(22, 479);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(185, 20);
            this.label2.TabIndex = 5;
            this.label2.Text = "FitnessActivityName";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(465, 422);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(101, 20);
            this.label3.TabIndex = 6;
            this.label3.Text = "Metric One";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(466, 479);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(99, 20);
            this.label4.TabIndex = 7;
            this.label4.Text = "Metric Two";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(465, 532);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(115, 20);
            this.label5.TabIndex = 8;
            this.label5.Text = "Metric Three";
            // 
            // txtM3
            // 
            this.txtM3.Location = new System.Drawing.Point(600, 526);
            this.txtM3.Margin = new System.Windows.Forms.Padding(4);
            this.txtM3.Name = "txtM3";
            this.txtM3.Size = new System.Drawing.Size(136, 28);
            this.txtM3.TabIndex = 9;
            // 
            // txtM2
            // 
            this.txtM2.Location = new System.Drawing.Point(600, 472);
            this.txtM2.Margin = new System.Windows.Forms.Padding(4);
            this.txtM2.Name = "txtM2";
            this.txtM2.Size = new System.Drawing.Size(136, 28);
            this.txtM2.TabIndex = 10;
            // 
            // txtM1
            // 
            this.txtM1.Location = new System.Drawing.Point(600, 416);
            this.txtM1.Margin = new System.Windows.Forms.Padding(4);
            this.txtM1.Name = "txtM1";
            this.txtM1.Size = new System.Drawing.Size(136, 28);
            this.txtM1.TabIndex = 11;
            // 
            // txtFitnessActivityName
            // 
            this.txtFitnessActivityName.Location = new System.Drawing.Point(249, 472);
            this.txtFitnessActivityName.Margin = new System.Windows.Forms.Padding(4);
            this.txtFitnessActivityName.Name = "txtFitnessActivityName";
            this.txtFitnessActivityName.Size = new System.Drawing.Size(136, 28);
            this.txtFitnessActivityName.TabIndex = 12;
            // 
            // txtFitnessActivityID
            // 
            this.txtFitnessActivityID.Enabled = false;
            this.txtFitnessActivityID.Location = new System.Drawing.Point(249, 416);
            this.txtFitnessActivityID.Margin = new System.Windows.Forms.Padding(4);
            this.txtFitnessActivityID.Name = "txtFitnessActivityID";
            this.txtFitnessActivityID.Size = new System.Drawing.Size(136, 28);
            this.txtFitnessActivityID.TabIndex = 13;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(26, 604);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(4);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(103, 36);
            this.btnUpdate.TabIndex = 14;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(282, 604);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(4);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(103, 36);
            this.btnDelete.TabIndex = 15;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // dgvActivity
            // 
            this.dgvActivity.AutoGenerateColumns = false;
            this.dgvActivity.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvActivity.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.fitnessActivityIDDataGridViewTextBoxColumn,
            this.fitnessActivityNameDataGridViewTextBoxColumn,
            this.metricOneDataGridViewTextBoxColumn,
            this.metricTwoDataGridViewTextBoxColumn,
            this.metricThreeDataGridViewTextBoxColumn});
            this.dgvActivity.DataSource = this.fitnessActivityTBBindingSource;
            this.dgvActivity.Location = new System.Drawing.Point(3, 39);
            this.dgvActivity.Margin = new System.Windows.Forms.Padding(4);
            this.dgvActivity.Name = "dgvActivity";
            this.dgvActivity.RowTemplate.Height = 24;
            this.dgvActivity.Size = new System.Drawing.Size(760, 334);
            this.dgvActivity.TabIndex = 16;
            this.dgvActivity.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvActivity_CellClick);
            this.dgvActivity.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // fitnessActivityIDDataGridViewTextBoxColumn
            // 
            this.fitnessActivityIDDataGridViewTextBoxColumn.DataPropertyName = "FitnessActivityID";
            this.fitnessActivityIDDataGridViewTextBoxColumn.HeaderText = "FitnessActivityID";
            this.fitnessActivityIDDataGridViewTextBoxColumn.Name = "fitnessActivityIDDataGridViewTextBoxColumn";
            this.fitnessActivityIDDataGridViewTextBoxColumn.Width = 150;
            // 
            // fitnessActivityNameDataGridViewTextBoxColumn
            // 
            this.fitnessActivityNameDataGridViewTextBoxColumn.DataPropertyName = "FitnessActivityName";
            this.fitnessActivityNameDataGridViewTextBoxColumn.HeaderText = "FitnessActivityName";
            this.fitnessActivityNameDataGridViewTextBoxColumn.Name = "fitnessActivityNameDataGridViewTextBoxColumn";
            this.fitnessActivityNameDataGridViewTextBoxColumn.Width = 150;
            // 
            // metricOneDataGridViewTextBoxColumn
            // 
            this.metricOneDataGridViewTextBoxColumn.DataPropertyName = "MetricOne";
            this.metricOneDataGridViewTextBoxColumn.HeaderText = "MetricOne";
            this.metricOneDataGridViewTextBoxColumn.Name = "metricOneDataGridViewTextBoxColumn";
            this.metricOneDataGridViewTextBoxColumn.Width = 150;
            // 
            // metricTwoDataGridViewTextBoxColumn
            // 
            this.metricTwoDataGridViewTextBoxColumn.DataPropertyName = "MetricTwo";
            this.metricTwoDataGridViewTextBoxColumn.HeaderText = "MetricTwo";
            this.metricTwoDataGridViewTextBoxColumn.Name = "metricTwoDataGridViewTextBoxColumn";
            this.metricTwoDataGridViewTextBoxColumn.Width = 150;
            // 
            // metricThreeDataGridViewTextBoxColumn
            // 
            this.metricThreeDataGridViewTextBoxColumn.DataPropertyName = "MetricThree";
            this.metricThreeDataGridViewTextBoxColumn.HeaderText = "MetricThree";
            this.metricThreeDataGridViewTextBoxColumn.Name = "metricThreeDataGridViewTextBoxColumn";
            this.metricThreeDataGridViewTextBoxColumn.Width = 150;
            // 
            // fitnessActivityTBBindingSource
            // 
            this.fitnessActivityTBBindingSource.DataMember = "FitnessActivityTB";
            this.fitnessActivityTBBindingSource.DataSource = this.fitnessDataSet;
            // 
            // fitnessDataSet
            // 
            this.fitnessDataSet.DataSetName = "FitnessDataSet";
            this.fitnessDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // btnInsertActivity
            // 
            this.btnInsertActivity.Location = new System.Drawing.Point(112, 528);
            this.btnInsertActivity.Margin = new System.Windows.Forms.Padding(4);
            this.btnInsertActivity.Name = "btnInsertActivity";
            this.btnInsertActivity.Size = new System.Drawing.Size(179, 64);
            this.btnInsertActivity.TabIndex = 17;
            this.btnInsertActivity.Text = "Insert Activity";
            this.btnInsertActivity.UseVisualStyleBackColor = true;
            this.btnInsertActivity.Click += new System.EventHandler(this.btnInsertActivity_Click);
            // 
            // fitnessActivityTBTableAdapter
            // 
            this.fitnessActivityTBTableAdapter.ClearBeforeFill = true;
            // 
            // goToUserToolStripMenuItem
            // 
            this.goToUserToolStripMenuItem.Name = "goToUserToolStripMenuItem";
            this.goToUserToolStripMenuItem.Size = new System.Drawing.Size(91, 24);
            this.goToUserToolStripMenuItem.Text = "Go to User";
            this.goToUserToolStripMenuItem.Click += new System.EventHandler(this.goToUserToolStripMenuItem_Click);
            // 
            // Activities
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(776, 677);
            this.Controls.Add(this.btnInsertActivity);
            this.Controls.Add(this.dgvActivity);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.txtFitnessActivityID);
            this.Controls.Add(this.txtFitnessActivityName);
            this.Controls.Add(this.txtM1);
            this.Controls.Add(this.txtM2);
            this.Controls.Add(this.txtM3);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Activities";
            this.Text = "Activities";
            this.Load += new System.EventHandler(this.Activities_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActivity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fitnessActivityTBBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fitnessDataSet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem dashboardToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem accountToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem logoutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem activitiesToolStripMenuItem;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtM3;
        private System.Windows.Forms.TextBox txtM2;
        private System.Windows.Forms.TextBox txtM1;
        private System.Windows.Forms.TextBox txtFitnessActivityName;
        private System.Windows.Forms.TextBox txtFitnessActivityID;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.DataGridView dgvActivity;
        private System.Windows.Forms.Button btnInsertActivity;
        private FitnessDataSet fitnessDataSet;
        private System.Windows.Forms.BindingSource fitnessActivityTBBindingSource;
        private FitnessDataSetTableAdapters.FitnessActivityTBTableAdapter fitnessActivityTBTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn fitnessActivityIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn fitnessActivityNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn metricOneDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn metricTwoDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn metricThreeDataGridViewTextBoxColumn;
        private System.Windows.Forms.ToolStripMenuItem goToUserToolStripMenuItem;
    }
}