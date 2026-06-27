namespace TeacherJournal
{
    partial class EditGradeForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.PictureBox picBanner;
        private System.Windows.Forms.Label lblBTitle;
        private System.Windows.Forms.Panel pc;
        private System.Windows.Forms.Label l1;
        private System.Windows.Forms.ComboBox cmbGradeValue;
        private System.Windows.Forms.Label l2;
        private System.Windows.Forms.ComboBox cmbGradeType;
        private System.Windows.Forms.Label l3;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label l4;
        private System.Windows.Forms.TextBox txtComment;
        private System.Windows.Forms.Button btnSave;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            picBanner = new PictureBox();
            lblBTitle = new Label();
            pc = new Panel();
            l1 = new Label();
            cmbGradeValue = new ComboBox();
            l2 = new Label();
            cmbGradeType = new ComboBox();
            l3 = new Label();
            dtpDate = new DateTimePicker();
            l4 = new Label();
            txtComment = new TextBox();
            btnSave = new Button();
            ((System.ComponentModel.ISupportInitialize)picBanner).BeginInit();
            picBanner.SuspendLayout();
            pc.SuspendLayout();
            SuspendLayout();
            // 
            // picBanner
            // 
            picBanner.BackColor = Color.FromArgb(25, 35, 55);
            picBanner.Controls.Add(lblBTitle);
            picBanner.Dock = DockStyle.Top;
            picBanner.Location = new Point(0, 0);
            picBanner.Name = "picBanner";
            picBanner.Size = new Size(400, 55);
            picBanner.SizeMode = PictureBoxSizeMode.StretchImage;
            picBanner.TabIndex = 0;
            picBanner.TabStop = false;
            // 
            // lblBTitle
            // 
            lblBTitle.AutoSize = true;
            lblBTitle.BackColor = Color.Transparent;
            lblBTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblBTitle.ForeColor = Color.White;
            lblBTitle.Location = new Point(15, 12);
            lblBTitle.Name = "lblBTitle";
            lblBTitle.Size = new Size(240, 25);
            lblBTitle.TabIndex = 0;
            lblBTitle.Text = "Редактирование оценки";
            // 
            // pc
            // 
            pc.BackColor = Color.White;
            pc.Controls.Add(l1);
            pc.Controls.Add(cmbGradeValue);
            pc.Controls.Add(l2);
            pc.Controls.Add(cmbGradeType);
            pc.Controls.Add(l3);
            pc.Controls.Add(dtpDate);
            pc.Controls.Add(l4);
            pc.Controls.Add(txtComment);
            pc.Controls.Add(btnSave);
            pc.Location = new Point(30, 75);
            pc.Name = "pc";
            pc.Size = new Size(340, 340);
            pc.TabIndex = 1;
            // 
            // l1
            // 
            l1.AutoSize = true;
            l1.Font = new Font("Segoe UI", 10F);
            l1.Location = new Point(20, 15);
            l1.Name = "l1";
            l1.Size = new Size(60, 19);
            l1.TabIndex = 0;
            l1.Text = "Оценка:";
            // 
            // cmbGradeValue
            // 
            cmbGradeValue.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGradeValue.Font = new Font("Segoe UI", 10F);
            cmbGradeValue.Location = new Point(20, 40);
            cmbGradeValue.Name = "cmbGradeValue";
            cmbGradeValue.Size = new Size(100, 25);
            cmbGradeValue.TabIndex = 1;
            // 
            // l2
            // 
            l2.AutoSize = true;
            l2.Font = new Font("Segoe UI", 10F);
            l2.Location = new Point(20, 78);
            l2.Name = "l2";
            l2.Size = new Size(35, 19);
            l2.TabIndex = 2;
            l2.Text = "Тип:";
            // 
            // cmbGradeType
            // 
            cmbGradeType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGradeType.Font = new Font("Segoe UI", 10F);
            cmbGradeType.Location = new Point(20, 103);
            cmbGradeType.Name = "cmbGradeType";
            cmbGradeType.Size = new Size(200, 25);
            cmbGradeType.TabIndex = 3;
            // 
            // l3
            // 
            l3.AutoSize = true;
            l3.Font = new Font("Segoe UI", 10F);
            l3.Location = new Point(20, 141);
            l3.Name = "l3";
            l3.Size = new Size(42, 19);
            l3.TabIndex = 4;
            l3.Text = "Дата:";
            // 
            // dtpDate
            // 
            dtpDate.Font = new Font("Segoe UI", 10F);
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(20, 166);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(200, 25);
            dtpDate.TabIndex = 5;
            // 
            // l4
            // 
            l4.AutoSize = true;
            l4.Font = new Font("Segoe UI", 10F);
            l4.Location = new Point(20, 204);
            l4.Name = "l4";
            l4.Size = new Size(100, 19);
            l4.TabIndex = 6;
            l4.Text = "Комментарий:";
            // 
            // txtComment
            // 
            txtComment.Font = new Font("Segoe UI", 10F);
            txtComment.Location = new Point(20, 229);
            txtComment.Name = "txtComment";
            txtComment.Size = new Size(300, 25);
            txtComment.TabIndex = 7;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(245, 158, 11);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(20, 270);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(300, 38);
            btnSave.TabIndex = 8;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // EditGradeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 245, 249);
            ClientSize = new Size(400, 457);
            Controls.Add(picBanner);
            Controls.Add(pc);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "EditGradeForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Редактирование оценки";
            Load += EditGradeForm_Load;
            ((System.ComponentModel.ISupportInitialize)picBanner).EndInit();
            picBanner.ResumeLayout(false);
            picBanner.PerformLayout();
            pc.ResumeLayout(false);
            pc.PerformLayout();
            ResumeLayout(false);
        }
    }
}
