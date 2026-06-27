using System.Drawing;
using System.IO;

namespace StudyAdmin
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private PictureBox picBackground;
        private Panel panelTop; private Label lblAppTitle; private Label lblWelcome; private Button btnLogout;
        private PictureBox picLogo;
        private Button btnStudents; private Button btnGroups; private Button btnSubjects;
        private Button btnTeachers; private Button btnGrades; private Button btnReports; private Button btnUsers;

        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            picBackground = new PictureBox();
            panelTop = new Panel(); lblAppTitle = new Label(); lblWelcome = new Label(); btnLogout = new Button();
            picLogo = new PictureBox();
            btnStudents = new Button(); btnGroups = new Button(); btnSubjects = new Button();
            btnTeachers = new Button(); btnGrades = new Button(); btnReports = new Button(); btnUsers = new Button();

            // === Фоновая картинка на всю форму ===
            picBackground.Dock = DockStyle.Fill;
            picBackground.SizeMode = PictureBoxSizeMode.StretchImage;
            picBackground.BackColor = Color.FromArgb(25, 35, 55);
            string bgPath = Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "background.png");
            if (File.Exists(bgPath))
                picBackground.Image = Image.FromFile(bgPath);

            // === Шапка (поверх фона) ===
            panelTop.BackColor = Color.FromArgb(180, 15, 23, 42);
            panelTop.Size = new Size(800, 70);
            panelTop.Location = new Point(0, 0);

            picLogo.Size = new Size(40, 40);
            picLogo.Location = new Point(20, 15);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.BackColor = Color.Transparent;
            string logoPath = Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "logo.png");
            if (File.Exists(logoPath))
                picLogo.Image = Image.FromFile(logoPath);
            panelTop.Controls.Add(picLogo);

            lblAppTitle.Text = "АИС учёта успеваемости";
            lblAppTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblAppTitle.ForeColor = Color.White;
            lblAppTitle.BackColor = Color.Transparent;
            lblAppTitle.AutoSize = true; lblAppTitle.Location = new Point(68, 8);
            panelTop.Controls.Add(lblAppTitle);

            lblWelcome.Text = "";
            lblWelcome.Font = new Font("Segoe UI", 9.5F);
            lblWelcome.ForeColor = Color.FromArgb(170, 190, 220);
            lblWelcome.BackColor = Color.Transparent;
            lblWelcome.AutoSize = true; lblWelcome.Location = new Point(68, 40);
            panelTop.Controls.Add(lblWelcome);

            btnLogout.Text = "Выйти";
            btnLogout.Font = new Font("Segoe UI", 9F);
            btnLogout.BackColor = Color.FromArgb(100, 255, 255, 255);
            btnLogout.ForeColor = Color.White;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.FlatAppearance.BorderColor = Color.FromArgb(100, 200, 210, 230);
            btnLogout.FlatAppearance.BorderSize = 1;
            btnLogout.Size = new Size(75, 32);
            btnLogout.Location = new Point(700, 19);
            btnLogout.Cursor = Cursors.Hand; btnLogout.Click += btnLogout_Click;
            panelTop.Controls.Add(btnLogout);

            // === Кнопки по центру, прямо на фоне ===
            int bw = 230, bh = 48, gx = 20, gy = 14;
            int totalW = 2 * bw + gx;
            int startX = (800 - totalW) / 2;
            int startY = 120;

            string[] texts = { "Студенты", "Группы", "Дисциплины", "Преподаватели", "Успеваемость", "Отчёты и статистика", "Пользователи" };
            Button[] btns = { btnStudents, btnGroups, btnSubjects, btnTeachers, btnGrades, btnReports, btnUsers };
            System.EventHandler[] handlers = { btnStudents_Click, btnGroups_Click, btnSubjects_Click, btnTeachers_Click, btnGrades_Click, btnReports_Click, btnUsers_Click };

            for (int i = 0; i < 7; i++)
            {
                int col = i % 2;
                int row = i / 2;

                btns[i].Text = texts[i];
                btns[i].Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
                btns[i].TextAlign = ContentAlignment.MiddleCenter;
                btns[i].Size = new Size(bw, bh);
                btns[i].Location = new Point(startX + col * (bw + gx), startY + row * (bh + gy));
                btns[i].BackColor = Color.FromArgb(160, 255, 255, 255);
                btns[i].ForeColor = Color.FromArgb(240, 245, 255);
                btns[i].FlatStyle = FlatStyle.Flat;
                btns[i].FlatAppearance.BorderColor = Color.FromArgb(80, 180, 200, 240);
                btns[i].FlatAppearance.BorderSize = 1;
                btns[i].FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 100, 160, 255);
                btns[i].FlatAppearance.MouseDownBackColor = Color.FromArgb(90, 60, 120, 220);
                btns[i].Cursor = Cursors.Hand;
                btns[i].Click += handlers[i];

                picBackground.Controls.Add(btns[i]);
            }

            // Шапка поверх фона
            picBackground.Controls.Add(panelTop);

            // === Форма ===
            AutoScaleDimensions = new SizeF(7F, 15F); AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(25, 35, 55);
            ClientSize = new Size(800, 430);
            Controls.Add(picBackground);
            FormBorderStyle = FormBorderStyle.FixedSingle; MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "АИС учёта успеваемости — Панель управления"; Name = "MainForm";
        }
    }
}
