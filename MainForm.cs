using System;
using System.Windows.Forms;
namespace StudyAdmin
{
    public partial class MainForm : Form
    {
        private int _userId; private string _fullName;
        public MainForm(int userId, string fullName)
        { _userId = userId; _fullName = fullName; InitializeComponent(); lblWelcome.Text = "Добро пожаловать, " + _fullName; }

        private void btnStudents_Click(object sender, EventArgs e) => new StudentsForm().ShowDialog();
        private void btnGroups_Click(object sender, EventArgs e) => new GroupsForm().ShowDialog();
        private void btnSubjects_Click(object sender, EventArgs e) => new SubjectsForm().ShowDialog();
        private void btnTeachers_Click(object sender, EventArgs e) => new TeachersForm().ShowDialog();
        private void btnGrades_Click(object sender, EventArgs e) => new GradesForm().ShowDialog();
        private void btnReports_Click(object sender, EventArgs e) => new ReportsForm().ShowDialog();
        private void btnUsers_Click(object sender, EventArgs e) => new UsersForm().ShowDialog();
        private void btnLogout_Click(object sender, EventArgs e)
        { if (MessageBox.Show("Выйти из системы?","Выход",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes) Close(); }
    }
}
