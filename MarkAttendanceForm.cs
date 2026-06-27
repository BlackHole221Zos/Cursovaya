using System;using System.Data;using System.Data.OleDb;using System.Windows.Forms;
namespace TeacherJournal
{
    public partial class MarkAttendanceForm : Form
    {
        private int _tid,_gid,_sid;
        public MarkAttendanceForm(int t,int g,int s){_tid=t;_gid=g;_sid=s;InitializeComponent();}
        private void MarkAttendanceForm_Load(object sender,EventArgs e)
        {
            try{using(var c=DatabaseHelper.GetMainConnection()){var dt=DatabaseHelper.ExecuteQuery(c,"SELECT StudentID,FullName FROM Students WHERE GroupID=? ORDER BY FullName",new OleDbParameter("@g",_gid));cmbStudent.DataSource=dt;cmbStudent.DisplayMember="FullName";cmbStudent.ValueMember="StudentID";}}catch(Exception ex){MessageBox.Show(ex.Message);}
            dtpDate.Value=DateTime.Today;
        }
        private void btnSave_Click(object sender,EventArgs e)
        {
            if(cmbStudent.SelectedValue==null){MessageBox.Show("Выберите студента.");return;}
            try{using(var c=DatabaseHelper.GetMainConnection()){DatabaseHelper.ExecuteNonQuery(c,"INSERT INTO Attendance (StudentID,SubjectID,TeacherID,LessonDate,IsPresent,Reason) VALUES (?,?,?,?,?,?)",
                new OleDbParameter("@s",Convert.ToInt32(cmbStudent.SelectedValue)),new OleDbParameter("@sub",_sid),new OleDbParameter("@t",_tid),
                new OleDbParameter("@d",dtpDate.Value.Date),new OleDbParameter("@p",chkPresent.Checked),
                new OleDbParameter("@r",string.IsNullOrEmpty(txtReason.Text.Trim())?(object)DBNull.Value:txtReason.Text.Trim()));
            MessageBox.Show("Посещаемость отмечена.","Готово",MessageBoxButtons.OK,MessageBoxIcon.Information);Close();}}catch(Exception ex){MessageBox.Show(ex.Message);}
        }
    }
}
