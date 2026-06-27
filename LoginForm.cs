using System;
using System.Data.OleDb;
using System.IO;
using System.Windows.Forms;

namespace StudyAdmin
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            // Загружаем логотип
            string logoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logo.png");
            if (File.Exists(logoPath))
                picLogo.Image = System.Drawing.Image.FromFile(logoPath);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text.Trim();
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            { MessageBox.Show("Введите логин и пароль.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                using (var conn = DatabaseHelper.GetAuthConnection())
                {
                    var dt = DatabaseHelper.ExecuteQuery(conn,
                        "SELECT UserID, FullName, Role, IsBlocked FROM Users WHERE Login=? AND [Password]=?",
                        new OleDbParameter("@l", login), new OleDbParameter("@p", password));
                    if (dt.Rows.Count == 0) { MessageBox.Show("Неверный логин или пароль.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
                    var row = dt.Rows[0];
                    if (Convert.ToBoolean(row["IsBlocked"])) { MessageBox.Show("Учётная запись заблокирована.", "Доступ запрещён", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
                    if (row["Role"].ToString() != "Admin") { MessageBox.Show("Доступ только для сотрудников учебной части.", "Доступ запрещён", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                    var main = new MainForm(Convert.ToInt32(row["UserID"]), row["FullName"].ToString()!);
                    main.FormClosed += (s, a) => this.Close();
                    main.Show(); this.Hide();
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void lnkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        { new RegisterForm().ShowDialog(); }
    }
}
