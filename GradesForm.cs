using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace StudyAdmin
{
    public partial class GradesForm : Form
    {
        public GradesForm() { InitializeComponent(); }
        private void GradesForm_Load(object sender, EventArgs e) => LoadAll();

        private void LoadAll()
        {
            try
            {
                using (var c = DatabaseHelper.GetMainConnection())
                {
                    var dt = DatabaseHelper.ExecuteQueryByName(c, "GradesOverview");
                    dgv.DataSource = dt;
                    lblCount.Text = $"Записей: {dt.Rows.Count}";
                    HighlightDebts();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnAll_Click(object sender, EventArgs e) => LoadAll();

        private void btnDebts_Click(object sender, EventArgs e)
        {
            try
            {
                using (var c = DatabaseHelper.GetMainConnection())
                {
                    var dt = DatabaseHelper.ExecuteQueryByName(c, "AcademicDebts");
                    dgv.DataSource = dt;
                    lblCount.Text = $"Задолженности: {dt.Rows.Count}";
                    HighlightDebts();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadAll();

        /// <summary>
        /// Выделяет красным строки с оценкой 2
        /// </summary>
        private void HighlightDebts()
        {
            foreach (DataGridViewRow row in dgv.Rows)
            {
                // Ищем столбец с оценкой (может называться "Оценка" или "GradeValue")
                string colName = null;
                if (dgv.Columns.Contains("Оценка")) colName = "Оценка";
                else if (dgv.Columns.Contains("GradeValue")) colName = "GradeValue";

                if (colName != null && row.Cells[colName].Value != null && row.Cells[colName].Value != DBNull.Value)
                {
                    int grade;
                    if (int.TryParse(row.Cells[colName].Value.ToString(), out grade) && grade < 3)
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 230, 230);
                        row.DefaultCellStyle.ForeColor = Color.FromArgb(180, 30, 30);
                    }
                }
            }
        }
    }
}
