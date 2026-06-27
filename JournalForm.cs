using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace TeacherJournal
{
    public partial class JournalForm : Form
    {
        private int _tid;
        private string _tname;

        public JournalForm(int teacherId, string teacherName)
        {
            _tid = teacherId;
            _tname = teacherName;
            InitializeComponent();
            lblTeacherName.Text = _tname;

            // Загружаем фон и лого
            string bgPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "background.png");
            if (File.Exists(bgPath)) picBackground.Image = Image.FromFile(bgPath);
            string logoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logo.png");
            if (File.Exists(logoPath)) picLogo.Image = Image.FromFile(logoPath);
        }

        private void btnGrades_Click(object sender, EventArgs e)
        { new GradesViewForm(_tid).ShowDialog(); }

        private void btnAttendance_Click(object sender, EventArgs e)
        { new AttendanceViewForm(_tid).ShowDialog(); }

        private void btnDebts_Click(object sender, EventArgs e)
        { new DebtsViewForm(_tid).ShowDialog(); }

        private void btnStats_Click(object sender, EventArgs e)
        { new StatsViewForm(_tid).ShowDialog(); }

        private void btnProfile_Click(object sender, EventArgs e)
        { new ProfileViewForm(_tid).ShowDialog(); }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Выйти из журнала?", "Выход", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                Close();
        }
    }
}
