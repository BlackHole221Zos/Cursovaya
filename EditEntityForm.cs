using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;
namespace StudyAdmin
{
    // Универсальная форма добавления/редактирования для простых сущностей
    public partial class EditEntityForm : Form
    {
        private string _table; private string _idField; private int _id;
        private string[] _fields; private string[] _labels;
        private TextBox[] _textBoxes;

        // table = "Groups", idField = "GroupID", fields = {"GroupName","Course","Speciality"}, labels = {"Название","Курс","Специальность"}
        public EditEntityForm(string table, string idField, int id, string[] fields, string[] labels)
        {
            _table = table; _idField = idField; _id = id; _fields = fields; _labels = labels;
            InitializeComponent();
            Text = _id == 0 ? "Добавление" : "Редактирование";
        }

        private void EditEntityForm_Load(object sender, EventArgs e)
        {
            if (_id > 0) // Загружаем данные для редактирования
            {
                try
                {
                    using (var c = DatabaseHelper.GetMainConnection())
                    {
                        var dt = DatabaseHelper.ExecuteQuery(c, $"SELECT * FROM [{_table}] WHERE [{_idField}]=?", new OleDbParameter("@id", _id));
                        if (dt.Rows.Count > 0)
                            for (int i = 0; i < _fields.Length; i++)
                                _textBoxes[i].Text = dt.Rows[0][_fields[i]].ToString();
                    }
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_textBoxes[0].Text.Trim())) { MessageBox.Show("Заполните первое поле."); return; }
            try
            {
                using (var c = DatabaseHelper.GetMainConnection())
                {
                    if (_id == 0) // INSERT
                    {
                        string cols = string.Join(",", Array.ConvertAll(_fields, f => $"[{f}]"));
                        string pars = string.Join(",", Array.ConvertAll(_fields, f => "?"));
                        var cmd = $"INSERT INTO [{_table}] ({cols}) VALUES ({pars})";
                        var ps = new OleDbParameter[_fields.Length];
                        for (int i = 0; i < _fields.Length; i++) ps[i] = new OleDbParameter($"@{i}", _textBoxes[i].Text.Trim());
                        DatabaseHelper.ExecuteNonQuery(c, cmd, ps);
                    }
                    else // UPDATE
                    {
                        string sets = string.Join(",", Array.ConvertAll(_fields, f => $"[{f}]=?"));
                        var cmd = $"UPDATE [{_table}] SET {sets} WHERE [{_idField}]=?";
                        var ps = new OleDbParameter[_fields.Length + 1];
                        for (int i = 0; i < _fields.Length; i++) ps[i] = new OleDbParameter($"@{i}", _textBoxes[i].Text.Trim());
                        ps[_fields.Length] = new OleDbParameter("@id", _id);
                        DatabaseHelper.ExecuteNonQuery(c, cmd, ps);
                    }
                    DialogResult = DialogResult.OK; Close();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void InitializeComponent()
        {
            var panelTop = new Panel(); var lblTitle = new Label(); var panelCenter = new Panel();
            panelTop.BackColor = System.Drawing.Color.FromArgb(37,99,163); panelTop.Dock = DockStyle.Top; panelTop.Height = 50;
            lblTitle.Text = _id == 0 ? "Добавление" : "Редактирование";
            lblTitle.Font = new System.Drawing.Font("Segoe UI",13F,System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.White; lblTitle.AutoSize = true; lblTitle.Location = new System.Drawing.Point(15,12);
            panelTop.Controls.Add(lblTitle);

            panelCenter.BackColor = System.Drawing.Color.White;
            panelCenter.Location = new System.Drawing.Point(30, 70);
            _textBoxes = new TextBox[_fields.Length];
            int y = 15, x = 20, w = 340;
            for (int i = 0; i < _fields.Length; i++)
            {
                var lbl = new Label(); lbl.Text = _labels[i] + ":"; lbl.Font = new System.Drawing.Font("Segoe UI",10F);
                lbl.Location = new System.Drawing.Point(x, y); lbl.AutoSize = true; y += 25;
                _textBoxes[i] = new TextBox(); _textBoxes[i].Font = new System.Drawing.Font("Segoe UI",10F);
                _textBoxes[i].Location = new System.Drawing.Point(x, y); _textBoxes[i].Size = new System.Drawing.Size(w, 28); y += 38;
                panelCenter.Controls.Add(lbl); panelCenter.Controls.Add(_textBoxes[i]);
            }
            y += 5;
            var btnSave = new Button();
            btnSave.Text = "Сохранить"; btnSave.Font = new System.Drawing.Font("Segoe UI",11F,System.Drawing.FontStyle.Bold);
            btnSave.BackColor = System.Drawing.Color.FromArgb(46,139,87); btnSave.ForeColor = System.Drawing.Color.White;
            btnSave.FlatStyle = FlatStyle.Flat; btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Location = new System.Drawing.Point(x, y); btnSave.Size = new System.Drawing.Size(w, 38); btnSave.Cursor = Cursors.Hand;
            btnSave.Click += btnSave_Click;
            panelCenter.Controls.Add(btnSave);
            y += 50;
            panelCenter.Size = new System.Drawing.Size(380, y);

            AutoScaleDimensions = new System.Drawing.SizeF(7F,15F); AutoScaleMode = AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(235,240,245); ClientSize = new System.Drawing.Size(440, y + 90);
            Controls.Add(panelTop); Controls.Add(panelCenter);
            FormBorderStyle = FormBorderStyle.FixedSingle; MaximizeBox = false; StartPosition = FormStartPosition.CenterParent;
            Name = "EditEntityForm"; Load += EditEntityForm_Load;
        }
    }
}
