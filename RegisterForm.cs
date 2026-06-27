using System;
using System.Data.OleDb;
using System.Windows.Forms;
namespace StudyAdmin
{
    public partial class RegisterForm : Form
    {
        public RegisterForm() { InitializeComponent(); }
        private void btnRegister_Click(object sender, EventArgs e)
        {
            string fn = txtFullName.Text.Trim(), lg = txtLogin.Text.Trim(), pw = txtPassword.Text.Trim(), pw2 = txtConfirm.Text.Trim();
            if (string.IsNullOrEmpty(fn) || string.IsNullOrEmpty(lg) || string.IsNullOrEmpty(pw))
            { MessageBox.Show("Заполните все поля."); return; }
            if (pw != pw2) { MessageBox.Show("Пароли не совпадают."); return; }
            try
            {
                using (var c = DatabaseHelper.GetAuthConnection())
                {
                    if (Convert.ToInt32(DatabaseHelper.ExecuteScalar(c, "SELECT COUNT(*) FROM Users WHERE Login=?", new OleDbParameter("@l", lg))) > 0)
                    { MessageBox.Show("Логин занят."); return; }
                    DatabaseHelper.ExecuteNonQuery(c, "INSERT INTO Users (Login,[Password],FullName,Role,IsBlocked) VALUES (?,?,?,'Admin',False)",
                        new OleDbParameter("@l", lg), new OleDbParameter("@p", pw), new OleDbParameter("@f", fn));
                    MessageBox.Show("Регистрация прошла успешно!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }
}
