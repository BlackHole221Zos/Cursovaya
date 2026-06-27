using System.Drawing;
namespace StudyAdmin
{
    public class GroupsForm : CrudListForm
    {
        public GroupsForm() : base("Учебные группы", "GroupsList", "Groups", "GroupID",
            new[]{"GroupName","Course","Speciality"}, new[]{"Название группы","Курс","Специальность"},
            Color.FromArgb(46,139,87)) { }
    }
}
