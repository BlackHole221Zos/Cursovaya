using System.Drawing;
namespace StudyAdmin
{
    public class SubjectsForm : CrudListForm
    {
        public SubjectsForm() : base("Дисциплины", "SubjectsList", "Subjects", "SubjectID",
            new[]{"SubjectName","Hours","ControlType"}, new[]{"Название","Часы","Тип контроля"},
            Color.FromArgb(160,82,45)) { }
    }
}
