namespace StudyAdmin
{
    partial class RegisterForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.PictureBox picBanner;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelCenter;
        private System.Windows.Forms.Label lblFN;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblLg;
        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.Label lblPw;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblCf;
        private System.Windows.Forms.TextBox txtConfirm;
        private System.Windows.Forms.Button btnRegister;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.picBanner = new System.Windows.Forms.PictureBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelCenter = new System.Windows.Forms.Panel();
            this.lblFN = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblLg = new System.Windows.Forms.Label();
            this.txtLogin = new System.Windows.Forms.TextBox();
            this.lblPw = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblCf = new System.Windows.Forms.Label();
            this.txtConfirm = new System.Windows.Forms.TextBox();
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
            this.picBanner.TabIndex = 0;
            this.picBanner.TabStop = false;
            this.picBanner.Controls.Add(this.lblTitle);
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(15, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(230, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Регистрация сотрудника";
            //
            // panelCenter
            //
            this.panelCenter.BackColor = System.Drawing.Color.White;
            this.panelCenter.Controls.Add(this.lblFN);
            this.panelCenter.Controls.Add(this.txtFullName);
            this.panelCenter.Controls.Add(this.lblLg);
            this.panelCenter.Controls.Add(this.txtLogin);
            this.panelCenter.Controls.Add(this.lblPw);
            this.panelCenter.Controls.Add(this.txtPassword);
            this.panelCenter.Controls.Add(this.lblCf);
            this.panelCenter.Controls.Add(this.txtConfirm);
            this.panelCenter.Controls.Add(this.btnRegister);
            this.panelCenter.Location = new System.Drawing.Point(60, 80);
            this.panelCenter.Name = "panelCenter";
            this.panelCenter.Size = new System.Drawing.Size(360, 340);
            this.panelCenter.TabIndex = 1;
            //
            // lblFN
            //
            this.lblFN.AutoSize = true;
            this.lblFN.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblFN.Location = new System.Drawing.Point(30, 15);
            this.lblFN.Name = "lblFN";
            this.lblFN.Text = "ФИО:";
            //
            // txtFullName
            //
            this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtFullName.Location = new System.Drawing.Point(30, 40);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(300, 25);
            //
            // lblLg
            //
            this.lblLg.AutoSize = true;
            this.lblLg.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblLg.Location = new System.Drawing.Point(30, 80);
            this.lblLg.Name = "lblLg";
            this.lblLg.Text = "Логин:";
            //
            // txtLogin
            //
            this.txtLogin.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtLogin.Location = new System.Drawing.Point(30, 105);
            this.txtLogin.Name = "txtLogin";
            this.txtLogin.Size = new System.Drawing.Size(300, 25);
            //
            // lblPw
            //
            this.lblPw.AutoSize = true;
            this.lblPw.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPw.Location = new System.Drawing.Point(30, 145);
            this.lblPw.Name = "lblPw";
            this.lblPw.Text = "Пароль:";
            //
            // txtPassword
            //
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPassword.Location = new System.Drawing.Point(30, 170);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(300, 25);
            this.txtPassword.UseSystemPasswordChar = true;
            //
            // lblCf
            //
            this.lblCf.AutoSize = true;
            this.lblCf.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCf.Location = new System.Drawing.Point(30, 210);
            this.lblCf.Name = "lblCf";
            this.lblCf.Text = "Подтверждение:";
            //
            // txtConfirm
            //
            this.txtConfirm.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtConfirm.Location = new System.Drawing.Point(30, 235);
            this.txtConfirm.Name = "txtConfirm";
            this.txtConfirm.Size = new System.Drawing.Size(300, 25);
            this.txtConfirm.UseSystemPasswordChar = true;
            //
            // btnRegister
            //
            this.btnRegister.BackColor = System.Drawing.Color.FromArgb(46, 139, 87);
            this.btnRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnRegister.ForeColor = System.Drawing.Color.White;
            this.btnRegister.Location = new System.Drawing.Point(30, 280);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(300, 40);
            this.btnRegister.TabIndex = 8;
            this.btnRegister.Text = "Зарегистрироваться";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            //
            // RegisterForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(243, 245, 249);
            this.ClientSize = new System.Drawing.Size(480, 460);
            this.Controls.Add(this.picBanner);
            this.Controls.Add(this.panelCenter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "RegisterForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Регистрация";
            ((System.ComponentModel.ISupportInitialize)(this.picBanner)).EndInit();
            this.panelCenter.ResumeLayout(false);
            this.panelCenter.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
