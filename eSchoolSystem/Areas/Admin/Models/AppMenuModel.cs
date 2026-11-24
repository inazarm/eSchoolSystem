using eSchoolSystem.Data;
using System.Collections.Generic;

namespace eSchoolSystem.Areas.Admin.Models
{
    public class AppMenuModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Controller { get; set; }
        public string Action { get; set; }
        public string Area { get; set; }
        public string Icon { get; set; }
        public int? ParentId { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }

        public List<AppMenuModel> Children { get; set; } = new();
    }
}

