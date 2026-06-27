using System;
using System.Data.OleDb;
using System.Windows.Forms;
namespace TeacherJournal
{
    // Регистрация преподавателя.
    // Создаёт запись в AuthDB (Users, роль Teacher)
    // и запись в GradeDB (Teachers) с привязкой по UserID.
    public partial class RegisterForm : Form
    {
        public RegisterForm() { InitializeComponent(); }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text.Trim();
            string confirm = txtConfirm.Text.Trim();
            string department = txtDepartment.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            { MessageBox.Show("Заполните ФИО, логин и пароль.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            if (password != confirm)
            { MessageBox.Show("Пароли не совпадают.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }

            try
            {
                int newUserId;

                // Шаг 1: создаём пользователя в AuthDB
                using (var ac = DatabaseHelper.GetAuthConnection())
                {
                    // Проверяем, не занят ли логин
                    var cnt = DatabaseHelper.ExecuteScalar(ac, "SELECT COUNT(*) FROM Users WHERE Login=?",
                        new OleDbParameter("@l", login));
                    if (Convert.ToInt32(cnt) > 0)
                    { MessageBox.Show("Этот логин уже занят.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

                    // Вставляем пользователя с ролью Teacher
                    DatabaseHelper.ExecuteNonQuery(ac,
                        "INSERT INTO Users (Login, [Password], FullName, Role, IsBlocked) VALUES (?, ?, ?, 'Teacher', False)",
                        new OleDbParameter("@l", login),
                        new OleDbParameter("@p", password),
                        new OleDbParameter("@f", fullName));

                    // Получаем UserID только что созданного пользователя
                    var uid = DatabaseHelper.ExecuteScalar(ac,
                        "SELECT MAX(UserID) FROM Users WHERE Login=?",
                        new OleDbParameter("@l", login));
                    newUserId = Convert.ToInt32(uid);
                }

                // Шаг 2: создаём запись преподавателя в GradeDB
                using (var mc = DatabaseHelper.GetMainConnection())
                {
                    DatabaseHelper.ExecuteNonQuery(mc,
                        "INSERT INTO Teachers (UserID, FullName, Department, Phone, Email) VALUES (?, ?, ?, ?, ?)",
                        new OleDbParameter("@u", newUserId),
                        new OleDbParameter("@fn", fullName),
                        new OleDbParameter("@d", string.IsNullOrEmpty(department) ? (object)DBNull.Value : department),
                        new OleDbParameter("@ph", string.IsNullOrEmpty(phone) ? (object)DBNull.Value : phone),
                        new OleDbParameter("@em", string.IsNullOrEmpty(email) ? (object)DBNull.Value : email));
                }

                MessageBox.Show("Регистрация прошла успешно!\nТеперь вы можете войти.", "Готово",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при регистрации:\n" + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
