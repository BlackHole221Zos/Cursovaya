namespace StudyAdmin
{
    partial class ReportsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.PictureBox picBanner;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelStats;
        private System.Windows.Forms.Label lblStudents;
        private System.Windows.Forms.Label lblGroups;
        private System.Windows.Forms.Label lblSubjects;
        private System.Windows.Forms.Label lblTeachers;
        private System.Windows.Forms.Label lblAvg;
        private System.Windows.Forms.Label lblDebts;
        private System.Windows.Forms.Button btnRefresh;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.picBanner = new System.Windows.Forms.PictureBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelStats = new System.Windows.Forms.Panel();
            this.lblStudents = new System.Windows.Forms.Label();
            this.lblGroups = new System.Windows.Forms.Label();
            this.lblSubjects = new System.Windows.Forms.Label();
            this.lblTeachers = new System.Windows.Forms.Label();
            this.lblAvg = new System.Windows.Forms.Label();
            this.lblDebts = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picBanner)).BeginInit();
            this.panelStats.SuspendLayout();
            this.SuspendLayout();
            //
            // picBanner
            //
            this.picBanner.BackColor = System.Drawing.Color.FromArgb(25, 35, 55);
            this.picBanner.Dock = System.Windows.Forms.DockStyle.Top;
            this.picBanner.Location = new System.Drawing.Point(0, 0);
            this.picBanner.Name = "picBanner";
            this.picBanner.Size = new System.Drawing.Size(480, 60);
            this.picBanner.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picBanner.Controls.Add(this.lblTitle);
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 14);
            this.lblTitle.Text = "Отчёты и статистика";
            //
            // panelStats
            //
            this.panelStats.BackColor = System.Drawing.Color.White;
            this.panelStats.Location = new System.Drawing.Point(40, 80);
            this.panelStats.Name = "panelStats";
            this.panelStats.Size = new System.Drawing.Size(400, 330);
            this.panelStats.Controls.Add(this.lblStudents);
            this.panelStats.Controls.Add(this.lblGroups);
            this.panelStats.Controls.Add(this.lblSubjects);
            this.panelStats.Controls.Add(this.lblTeachers);
            this.panelStats.Controls.Add(this.lblAvg);
            this.panelStats.Controls.Add(this.lblDebts);
            //
            // lblStudents
            //
            this.lblStudents.AutoSize = true; this.lblStudents.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblStudents.ForeColor = System.Drawing.Color.FromArgb(50, 50, 50);
            this.lblStudents.Location = new System.Drawing.Point(25, 20); this.lblStudents.Text = "Студентов: ...";
            //
            // lblGroups
            //
            this.lblGroups.AutoSize = true; this.lblGroups.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblGroups.ForeColor = System.Drawing.Color.FromArgb(50, 50, 50);
            this.lblGroups.Location = new System.Drawing.Point(25, 70); this.lblGroups.Text = "Групп: ...";
            //
            // lblSubjects
            //
            this.lblSubjects.AutoSize = true; this.lblSubjects.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblSubjects.ForeColor = System.Drawing.Color.FromArgb(50, 50, 50);
            this.lblSubjects.Location = new System.Drawing.Point(25, 120); this.lblSubjects.Text = "Дисциплин: ...";
            //
            // lblTeachers
            //
            this.lblTeachers.AutoSize = true; this.lblTeachers.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblTeachers.ForeColor = System.Drawing.Color.FromArgb(50, 50, 50);
            this.lblTeachers.Location = new System.Drawing.Point(25, 170); this.lblTeachers.Text = "Преподавателей: ...";
            //
            // lblAvg
            //
            this.lblAvg.AutoSize = true; this.lblAvg.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblAvg.ForeColor = System.Drawing.Color.FromArgb(46, 139, 87);
            this.lblAvg.Location = new System.Drawing.Point(25, 220); this.lblAvg.Text = "Средний балл: ...";
            //
            // lblDebts
            //
            this.lblDebts.AutoSize = true; this.lblDebts.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblDebts.ForeColor = System.Drawing.Color.FromArgb(180, 60, 60);
            this.lblDebts.Location = new System.Drawing.Point(25, 270); this.lblDebts.Text = "Задолженностей: ...";
            //
            // btnRefresh
            //
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(40, 425);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(120, 36);
            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            //
            // ReportsForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(243, 245, 249);
            this.ClientSize = new System.Drawing.Size(480, 480);
            this.Controls.Add(this.picBanner);
            this.Controls.Add(this.panelStats);
            this.Controls.Add(this.btnRefresh);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ReportsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Отчёты";
            this.Load += new System.EventHandler(this.ReportsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picBanner)).EndInit();
            this.panelStats.ResumeLayout(false);
            this.panelStats.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
