using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;
namespace StudyAdmin
{
    public partial class EditStudentForm : Form
    {
        private int _id;
        public EditStudentForm(int studentId) { _id = studentId; InitializeComponent(); }

        private void EditStudentForm_Load(object sender, EventArgs e)
        {
            // Загружаем группы в ComboBox
            try
            {
                using (var c = DatabaseHelper.GetMainConnection())
                {
                    var dt = DatabaseHelper.ExecuteQueryByName(c, "GroupsList");
                    cmbGroup.DataSource = dt; cmbGroup.DisplayMember = "GroupName"; cmbGroup.ValueMember = "GroupID";
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }

            cmbStatus.Items.AddRange(new[]{"Учится","Отчислен","Академический отпуск"});
            cmbStatus.SelectedIndex = 0;

            if (_id > 0) // Редактирование — загружаем данные
            {
                Text = "Редактирование студента";
                try
                {
                    using (var c = DatabaseHelper.GetMainConnection())
                    {
                        var dt = DatabaseHelper.ExecuteQuery(c, "SELECT * FROM Students WHERE StudentID=?", new OleDbParameter("@id", _id));
                        if (dt.Rows.Count > 0)
                        {
                            var r = dt.Rows[0];
                            txtFullName.Text = r["FullName"].ToString();
                            cmbGroup.SelectedValue = Convert.ToInt32(r["GroupID"]);
                            txtPhone.Text = r["Phone"].ToString();
                            txtEmail.Text = r["Email"].ToString();
                            cmbStatus.SelectedItem = r["Status"].ToString();
                        }
                    }
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFullName.Text.Trim())) { MessageBox.Show("Введите ФИО."); return; }
            if (cmbGroup.SelectedValue == null) { MessageBox.Show("Выберите группу."); return; }
            try
            {
                using (var c = DatabaseHelper.GetMainConnection())
                {
                    if (_id == 0) // Добавление
                    {
                        DatabaseHelper.ExecuteNonQuery(c,
                            "INSERT INTO Students (FullName,GroupID,Phone,Email,Status) VALUES (?,?,?,?,?)",
                            new OleDbParameter("@fn", txtFullName.Text.Trim()),
                            new OleDbParameter("@g", Convert.ToInt32(cmbGroup.SelectedValue)),
                            new OleDbParameter("@ph", txtPhone.Text.Trim()),
                            new OleDbParameter("@em", txtEmail.Text.Trim()),
                            new OleDbParameter("@st", cmbStatus.SelectedItem!.ToString()!));
                    }
                    else // Редактирование
                    {
                        DatabaseHelper.ExecuteNonQuery(c,
                            "UPDATE Students SET FullName=?, GroupID=?, Phone=?, Email=?, Status=? WHERE StudentID=?",
                            new OleDbParameter("@fn", txtFullName.Text.Trim()),
                            new OleDbParameter("@g", Convert.ToInt32(cmbGroup.SelectedValue)),
                            new OleDbParameter("@ph", txtPhone.Text.Trim()),
                            new OleDbParameter("@em", txtEmail.Text.Trim()),
                            new OleDbParameter("@st", cmbStatus.SelectedItem!.ToString()!),
                            new OleDbParameter("@id", _id));
                    }
                    DialogResult = DialogResult.OK; Close();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }
}
