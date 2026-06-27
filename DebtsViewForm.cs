using System;
using System.Data.OleDb;
using System.IO;
using System.Windows.Forms;

namespace TeacherJournal
{
    public class DebtsViewForm : Form
    {
        private int _tid;
        private PictureBox picBanner; private Label lblTitle;
        private Button btnLoad; private Label lblCount; private DataGridView dgv;

        public DebtsViewForm(int teacherId) { _tid = teacherId; BuildUI(); Load += (s, e) => LoadData(); }

        private void LoadData()
        { try { using (var c = DatabaseHelper.GetMainConnection()) { var dt = DatabaseHelper.ExecuteQueryByName(c, "DebtsByTeacher", new OleDbParameter("@TeacherID", _tid));
            dgv.DataSource = dt; lblCount.Text = $"Задолженностей: {dt.Rows.Count}"; }
          } catch (Exception ex) { MessageBox.Show(ex.Message); } }

        private void BuildUI()
        {
            picBanner = new PictureBox(); lblTitle = new Label(); btnLoad = new Button(); lblCount = new Label(); dgv = new DataGridView();
            picBanner.Dock = DockStyle.Top; picBanner.Height = 55; picBanner.SizeMode = PictureBoxSizeMode.StretchImage;
            picBanner.BackColor = System.Drawing.Color.FromArgb(25,35,55);
            string bp = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "background.png");
            if (File.Exists(bp)) picBanner.Image = System.Drawing.Image.FromFile(bp);
            lblTitle.Text = "Задолженности"; lblTitle.Font = new System.Drawing.Font("Segoe UI",16F,System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.White; lblTitle.BackColor = System.Drawing.Color.Transparent;
            lblTitle.AutoSize = true; lblTitle.Location = new System.Drawing.Point(20,12); picBanner.Controls.Add(lblTitle);

            btnLoad.Text="Обновить"; btnLoad.Font=new System.Drawing.Font("Segoe UI",9F); btnLoad.BackColor=System.Drawing.Color.FromArgb(239,68,68);
            btnLoad.ForeColor=System.Drawing.Color.White; btnLoad.FlatStyle=FlatStyle.Flat; btnLoad.FlatAppearance.BorderSize=0;
            btnLoad.Size=new System.Drawing.Size(110,30); btnLoad.Location=new System.Drawing.Point(15,68); btnLoad.Cursor=Cursors.Hand; btnLoad.Click+=(s,e)=>LoadData();
            lblCount.Text="Задолженностей: 0"; lblCount.Font=new System.Drawing.Font("Segoe UI",9F); lblCount.ForeColor=System.Drawing.Color.Gray; lblCount.AutoSize=true; lblCount.Location=new System.Drawing.Point(140,75);

            dgv.Location=new System.Drawing.Point(15,110); dgv.Size=new System.Drawing.Size(750,380);
            dgv.BackgroundColor=System.Drawing.Color.White; dgv.BorderStyle=BorderStyle.None; dgv.AllowUserToAddRows=false; dgv.AllowUserToDeleteRows=false; dgv.ReadOnly=true;
            dgv.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill; dgv.SelectionMode=DataGridViewSelectionMode.FullRowSelect; dgv.RowHeadersVisible=false; dgv.EnableHeadersVisualStyles=false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor=System.Drawing.Color.FromArgb(239,68,68); dgv.ColumnHeadersDefaultCellStyle.ForeColor=System.Drawing.Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font=new System.Drawing.Font("Segoe UI",10F,System.Drawing.FontStyle.Bold);
            dgv.AlternatingRowsDefaultCellStyle.BackColor=System.Drawing.Color.FromArgb(255,245,245);

            AutoScaleDimensions=new System.Drawing.SizeF(7F,15F); AutoScaleMode=AutoScaleMode.Font;
            BackColor=System.Drawing.Color.FromArgb(243,245,249); ClientSize=new System.Drawing.Size(780,510);
            Controls.AddRange(new Control[]{picBanner,btnLoad,lblCount,dgv});
            FormBorderStyle=FormBorderStyle.FixedSingle; MaximizeBox=false; StartPosition=FormStartPosition.CenterParent;
            Text="Задолженности"; Name="DebtsViewForm";
        }
    }
}
