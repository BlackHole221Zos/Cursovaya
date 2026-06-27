using System;using System.Data;using System.Data.OleDb;using System.Windows.Forms;
namespace TeacherJournal
{
    public partial class AddGradeForm : Form
    {
        private int _tid,_gid,_sid;
        public AddGradeForm(int t,int g,int s){_tid=t;_gid=g;_sid=s;InitializeComponent();}
        private void AddGradeForm_Load(object sender,EventArgs e)
        {
            try{using(var c=DatabaseHelper.GetMainConnection()){var dt=DatabaseHelper.ExecuteQuery(c,"SELECT StudentID,FullName FROM Students WHERE GroupID=? ORDER BY FullName",new OleDbParameter("@g",_gid));cmbStudent.DataSource=dt;cmbStudent.DisplayMember="FullName";cmbStudent.ValueMember="StudentID";}}catch(Exception ex){MessageBox.Show(ex.Message);}
            cmbGradeType.Items.AddRange(new[]{"Текущая","Контрольная","Экзамен","Зачёт"});cmbGradeType.SelectedIndex=0;
            cmbGradeValue.Items.AddRange(new[]{"2","3","4","5"});cmbGradeValue.SelectedIndex=0;dtpDate.Value=DateTime.Today;
        }
        private void btnSave_Click(object sender,EventArgs e)
        {
            if(cmbStudent.SelectedValue==null){MessageBox.Show("Выберите студента.");return;}
            try{using(var c=DatabaseHelper.GetMainConnection()){DatabaseHelper.ExecuteNonQuery(c,"INSERT INTO Grades (StudentID,SubjectID,TeacherID,GradeValue,GradeDate,GradeType,Comment) VALUES (?,?,?,?,?,?,?)",
                new OleDbParameter("@s",Convert.ToInt32(cmbStudent.SelectedValue)),new OleDbParameter("@sub",_sid),new OleDbParameter("@t",_tid),
                new OleDbParameter("@v",Convert.ToInt32(cmbGradeValue.SelectedItem)),new OleDbParameter("@d",dtpDate.Value.Date),
                new OleDbParameter("@tp",cmbGradeType.SelectedItem!.ToString()!),
                new OleDbParameter("@c",string.IsNullOrEmpty(txtComment.Text.Trim())?(object)DBNull.Value:txtComment.Text.Trim()));
            MessageBox.Show("Оценка выставлена.","Готово",MessageBoxButtons.OK,MessageBoxIcon.Information);Close();}}catch(Exception ex){MessageBox.Show(ex.Message);}
        }
    }
}
