namespace TeacherJournal
{
    partial class MarkAttendanceForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.PictureBox picBanner;
        private System.Windows.Forms.Label lblBTitle;
        private System.Windows.Forms.Panel pc;
        private System.Windows.Forms.Label l1;
        private System.Windows.Forms.ComboBox cmbStudent;
        private System.Windows.Forms.Label l2;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.CheckBox chkPresent;
        private System.Windows.Forms.Label l3;
        private System.Windows.Forms.TextBox txtReason;
        private System.Windows.Forms.Button btnSave;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.picBanner = new System.Windows.Forms.PictureBox();
            this.lblBTitle = new System.Windows.Forms.Label();
            this.pc = new System.Windows.Forms.Panel();
            this.l1 = new System.Windows.Forms.Label();
            this.cmbStudent = new System.Windows.Forms.ComboBox();
            this.l2 = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.chkPresent = new System.Windows.Forms.CheckBox();
            this.l3 = new System.Windows.Forms.Label();
            this.txtReason = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picBanner)).BeginInit();
            this.pc.SuspendLayout();
            this.SuspendLayout();
            //
            // picBanner
            //
            this.picBanner.BackColor = System.Drawing.Color.FromArgb(25, 35, 55);
            this.picBanner.Dock = System.Windows.Forms.DockStyle.Top;
            this.picBanner.Location = new System.Drawing.Point(0, 0);
            this.picBanner.Name = "picBanner";
            this.picBanner.Size = new System.Drawing.Size(440, 55);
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
            this.lblBTitle.Text = "Отметка посещаемости";
            //
            // pc
            //
            this.pc.BackColor = System.Drawing.Color.White;
            this.pc.Location = new System.Drawing.Point(30, 75);
            this.pc.Name = "pc";
            this.pc.Size = new System.Drawing.Size(380, 280);
            this.pc.Controls.Add(this.l1); this.pc.Controls.Add(this.cmbStudent);
            this.pc.Controls.Add(this.l2); this.pc.Controls.Add(this.dtpDate);
            this.pc.Controls.Add(this.chkPresent);
            this.pc.Controls.Add(this.l3); this.pc.Controls.Add(this.txtReason);
            this.pc.Controls.Add(this.btnSave);
            //
            this.l1.AutoSize = true; this.l1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.l1.Location = new System.Drawing.Point(20, 15); this.l1.Text = "Студент:";
            this.cmbStudent.Font = new System.Drawing.Font("Segoe UI", 10F); this.cmbStudent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStudent.Location = new System.Drawing.Point(20, 40); this.cmbStudent.Size = new System.Drawing.Size(340, 25);
            //
            this.l2.AutoSize = true; this.l2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.l2.Location = new System.Drawing.Point(20, 80); this.l2.Text = "Дата:";
            this.dtpDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpDate.Location = new System.Drawing.Point(20, 105); this.dtpDate.Size = new System.Drawing.Size(200, 25);
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            //
            this.chkPresent.AutoSize = true; this.chkPresent.Checked = true;
            this.chkPresent.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkPresent.Location = new System.Drawing.Point(20, 145); this.chkPresent.Text = "Присутствовал";
            //
            this.l3.AutoSize = true; this.l3.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.l3.Location = new System.Drawing.Point(20, 180); this.l3.Text = "Причина:";
            this.txtReason.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtReason.Location = new System.Drawing.Point(20, 205); this.txtReason.Size = new System.Drawing.Size(340, 25);
            //
            // btnSave
            //
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(20, 245);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(340, 38);
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // MarkAttendanceForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(243, 245, 249);
            this.ClientSize = new System.Drawing.Size(440, 390);
            this.Controls.Add(this.picBanner);
            this.Controls.Add(this.pc);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MarkAttendanceForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Отметка посещаемости";
            this.Load += new System.EventHandler(this.MarkAttendanceForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picBanner)).EndInit();
            this.pc.ResumeLayout(false);
            this.pc.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
