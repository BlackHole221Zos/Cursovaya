namespace TeacherJournal
{
    partial class JournalForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.PictureBox picBackground;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblAppTitle;
        private System.Windows.Forms.Label lblTeacherName;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnGrades;
        private System.Windows.Forms.Button btnAttendance;
        private System.Windows.Forms.Button btnDebts;
        private System.Windows.Forms.Button btnStats;
        private System.Windows.Forms.Button btnProfile;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.picBackground = new System.Windows.Forms.PictureBox();
            this.panelTop = new System.Windows.Forms.Panel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblAppTitle = new System.Windows.Forms.Label();
            this.lblTeacherName = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnGrades = new System.Windows.Forms.Button();
            this.btnAttendance = new System.Windows.Forms.Button();
            this.btnDebts = new System.Windows.Forms.Button();
            this.btnStats = new System.Windows.Forms.Button();
            this.btnProfile = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picBackground)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.SuspendLayout();
            //
            // picBackground — фон на всю форму
            //
            this.picBackground.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picBackground.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picBackground.BackColor = System.Drawing.Color.FromArgb(25, 35, 55);
            this.picBackground.Name = "picBackground";
            //
            // panelTop — полупрозрачная шапка
            //
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(180, 15, 23, 42);
            this.panelTop.Size = new System.Drawing.Size(800, 70);
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            //
            // picLogo
            //
            this.picLogo.Size = new System.Drawing.Size(40, 40);
            this.picLogo.Location = new System.Drawing.Point(20, 15);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Name = "picLogo";
            this.panelTop.Controls.Add(this.picLogo);
            //
            // lblAppTitle
            //
            this.lblAppTitle.Text = "Электронный журнал";
            this.lblAppTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblAppTitle.ForeColor = System.Drawing.Color.White;
            this.lblAppTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblAppTitle.AutoSize = true;
            this.lblAppTitle.Location = new System.Drawing.Point(68, 8);
            this.lblAppTitle.Name = "lblAppTitle";
            this.panelTop.Controls.Add(this.lblAppTitle);
            //
            // lblTeacherName
            //
            this.lblTeacherName.Text = "";
            this.lblTeacherName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTeacherName.ForeColor = System.Drawing.Color.FromArgb(170, 190, 220);
            this.lblTeacherName.BackColor = System.Drawing.Color.Transparent;
            this.lblTeacherName.AutoSize = true;
            this.lblTeacherName.Location = new System.Drawing.Point(68, 40);
            this.lblTeacherName.Name = "lblTeacherName";
            this.panelTop.Controls.Add(this.lblTeacherName);
            //
            // btnLogout
            //
            this.btnLogout.Text = "Выйти";
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(100, 255, 255, 255);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(80, 200, 210, 230);
            this.btnLogout.FlatAppearance.BorderSize = 1;
            this.btnLogout.Size = new System.Drawing.Size(75, 32);
            this.btnLogout.Location = new System.Drawing.Point(700, 19);
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            this.panelTop.Controls.Add(this.btnLogout);
            //
            // Кнопки по центру — 2 колонки, 3 ряда
            //
            int bw = 230, bh = 48, gx = 20, gy = 14;
            int totalW = 2 * bw + gx;
            int startX = (800 - totalW) / 2;
            int startY = 120;

            // btnGrades
            this.btnGrades.Text = "Оценки";
            this.btnGrades.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.btnGrades.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnGrades.Size = new System.Drawing.Size(bw, bh);
            this.btnGrades.Location = new System.Drawing.Point(startX, startY);
            this.btnGrades.BackColor = System.Drawing.Color.FromArgb(160, 255, 255, 255);
            this.btnGrades.ForeColor = System.Drawing.Color.FromArgb(240, 245, 255);
            this.btnGrades.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGrades.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(80, 180, 200, 240);
            this.btnGrades.FlatAppearance.BorderSize = 1;
            this.btnGrades.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(60, 100, 160, 255);
            this.btnGrades.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(90, 60, 120, 220);
            this.btnGrades.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGrades.Name = "btnGrades";
            this.btnGrades.Click += new System.EventHandler(this.btnGrades_Click);

            // btnAttendance
            this.btnAttendance.Text = "Посещаемость";
            this.btnAttendance.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.btnAttendance.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnAttendance.Size = new System.Drawing.Size(bw, bh);
            this.btnAttendance.Location = new System.Drawing.Point(startX + bw + gx, startY);
            this.btnAttendance.BackColor = System.Drawing.Color.FromArgb(160, 255, 255, 255);
            this.btnAttendance.ForeColor = System.Drawing.Color.FromArgb(240, 245, 255);
            this.btnAttendance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAttendance.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(80, 180, 200, 240);
            this.btnAttendance.FlatAppearance.BorderSize = 1;
            this.btnAttendance.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(60, 100, 160, 255);
            this.btnAttendance.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(90, 60, 120, 220);
            this.btnAttendance.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAttendance.Name = "btnAttendance";
            this.btnAttendance.Click += new System.EventHandler(this.btnAttendance_Click);

            // btnDebts
            this.btnDebts.Text = "Задолженности";
            this.btnDebts.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.btnDebts.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnDebts.Size = new System.Drawing.Size(bw, bh);
            this.btnDebts.Location = new System.Drawing.Point(startX, startY + bh + gy);
            this.btnDebts.BackColor = System.Drawing.Color.FromArgb(160, 255, 255, 255);
            this.btnDebts.ForeColor = System.Drawing.Color.FromArgb(240, 245, 255);
            this.btnDebts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDebts.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(80, 180, 200, 240);
            this.btnDebts.FlatAppearance.BorderSize = 1;
            this.btnDebts.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(60, 100, 160, 255);
            this.btnDebts.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(90, 60, 120, 220);
            this.btnDebts.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDebts.Name = "btnDebts";
            this.btnDebts.Click += new System.EventHandler(this.btnDebts_Click);

            // btnStats
            this.btnStats.Text = "Статистика";
            this.btnStats.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.btnStats.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnStats.Size = new System.Drawing.Size(bw, bh);
            this.btnStats.Location = new System.Drawing.Point(startX + bw + gx, startY + bh + gy);
            this.btnStats.BackColor = System.Drawing.Color.FromArgb(160, 255, 255, 255);
            this.btnStats.ForeColor = System.Drawing.Color.FromArgb(240, 245, 255);
            this.btnStats.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStats.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(80, 180, 200, 240);
            this.btnStats.FlatAppearance.BorderSize = 1;
            this.btnStats.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(60, 100, 160, 255);
            this.btnStats.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(90, 60, 120, 220);
            this.btnStats.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStats.Name = "btnStats";
            this.btnStats.Click += new System.EventHandler(this.btnStats_Click);

            // btnProfile
            this.btnProfile.Text = "Профиль";
            this.btnProfile.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.btnProfile.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnProfile.Size = new System.Drawing.Size(bw, bh);
            this.btnProfile.Location = new System.Drawing.Point(startX, startY + 2 * (bh + gy));
            this.btnProfile.BackColor = System.Drawing.Color.FromArgb(160, 255, 255, 255);
            this.btnProfile.ForeColor = System.Drawing.Color.FromArgb(240, 245, 255);
            this.btnProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProfile.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(80, 180, 200, 240);
            this.btnProfile.FlatAppearance.BorderSize = 1;
            this.btnProfile.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(60, 100, 160, 255);
            this.btnProfile.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(90, 60, 120, 220);
            this.btnProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProfile.Name = "btnProfile";
            this.btnProfile.Click += new System.EventHandler(this.btnProfile_Click);

            // Кнопки на фон
            this.picBackground.Controls.Add(this.panelTop);
            this.picBackground.Controls.Add(this.btnGrades);
            this.picBackground.Controls.Add(this.btnAttendance);
            this.picBackground.Controls.Add(this.btnDebts);
            this.picBackground.Controls.Add(this.btnStats);
            this.picBackground.Controls.Add(this.btnProfile);

            //
            // JournalForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(25, 35, 55);
            this.ClientSize = new System.Drawing.Size(800, 430);
            this.Controls.Add(this.picBackground);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "JournalForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Электронный журнал — Пользовательская версия";
            ((System.ComponentModel.ISupportInitialize)(this.picBackground)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
