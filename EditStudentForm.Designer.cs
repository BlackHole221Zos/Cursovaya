namespace StudyAdmin
{
    partial class EditStudentForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.PictureBox picBanner;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelCenter;
        private System.Windows.Forms.Label lblFN;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblGr;
        private System.Windows.Forms.ComboBox cmbGroup;
        private System.Windows.Forms.Label lblPh;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblEm;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblSt;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Button btnSave;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            picBanner = new PictureBox();
            lblTitle = new Label();
            panelCenter = new Panel();
            lblFN = new Label();
            txtFullName = new TextBox();
            lblGr = new Label();
            cmbGroup = new ComboBox();
            lblPh = new Label();
            txtPhone = new TextBox();
            lblEm = new Label();
            txtEmail = new TextBox();
            lblSt = new Label();
            cmbStatus = new ComboBox();
            btnSave = new Button();
            ((System.ComponentModel.ISupportInitialize)picBanner).BeginInit();
            picBanner.SuspendLayout();
            panelCenter.SuspendLayout();
            SuspendLayout();
            // 
            // picBanner
            // 
            picBanner.BackColor = Color.FromArgb(25, 35, 55);
            picBanner.Controls.Add(lblTitle);
            picBanner.Dock = DockStyle.Top;
            picBanner.Location = new Point(0, 0);
            picBanner.Name = "picBanner";
            picBanner.Size = new Size(440, 55);
            picBanner.SizeMode = PictureBoxSizeMode.StretchImage;
            picBanner.TabIndex = 0;
            picBanner.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(15, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(212, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Добавление студента";
            // 
            // panelCenter
            // 
            panelCenter.BackColor = Color.White;
            panelCenter.Controls.Add(lblFN);
            panelCenter.Controls.Add(txtFullName);
            panelCenter.Controls.Add(lblGr);
            panelCenter.Controls.Add(cmbGroup);
            panelCenter.Controls.Add(lblPh);
            panelCenter.Controls.Add(txtPhone);
            panelCenter.Controls.Add(lblEm);
            panelCenter.Controls.Add(txtEmail);
            panelCenter.Controls.Add(lblSt);
            panelCenter.Controls.Add(cmbStatus);
            panelCenter.Controls.Add(btnSave);
            panelCenter.Location = new Point(30, 75);
            panelCenter.Name = "panelCenter";
            panelCenter.Size = new Size(380, 409);
            panelCenter.TabIndex = 1;
            // 
            // lblFN
            // 
            lblFN.AutoSize = true;
            lblFN.Font = new Font("Segoe UI", 10F);
            lblFN.Location = new Point(20, 15);
            lblFN.Name = "lblFN";
            lblFN.Size = new Size(43, 19);
            lblFN.TabIndex = 0;
            lblFN.Text = "ФИО:";
            // 
            // txtFullName
            // 
            txtFullName.Font = new Font("Segoe UI", 10F);
            txtFullName.Location = new Point(20, 40);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(340, 25);
            txtFullName.TabIndex = 1;
            // 
            // lblGr
            // 
            lblGr.AutoSize = true;
            lblGr.Font = new Font("Segoe UI", 10F);
            lblGr.Location = new Point(20, 78);
            lblGr.Name = "lblGr";
            lblGr.Size = new Size(57, 19);
            lblGr.TabIndex = 2;
            lblGr.Text = "Группа:";
            // 
            // cmbGroup
            // 
            cmbGroup.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGroup.Font = new Font("Segoe UI", 10F);
            cmbGroup.Location = new Point(20, 103);
            cmbGroup.Name = "cmbGroup";
            cmbGroup.Size = new Size(340, 25);
            cmbGroup.TabIndex = 3;
            // 
            // lblPh
            // 
            lblPh.AutoSize = true;
            lblPh.Font = new Font("Segoe UI", 10F);
            lblPh.Location = new Point(20, 141);
            lblPh.Name = "lblPh";
            lblPh.Size = new Size(66, 19);
            lblPh.TabIndex = 4;
            lblPh.Text = "Телефон:";
            // 
            // txtPhone
            // 
            txtPhone.Font = new Font("Segoe UI", 10F);
            txtPhone.Location = new Point(20, 166);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(340, 25);
            txtPhone.TabIndex = 5;
            // 
            // lblEm
            // 
            lblEm.AutoSize = true;
            lblEm.Font = new Font("Segoe UI", 10F);
            lblEm.Location = new Point(20, 204);
            lblEm.Name = "lblEm";
            lblEm.Size = new Size(44, 19);
            lblEm.TabIndex = 6;
            lblEm.Text = "Email:";
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 10F);
            txtEmail.Location = new Point(20, 229);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(340, 25);
            txtEmail.TabIndex = 7;
            // 
            // lblSt
            // 
            lblSt.AutoSize = true;
            lblSt.Font = new Font("Segoe UI", 10F);
            lblSt.Location = new Point(20, 267);
            lblSt.Name = "lblSt";
            lblSt.Size = new Size(53, 19);
            lblSt.TabIndex = 8;
            lblSt.Text = "Статус:";
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Font = new Font("Segoe UI", 10F);
            cmbStatus.Location = new Point(20, 292);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(200, 25);
            cmbStatus.TabIndex = 9;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(59, 130, 246);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(20, 330);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(340, 38);
            btnSave.TabIndex = 10;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // EditStudentForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 245, 249);
            ClientSize = new Size(440, 515);
            Controls.Add(picBanner);
            Controls.Add(panelCenter);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "EditStudentForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Добавление студента";
            Load += EditStudentForm_Load;
            ((System.ComponentModel.ISupportInitialize)picBanner).EndInit();
            picBanner.ResumeLayout(false);
            picBanner.PerformLayout();
            panelCenter.ResumeLayout(false);
            panelCenter.PerformLayout();
            ResumeLayout(false);
        }
    }
}
