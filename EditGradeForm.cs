using System;using System.Data;using System.Data.OleDb;using System.Windows.Forms;
namespace TeacherJournal
{
    public partial class EditGradeForm : Form
    {
        private int _gradeId;
        public EditGradeForm(int gradeId){_gradeId=gradeId;InitializeComponent();}
        private void EditGradeForm_Load(object sender,EventArgs e)
        {
            cmbGradeType.Items.AddRange(new[]{"Текущая","Контрольная","Экзамен","Зачёт"});
            cmbGradeValue.Items.AddRange(new[]{"2","3","4","5"});
            try{using(var c=DatabaseHelper.GetMainConnection()){
                var dt=DatabaseHelper.ExecuteQuery(c,"SELECT GradeValue,GradeDate,GradeType,Comment FROM Grades WHERE GradeID=?",new OleDbParameter("@id",_gradeId));
                if(dt.Rows.Count>0){var r=dt.Rows[0];
                    cmbGradeValue.SelectedItem=r["GradeValue"].ToString();
                    if(r["GradeDate"]!=DBNull.Value) dtpDate.Value=Convert.ToDateTime(r["GradeDate"]);
                    cmbGradeType.SelectedItem=r["GradeType"].ToString();
                    txtComment.Text=r["Comment"].ToString();}}}
            catch(Exception ex){MessageBox.Show(ex.Message);}
        }
        private void btnSave_Click(object sender,EventArgs e)
        {
            try{using(var c=DatabaseHelper.GetMainConnection()){DatabaseHelper.ExecuteNonQuery(c,
                "UPDATE Grades SET GradeValue=?,GradeDate=?,GradeType=?,Comment=? WHERE GradeID=?",
                new OleDbParameter("@v",Convert.ToInt32(cmbGradeValue.SelectedItem)),
                new OleDbParameter("@d",dtpDate.Value.Date),
                new OleDbParameter("@t",cmbGradeType.SelectedItem!.ToString()!),
                new OleDbParameter("@c",string.IsNullOrEmpty(txtComment.Text.Trim())?(object)DBNull.Value:txtComment.Text.Trim()),
                new OleDbParameter("@id",_gradeId));
            MessageBox.Show("Оценка обновлена.","Готово",MessageBoxButtons.OK,MessageBoxIcon.Information);Close();}}
            catch(Exception ex){MessageBox.Show(ex.Message);}
        }
    }
}
