using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
namespace StudyAdmin
{
    public class CrudListForm : Form
    {
        protected DataGridView dgv; protected Button btnAdd, btnEdit, btnDelete, btnRefresh; protected Label lblCount;
        protected string _queryName, _table, _idField;
        protected string[] _fields, _labels;

        public CrudListForm(string title, string queryName, string table, string idField,
            string[] fields, string[] labels, Color _unused)
        {
            _queryName = queryName; _table = table; _idField = idField;
            _fields = fields; _labels = labels;
            BuildUI(title);
            Load += (s, e) => LoadData();
        }

        protected void LoadData()
        {
            try
            {
                using (var c = DatabaseHelper.GetMainConnection())
                { dgv.DataSource = DatabaseHelper.ExecuteQueryByName(c, _queryName); lblCount.Text = $"Всего: {dgv.Rows.Count}"; }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BuildUI(string title)
        {
            dgv = new DataGridView(); btnAdd = new Button(); btnEdit = new Button(); btnDelete = new Button(); btnRefresh = new Button();
            lblCount = new Label();

            // Баннер
            var picBanner = new PictureBox();
            picBanner.Dock = DockStyle.Top; picBanner.Height = 60;
            picBanner.SizeMode = PictureBoxSizeMode.StretchImage;
            picBanner.BackColor = Color.FromArgb(25, 35, 55);
            string bp = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "background.png");
            if (File.Exists(bp)) picBanner.Image = Image.FromFile(bp);
            var lblTitle = new Label();
            lblTitle.Text = title; lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White; lblTitle.BackColor = Color.Transparent;
            lblTitle.AutoSize = true; lblTitle.Location = new Point(20, 14);
            picBanner.Controls.Add(lblTitle);

            // Кнопки
            void Btn(Button b, string t, Color bc, int x)
            { b.Text=t; b.Font=new Font("Segoe UI",9F); b.BackColor=bc; b.ForeColor=Color.White;
              b.FlatStyle=FlatStyle.Flat; b.FlatAppearance.BorderSize=0; b.Size=new Size(100,30);
              b.Location=new Point(x,72); b.Cursor=Cursors.Hand; }
            Btn(btnAdd,"Добавить",Color.FromArgb(46,139,87),15);
            Btn(btnEdit,"Изменить",Color.FromArgb(200,120,30),125);
            Btn(btnDelete,"Удалить",Color.FromArgb(180,60,60),235);
            Btn(btnRefresh,"Обновить",Color.FromArgb(100,100,100),345);
            lblCount.Text="Всего: 0"; lblCount.Font=new Font("Segoe UI",9F); lblCount.ForeColor=Color.Gray;
            lblCount.AutoSize=true; lblCount.Location=new Point(460,79);

            btnAdd.Click += (s,e) => { var f = new EditEntityForm(_table, _idField, 0, _fields, _labels); if (f.ShowDialog()==DialogResult.OK) LoadData(); };
            btnEdit.Click += (s,e) => { if (dgv.CurrentRow==null) return;
                int id = Convert.ToInt32(dgv.CurrentRow.Cells[_idField].Value);
                var f = new EditEntityForm(_table, _idField, id, _fields, _labels); if (f.ShowDialog()==DialogResult.OK) LoadData(); };
            btnDelete.Click += (s,e) => { if (dgv.CurrentRow==null) return;
                int id = Convert.ToInt32(dgv.CurrentRow.Cells[_idField].Value);
                if (MessageBox.Show("Удалить запись?","Подтверждение",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes) return;
                try { using (var c = DatabaseHelper.GetMainConnection()) DatabaseHelper.ExecuteNonQuery(c, $"DELETE FROM [{_table}] WHERE [{_idField}]=?", new OleDbParameter("@id",id)); LoadData(); }
                catch (Exception ex) { MessageBox.Show(ex.Message); } };
            btnRefresh.Click += (s,e) => LoadData();

            // Таблица
            dgv.Location=new Point(15,112); dgv.Size=new Size(650,370);
            dgv.BackgroundColor=Color.White; dgv.BorderStyle=BorderStyle.None;
            dgv.AllowUserToAddRows=false; dgv.AllowUserToDeleteRows=false; dgv.ReadOnly=true;
            dgv.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill; dgv.SelectionMode=DataGridViewSelectionMode.FullRowSelect;
            dgv.RowHeadersVisible=false; dgv.EnableHeadersVisualStyles=false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor=Color.FromArgb(31,78,138);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor=Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font=new Font("Segoe UI",10F,FontStyle.Bold);
            dgv.AlternatingRowsDefaultCellStyle.BackColor=Color.FromArgb(240,245,250);

            AutoScaleDimensions=new SizeF(7F,15F); AutoScaleMode=AutoScaleMode.Font;
            BackColor=Color.FromArgb(243,245,249); ClientSize=new Size(680,500);
            Controls.AddRange(new Control[]{picBanner,btnAdd,btnEdit,btnDelete,btnRefresh,lblCount,dgv});
            FormBorderStyle=FormBorderStyle.FixedSingle; MaximizeBox=false; StartPosition=FormStartPosition.CenterParent;
            Text=title; Name="CrudListForm";
        }
    }
}
