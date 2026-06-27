using System;
using System.Data.OleDb;
using System.IO;
using System.Windows.Forms;

namespace TeacherJournal
{
    public class ProfileViewForm : Form
    {
        private int _tid;
        private PictureBox picBanner; private Label lblTitle;
        private Label lblName, lblDept, lblPhone, lblEmail;

        public ProfileViewForm(int teacherId) { _tid = teacherId; BuildUI(); Load += (s, e) => LoadData(); }

        private void LoadData()
        { try { using (var c = DatabaseHelper.GetMainConnection()) {
            var dt = DatabaseHelper.ExecuteQuery(c, "SELECT FullName,Department,Phone,Email FROM Teachers WHERE TeacherID=?", new OleDbParameter("@id", _tid));
            if (dt.Rows.Count > 0) { var r = dt.Rows[0];
                lblName.Text = $"ФИО: {r["FullName"]}"; lblDept.Text = $"Кафедра: {r["Department"]}";
                lblPhone.Text = $"Телефон: {r["Phone"]}"; lblEmail.Text = $"Email: {r["Email"]}"; }
          }} catch (Exception ex) { MessageBox.Show(ex.Message); } }

        private void BuildUI()
        {
            picBanner = new PictureBox(); lblTitle = new Label();
            lblName = new Label(); lblDept = new Label(); lblPhone = new Label(); lblEmail = new Label();

            picBanner.Dock = DockStyle.Top; picBanner.Height = 55; picBanner.SizeMode = PictureBoxSizeMode.StretchImage;
            picBanner.BackColor = System.Drawing.Color.FromArgb(25,35,55);
            string bp = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "background.png");
            if (File.Exists(bp)) picBanner.Image = System.Drawing.Image.FromFile(bp);
            lblTitle.Text = "Профиль преподавателя"; lblTitle.Font = new System.Drawing.Font("Segoe UI",16F,System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.White; lblTitle.BackColor = System.Drawing.Color.Transparent;
            lblTitle.AutoSize = true; lblTitle.Location = new System.Drawing.Point(20,12); picBanner.Controls.Add(lblTitle);

            var panel = new Panel(); panel.BackColor = System.Drawing.Color.White;
            panel.Location = new System.Drawing.Point(40,80); panel.Size = new System.Drawing.Size(400,230);

            var f = new System.Drawing.Font("Segoe UI", 13F); int y = 25;
            lblName.Font = f; lblName.AutoSize = true; lblName.Text = "ФИО: ..."; lblName.Location = new System.Drawing.Point(25, y); y += 45;
            lblDept.Font = f; lblDept.AutoSize = true; lblDept.Text = "Кафедра: ..."; lblDept.Location = new System.Drawing.Point(25, y); y += 45;
            lblPhone.Font = f; lblPhone.AutoSize = true; lblPhone.Text = "Телефон: ..."; lblPhone.Location = new System.Drawing.Point(25, y); y += 45;
            lblEmail.Font = f; lblEmail.AutoSize = true; lblEmail.Text = "Email: ..."; lblEmail.Location = new System.Drawing.Point(25, y);

            panel.Controls.AddRange(new Control[] { lblName, lblDept, lblPhone, lblEmail });

            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F); AutoScaleMode = AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(243, 245, 249); ClientSize = new System.Drawing.Size(480, 340);
            Controls.AddRange(new Control[] { picBanner, panel });
            FormBorderStyle = FormBorderStyle.FixedSingle; MaximizeBox = false; StartPosition = FormStartPosition.CenterParent;
            Text = "Профиль"; Name = "ProfileViewForm";
        }
    }
}
