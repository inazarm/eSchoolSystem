namespace eSchoolSystem.Areas.Admin.Models
{
    public class MenuPermissionModel
    {
        public int MenuId { get; set; }

        public string MenuName { get; set; }

        public bool CanView { get; set; }

        public bool CanInsert { get; set; }

        public bool CanUpdate { get; set; }

        public bool CanDelete { get; set; }

        public bool IsAssigned { get; set; }
    }
}
