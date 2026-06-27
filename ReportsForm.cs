using System;
using System.Windows.Forms;
namespace StudyAdmin
{
    public partial class ReportsForm : Form
    {
        public ReportsForm() { InitializeComponent(); }
        private void ReportsForm_Load(object sender, EventArgs e) => LoadStats();
        private void LoadStats()
        {
            try
            {
                using (var c = DatabaseHelper.GetMainConnection())
                {
                    lblStudents.Text = $"Студентов: {DatabaseHelper.ExecuteScalar(c,"SELECT COUNT(*) FROM Students")}";
                    lblGroups.Text = $"Групп: {DatabaseHelper.ExecuteScalar(c,"SELECT COUNT(*) FROM Groups")}";
                    lblSubjects.Text = $"Дисциплин: {DatabaseHelper.ExecuteScalar(c,"SELECT COUNT(*) FROM Subjects")}";
                    lblTeachers.Text = $"Преподавателей: {DatabaseHelper.ExecuteScalar(c,"SELECT COUNT(*) FROM Teachers")}";
                    var avg = DatabaseHelper.ExecuteScalar(c,"SELECT AVG(GradeValue) FROM Grades");
                    lblAvg.Text = (avg!=null&&avg!=DBNull.Value) ? $"Средний балл: {Convert.ToDouble(avg):F2}" : "Средний балл: нет данных";
                    lblDebts.Text = $"Задолженностей: {DatabaseHelper.ExecuteScalar(c,"SELECT COUNT(*) FROM Grades WHERE GradeValue < 3")}";
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
        private void btnRefresh_Click(object sender, EventArgs e) => LoadStats();
    }
}
