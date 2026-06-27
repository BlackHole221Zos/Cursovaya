namespace TeacherJournal
{
    partial class RegisterForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.PictureBox picBanner;
        private System.Windows.Forms.Label lblBTitle;
        private System.Windows.Forms.Panel panelCenter;
        private System.Windows.Forms.Label lblFN;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblLg;
        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.Label lblPw;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblCf;
        private System.Windows.Forms.TextBox txtConfirm;
        private System.Windows.Forms.Label lblDp;
        private System.Windows.Forms.TextBox txtDepartment;
        private System.Windows.Forms.Label lblPh;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblEm;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Button btnRegister;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.picBanner = new System.Windows.Forms.PictureBox();
            this.lblBTitle = new System.Windows.Forms.Label();
            this.panelCenter = new System.Windows.Forms.Panel();
            this.lblFN = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblLg = new System.Windows.Forms.Label();
            this.txtLogin = new System.Windows.Forms.TextBox();
            this.lblPw = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblCf = new System.Windows.Forms.Label();
            this.txtConfirm = new System.Windows.Forms.TextBox();
            this.lblDp = new System.Windows.Forms.Label();
            this.txtDepartment = new System.Windows.Forms.TextBox();
            this.lblPh = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblEm = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.btnRegister = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picBanner)).BeginInit();
            this.panelCenter.SuspendLayout();
            this.SuspendLayout();
            //
            // picBanner
            //
            this.picBanner.BackColor = System.Drawing.Color.FromArgb(25, 35, 55);
            this.picBanner.Dock = System.Windows.Forms.DockStyle.Top;
            this.picBanner.Location = new System.Drawing.Point(0, 0);
            this.picBanner.Name = "picBanner";
            this.picBanner.Size = new System.Drawing.Size(480, 55);
            this.picBanner.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picBanner.Controls.Add(this.lblBTitle);
            //
            // lblBTitle
            //
            this.lblBTitle.AutoSize = true;
            this.lblBTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblBTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblBTitle.ForeColor = System.Drawing.Color.White;
            this.lblBTitle.Location = new System.Drawing.Point(15, 12);
            this.lblBTitle.Name = "lblBTitle";
            this.lblBTitle.Text = "Регистрация преподавателя";
            //
            // panelCenter
            //
            this.panelCenter.BackColor = System.Drawing.Color.White;
            this.panelCenter.Location = new System.Drawing.Point(40, 75);
            this.panelCenter.Name = "panelCenter";
            this.panelCenter.Size = new System.Drawing.Size(400, 490);
            this.panelCenter.Controls.Add(this.lblFN);
            this.panelCenter.Controls.Add(this.txtFullName);
            this.panelCenter.Controls.Add(this.lblLg);
            this.panelCenter.Controls.Add(this.txtLogin);
            this.panelCenter.Controls.Add(this.lblPw);
            this.panelCenter.Controls.Add(this.txtPassword);
            this.panelCenter.Controls.Add(this.lblCf);
            this.panelCenter.Controls.Add(this.txtConfirm);
            this.panelCenter.Controls.Add(this.lblDp);
            this.panelCenter.Controls.Add(this.txtDepartment);
            this.panelCenter.Controls.Add(this.lblPh);
            this.panelCenter.Controls.Add(this.txtPhone);
            this.panelCenter.Controls.Add(this.lblEm);
            this.panelCenter.Controls.Add(this.txtEmail);
            this.panelCenter.Controls.Add(this.btnRegister);
            //
            // lblFN
            //
            this.lblFN.AutoSize = true; this.lblFN.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblFN.Location = new System.Drawing.Point(25, 10); this.lblFN.Text = "ФИО:";
            // txtFullName
            this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtFullName.Location = new System.Drawing.Point(25, 33); this.txtFullName.Size = new System.Drawing.Size(350, 25);
            // lblLg
            this.lblLg.AutoSize = true; this.lblLg.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblLg.Location = new System.Drawing.Point(25, 68); this.lblLg.Text = "Логин:";
            // txtLogin
            this.txtLogin.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtLogin.Location = new System.Drawing.Point(25, 91); this.txtLogin.Size = new System.Drawing.Size(350, 25);
            // lblPw
            this.lblPw.AutoSize = true; this.lblPw.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPw.Location = new System.Drawing.Point(25, 126); this.lblPw.Text = "Пароль:";
            // txtPassword
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 10F); this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.Location = new System.Drawing.Point(25, 149); this.txtPassword.Size = new System.Drawing.Size(350, 25);
            // lblCf
            this.lblCf.AutoSize = true; this.lblCf.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCf.Location = new System.Drawing.Point(25, 184); this.lblCf.Text = "Подтверждение:";
            // txtConfirm
            this.txtConfirm.Font = new System.Drawing.Font("Segoe UI", 10F); this.txtConfirm.UseSystemPasswordChar = true;
            this.txtConfirm.Location = new System.Drawing.Point(25, 207); this.txtConfirm.Size = new System.Drawing.Size(350, 25);
            // lblDp
            this.lblDp.AutoSize = true; this.lblDp.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDp.Location = new System.Drawing.Point(25, 242); this.lblDp.Text = "Кафедра:";
            // txtDepartment
            this.txtDepartment.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDepartment.Location = new System.Drawing.Point(25, 265); this.txtDepartment.Size = new System.Drawing.Size(350, 25);
            // lblPh
            this.lblPh.AutoSize = true; this.lblPh.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPh.Location = new System.Drawing.Point(25, 300); this.lblPh.Text = "Телефон:";
            // txtPhone
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPhone.Location = new System.Drawing.Point(25, 323); this.txtPhone.Size = new System.Drawing.Size(350, 25);
            // lblEm
            this.lblEm.AutoSize = true; this.lblEm.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblEm.Location = new System.Drawing.Point(25, 358); this.lblEm.Text = "Email:";
            // txtEmail
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtEmail.Location = new System.Drawing.Point(25, 381); this.txtEmail.Size = new System.Drawing.Size(350, 25);
            //
            // btnRegister
            //
            this.btnRegister.BackColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.btnRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnRegister.ForeColor = System.Drawing.Color.White;
            this.btnRegister.Location = new System.Drawing.Point(25, 425);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(350, 42);
            this.btnRegister.Text = "Зарегистрироваться";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            //
            // RegisterForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(243, 245, 249);
            this.ClientSize = new System.Drawing.Size(480, 590);
            this.Controls.Add(this.picBanner);
            this.Controls.Add(this.panelCenter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "RegisterForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Регистрация преподавателя";
            ((System.ComponentModel.ISupportInitialize)(this.picBanner)).EndInit();
            this.panelCenter.ResumeLayout(false);
            this.panelCenter.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
