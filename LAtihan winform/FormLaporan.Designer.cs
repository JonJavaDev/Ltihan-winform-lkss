namespace LAtihan_winform
{
    partial class FormLaporan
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea5 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend5 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series5 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.Logout = new System.Windows.Forms.Button();
            this.LogActivity = new System.Windows.Forms.Button();
            this.KelolaLaporan = new System.Windows.Forms.Button();
            this.KelolaUser = new System.Windows.Forms.Button();
            this.Generate = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.SuspendLayout();
            // 
            // Logout
            // 
            this.Logout.Location = new System.Drawing.Point(35, 358);
            this.Logout.Name = "Logout";
            this.Logout.Size = new System.Drawing.Size(75, 28);
            this.Logout.TabIndex = 0;
            this.Logout.Text = "Logout";
            this.Logout.UseVisualStyleBackColor = true;
            this.Logout.Click += new System.EventHandler(this.Logout_Click);
            // 
            // LogActivity
            // 
            this.LogActivity.Location = new System.Drawing.Point(22, 285);
            this.LogActivity.Name = "LogActivity";
            this.LogActivity.Size = new System.Drawing.Size(113, 23);
            this.LogActivity.TabIndex = 1;
            this.LogActivity.Text = "Log Activity";
            this.LogActivity.UseVisualStyleBackColor = true;
            this.LogActivity.Click += new System.EventHandler(this.LogActivity_Click);
            // 
            // KelolaLaporan
            // 
            this.KelolaLaporan.Location = new System.Drawing.Point(22, 256);
            this.KelolaLaporan.Name = "KelolaLaporan";
            this.KelolaLaporan.Size = new System.Drawing.Size(113, 23);
            this.KelolaLaporan.TabIndex = 2;
            this.KelolaLaporan.Text = "Kelola Laporan";
            this.KelolaLaporan.UseVisualStyleBackColor = true;
            this.KelolaLaporan.Click += new System.EventHandler(this.KelolaLaporan_Click);
            // 
            // KelolaUser
            // 
            this.KelolaUser.Location = new System.Drawing.Point(22, 227);
            this.KelolaUser.Name = "KelolaUser";
            this.KelolaUser.Size = new System.Drawing.Size(113, 23);
            this.KelolaUser.TabIndex = 3;
            this.KelolaUser.Text = "Kelola User";
            this.KelolaUser.UseVisualStyleBackColor = true;
            this.KelolaUser.Click += new System.EventHandler(this.KelolaUser_Click);
            // 
            // Generate
            // 
            this.Generate.Location = new System.Drawing.Point(471, 256);
            this.Generate.Name = "Generate";
            this.Generate.Size = new System.Drawing.Size(124, 37);
            this.Generate.TabIndex = 4;
            this.Generate.Text = "Generate";
            this.Generate.UseVisualStyleBackColor = true;
            this.Generate.Click += new System.EventHandler(this.Generate_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(311, 84);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(456, 166);
            this.dataGridView1.TabIndex = 5;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(345, 12);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(200, 20);
            this.dateTimePicker1.TabIndex = 6;
            // 
            // dateTimePicker2
            // 
            this.dateTimePicker2.Location = new System.Drawing.Point(471, 53);
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.Size = new System.Drawing.Size(200, 20);
            this.dateTimePicker2.TabIndex = 7;
            // 
            // chart1
            // 
            chartArea5.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea5);
            legend5.Name = "Legend1";
            this.chart1.Legends.Add(legend5);
            this.chart1.Location = new System.Drawing.Point(226, 299);
            this.chart1.Name = "chart1";
            series5.ChartArea = "ChartArea1";
            series5.Legend = "Legend1";
            series5.Name = "Series1";
            this.chart1.Series.Add(series5);
            this.chart1.Size = new System.Drawing.Size(562, 150);
            this.chart1.TabIndex = 8;
            this.chart1.Text = "chart1";
            // 
            // FormLaporan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.chart1);
            this.Controls.Add(this.dateTimePicker2);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.Generate);
            this.Controls.Add(this.KelolaUser);
            this.Controls.Add(this.KelolaLaporan);
            this.Controls.Add(this.LogActivity);
            this.Controls.Add(this.Logout);
            this.Name = "FormLaporan";
            this.Text = "FormLaporan";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button Logout;
        private System.Windows.Forms.Button LogActivity;
        private System.Windows.Forms.Button KelolaLaporan;
        private System.Windows.Forms.Button KelolaUser;
        private System.Windows.Forms.Button Generate;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
    }
}