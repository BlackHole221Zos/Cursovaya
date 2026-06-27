using System;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Windows.Forms;

namespace TeacherJournal
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            string logoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logo.png");
            if (File.Exists(logoPath))
                picLogo.Image = System.Drawing.Image.FromFile(logoPath);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim(), password = txtPassword.Text.Trim();
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            { MessageBox.Show("Введите логин и пароль.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                int userId; string fullName;
                using (var ac = DatabaseHelper.GetAuthConnection())
                {
                    var dt = DatabaseHelper.ExecuteQuery(ac,
                        "SELECT UserID, FullName, Role, IsBlocked FROM Users WHERE Login=? AND [Password]=?",
                        new OleDbParameter("@l", login), new OleDbParameter("@p", password));
                    if (dt.Rows.Count == 0) { MessageBox.Show("Неверный логин или пароль.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
                    var row = dt.Rows[0];
                    if (Convert.ToBoolean(row["IsBlocked"])) { MessageBox.Show("Учётная запись заблокирована.", "Доступ запрещён", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
                    if (row["Role"].ToString() != "Teacher") { MessageBox.Show("Доступ только для преподавателей.", "Доступ запрещён", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                    userId = Convert.ToInt32(row["UserID"]); fullName = row["FullName"].ToString()!;
                }
                int teacherId;
                using (var mc = DatabaseHelper.GetMainConnection())
                {
                    var tid = DatabaseHelper.ExecuteScalar(mc, "SELECT TeacherID FROM Teachers WHERE UserID=?", new OleDbParameter("@u", userId));
                    if (tid == null || tid == DBNull.Value) { MessageBox.Show("Преподаватель не найден.\nОбратитесь к администратору.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
                    teacherId = Convert.ToInt32(tid);
                }
                var jf = new JournalForm(teacherId, fullName);
                jf.FormClosed += (s, a) => Close();
                jf.Show(); Hide();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void lnkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        { new RegisterForm().ShowDialog(); }
    }
}
