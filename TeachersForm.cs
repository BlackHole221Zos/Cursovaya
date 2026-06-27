using System.Drawing;
namespace StudyAdmin
{
    public class TeachersForm : CrudListForm
    {
        public TeachersForm() : base("Преподаватели", "TeachersList", "Teachers", "TeacherID",
            new[]{"UserID","FullName","Department","Phone","Email"}, new[]{"UserID (из AuthDB)","ФИО","Кафедра","Телефон","Email"},
            Color.FromArgb(100,80,160)) { }
    }
}
