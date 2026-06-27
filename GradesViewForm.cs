using System;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Windows.Forms;

namespace TeacherJournal
{
    public class GradesViewForm : Form
    {
        private int _tid;
        private PictureBox picBanner; private Label lblTitle;
        private Label lblGroup; private ComboBox cmbGroup;
        private Label lblSubject; private ComboBox cmbSubject;
        private Button btnLoad, btnAdd, btnEdit, btnDelete;
        private Label lblCount; private DataGridView dgv;

        public GradesViewForm(int teacherId) { _tid = teacherId; BuildUI(); Load += (s, e) => LoadGroups(); }

        private int GetComboId(ComboBox cmb, string field)
        {
            if (cmb.SelectedItem == null) return -1;
            if (cmb.SelectedItem is DataRowView drv)
            {
                object val = drv[field];
                if (val != null && val != DBNull.Value)
                    return Convert.ToInt32(val);
            }
            if (cmb.SelectedValue is int v) return v;
            if (int.TryParse(cmb.SelectedValue?.ToString(), out int p)) return p;
            return -1;
        }

        private void LoadGroups()
        {
            try
            {
                using (var c = DatabaseHelper.GetMainConnection())
                {
                    cmbGroup.SelectedIndexChanged -= cmbGroup_Changed;
                    var dt = DatabaseHelper.GetTeacherGroups(c, _tid);
                    cmbGroup.DataSource = dt; cmbGroup.DisplayMember = "GroupName"; cmbGroup.ValueMember = "GroupID";
                    cmbGroup.SelectedIndexChanged += cmbGroup_Changed;
                    if (dt.Rows.Count > 0) LoadSubjects();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void LoadSubjects()
        {
            try
            {
                int gid = GetComboId(cmbGroup, "GroupID");
                if (gid < 0) return;
                using (var c = DatabaseHelper.GetMainConnection())
                {
                    var dt = DatabaseHelper.GetTeacherSubjectsByGroup(c, _tid, gid);
                    cmbSubject.DataSource = dt; cmbSubject.DisplayMember = "SubjectName"; cmbSubject.ValueMember = "SubjectID";
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void cmbGroup_Changed(object sender, EventArgs e) => LoadSubjects();

        private void LoadData()
        {
            try
            {
                int gid = GetComboId(cmbGroup, "GroupID");
                int sid = GetComboId(cmbSubject, "SubjectID");
                if (gid < 0 || sid < 0) { MessageBox.Show("\u0412\u044b\u0431\u0435\u0440\u0438\u0442\u0435 \u0433\u0440\u0443\u043f\u043f\u0443 \u0438 \u0434\u0438\u0441\u0446\u0438\u043f\u043b\u0438\u043d\u0443."); return; }
                using (var c = DatabaseHelper.GetMainConnection())
                {
                    var dt = DatabaseHelper.ExecuteQuery(c,
                        "SELECT gr.GradeID, s.FullName AS StudentName, gr.GradeValue AS GradeVal, gr.GradeDate AS GradeDt, gr.GradeType AS GradeTp, gr.Comment AS GradeCm FROM Grades AS gr INNER JOIN Students AS s ON gr.StudentID = s.StudentID WHERE s.GroupID = ? AND gr.SubjectID = ? AND gr.TeacherID = ? ORDER BY s.FullName, gr.GradeDate",
                        new OleDbParameter("@g", gid), new OleDbParameter("@s", sid), new OleDbParameter("@t", _tid));
                    dgv.DataSource = dt;
                    if (dgv.Columns.Contains("GradeID")) dgv.Columns["GradeID"].Visible = false;
                    SetHeader("StudentName", "\u0421\u0442\u0443\u0434\u0435\u043d\u0442");
                    SetHeader("GradeVal", "\u041e\u0446\u0435\u043d\u043a\u0430");
                    SetHeader("GradeDt", "\u0414\u0430\u0442\u0430");
                    SetHeader("GradeTp", "\u0422\u0438\u043f");
                    SetHeader("GradeCm", "\u041a\u043e\u043c\u043c\u0435\u043d\u0442\u0430\u0440\u0438\u0439");
                    lblCount.Text = $"\u0417\u0430\u043f\u0438\u0441\u0435\u0439: {dt.Rows.Count}";
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void SetHeader(string col, string title)
        {
            if (dgv.Columns.Contains(col)) dgv.Columns[col].HeaderText = title;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            int gid = GetComboId(cmbGroup, "GroupID"); int sid = GetComboId(cmbSubject, "SubjectID");
            if (gid < 0 || sid < 0) { MessageBox.Show("\u0412\u044b\u0431\u0435\u0440\u0438\u0442\u0435 \u0433\u0440\u0443\u043f\u043f\u0443 \u0438 \u0434\u0438\u0441\u0446\u0438\u043f\u043b\u0438\u043d\u0443."); return; }
            new AddGradeForm(_tid, gid, sid).ShowDialog(); LoadData();
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null || !dgv.Columns.Contains("GradeID")) return;
            new EditGradeForm(Convert.ToInt32(dgv.CurrentRow.Cells["GradeID"].Value)).ShowDialog(); LoadData();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null || !dgv.Columns.Contains("GradeID")) return;
            if (MessageBox.Show("\u0423\u0434\u0430\u043b\u0438\u0442\u044c \u043e\u0446\u0435\u043d\u043a\u0443?", "\u041f\u043e\u0434\u0442\u0432\u0435\u0440\u0436\u0434\u0435\u043d\u0438\u0435", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try { using (var c = DatabaseHelper.GetMainConnection()) DatabaseHelper.ExecuteNonQuery(c, "DELETE FROM Grades WHERE GradeID=?", new OleDbParameter("@id", Convert.ToInt32(dgv.CurrentRow.Cells["GradeID"].Value))); LoadData(); }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BuildUI()
        {
            picBanner = new PictureBox(); lblTitle = new Label();
            lblGroup = new Label(); cmbGroup = new ComboBox();
            lblSubject = new Label(); cmbSubject = new ComboBox();
            btnLoad = new Button(); btnAdd = new Button(); btnEdit = new Button(); btnDelete = new Button();
            lblCount = new Label(); dgv = new DataGridView();

            picBanner.Dock = DockStyle.Top; picBanner.Height = 55; picBanner.SizeMode = PictureBoxSizeMode.StretchImage;
            picBanner.BackColor = System.Drawing.Color.FromArgb(25, 35, 55);
            string bp = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "background.png");
            if (File.Exists(bp)) picBanner.Image = System.Drawing.Image.FromFile(bp);
            lblTitle.Text = "\u041e\u0446\u0435\u043d\u043a\u0438"; lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.White; lblTitle.BackColor = System.Drawing.Color.Transparent;
            lblTitle.AutoSize = true; lblTitle.Location = new System.Drawing.Point(20, 12); picBanner.Controls.Add(lblTitle);

            lblGroup.Text = "\u0413\u0440\u0443\u043f\u043f\u0430:"; lblGroup.Font = new System.Drawing.Font("Segoe UI", 10F); lblGroup.AutoSize = true; lblGroup.Location = new System.Drawing.Point(15, 68);
            cmbGroup.Font = new System.Drawing.Font("Segoe UI", 10F); cmbGroup.DropDownStyle = ComboBoxStyle.DropDownList; cmbGroup.Location = new System.Drawing.Point(80, 65); cmbGroup.Size = new System.Drawing.Size(180, 25);
            lblSubject.Text = "\u0414\u0438\u0441\u0446\u0438\u043f\u043b\u0438\u043d\u0430:"; lblSubject.Font = new System.Drawing.Font("Segoe UI", 10F); lblSubject.AutoSize = true; lblSubject.Location = new System.Drawing.Point(280, 68);
            cmbSubject.Font = new System.Drawing.Font("Segoe UI", 10F); cmbSubject.DropDownStyle = ComboBoxStyle.DropDownList; cmbSubject.Location = new System.Drawing.Point(380, 65); cmbSubject.Size = new System.Drawing.Size(220, 25);

            void MakeBtn(Button b, string t, System.Drawing.Color bc, int x) { b.Text = t; b.Font = new System.Drawing.Font("Segoe UI", 9F); b.BackColor = bc; b.ForeColor = System.Drawing.Color.White; b.FlatStyle = FlatStyle.Flat; b.FlatAppearance.BorderSize = 0; b.Size = new System.Drawing.Size(110, 30); b.Location = new System.Drawing.Point(x, 100); b.Cursor = Cursors.Hand; }
            MakeBtn(btnLoad, "\u0417\u0430\u0433\u0440\u0443\u0437\u0438\u0442\u044c", System.Drawing.Color.FromArgb(59, 130, 246), 15); btnLoad.Click += (s, e) => LoadData();
            MakeBtn(btnAdd, "\u0412\u044b\u0441\u0442\u0430\u0432\u0438\u0442\u044c", System.Drawing.Color.FromArgb(16, 185, 129), 135); btnAdd.Click += BtnAdd_Click;
            MakeBtn(btnEdit, "\u0418\u0437\u043c\u0435\u043d\u0438\u0442\u044c", System.Drawing.Color.FromArgb(245, 158, 11), 255); btnEdit.Click += BtnEdit_Click;
            MakeBtn(btnDelete, "\u0423\u0434\u0430\u043b\u0438\u0442\u044c", System.Drawing.Color.FromArgb(239, 68, 68), 375); btnDelete.Click += BtnDelete_Click;
            lblCount.Text = "\u0417\u0430\u043f\u0438\u0441\u0435\u0439: 0"; lblCount.Font = new System.Drawing.Font("Segoe UI", 9F); lblCount.ForeColor = System.Drawing.Color.Gray; lblCount.AutoSize = true; lblCount.Location = new System.Drawing.Point(500, 107);

            dgv.Location = new System.Drawing.Point(15, 140); dgv.Size = new System.Drawing.Size(850, 380);
            dgv.BackgroundColor = System.Drawing.Color.White; dgv.BorderStyle = BorderStyle.None;
            dgv.AllowUserToAddRows = false; dgv.AllowUserToDeleteRows = false; dgv.ReadOnly = true;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.RowHeadersVisible = false; dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(31, 78, 138);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 245, 250);

            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F); AutoScaleMode = AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(243, 245, 249); ClientSize = new System.Drawing.Size(880, 540);
            Controls.AddRange(new Control[] { picBanner, lblGroup, cmbGroup, lblSubject, cmbSubject, btnLoad, btnAdd, btnEdit, btnDelete, lblCount, dgv });
            FormBorderStyle = FormBorderStyle.FixedSingle; MaximizeBox = false; StartPosition = FormStartPosition.CenterParent;
            Text = "\u041e\u0446\u0435\u043d\u043a\u0438"; Name = "GradesViewForm";
        }
    }
}
