using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;
namespace StudyAdmin
{
    public partial class StudentsForm : Form
    {
        public StudentsForm() { InitializeComponent(); }
        private void StudentsForm_Load(object sender, EventArgs e) => LoadData();

        private void LoadData()
        {
            try
            {
                using (var c = DatabaseHelper.GetMainConnection())
                {
                    dgv.DataSource = DatabaseHelper.ExecuteQueryByName(c, "StudentsWithGroups");
                    lblCount.Text = $"Всего: {dgv.Rows.Count}";
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (dgv.DataSource is DataTable dt)
            {
                string f = txtSearch.Text.Trim().Replace("'","''");
                dt.DefaultView.RowFilter = string.IsNullOrEmpty(f) ? "" : $"FullName LIKE '%{f}%'";
                lblCount.Text = $"Найдено: {dt.DefaultView.Count}";
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var ef = new EditStudentForm(0);
            if (ef.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            int id = Convert.ToInt32(dgv.CurrentRow.Cells["StudentID"].Value);
            var ef = new EditStudentForm(id);
            if (ef.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            int id = Convert.ToInt32(dgv.CurrentRow.Cells["StudentID"].Value);
            if (MessageBox.Show("Удалить студента?","Подтверждение",MessageBoxButtons.YesNo,MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                using (var c = DatabaseHelper.GetMainConnection())
                    DatabaseHelper.ExecuteNonQuery(c, "DELETE FROM Students WHERE StudentID=?", new OleDbParameter("@id", id));
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnRefresh_Click(object sender, EventArgs e) { txtSearch.Clear(); LoadData(); }
    }
}
