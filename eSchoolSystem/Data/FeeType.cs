using System;
using System.ComponentModel.DataAnnotations;

namespace eSchoolSystem.Data
{
	public class FeeType
	{
		[Key]
		public int iFeeTypeId { get; set; }
		public string? TypeName { get; set; }
		public string? TypeDesc { get; set; }
		public bool FeeTypeStatus { get; set; }
		public DateTime CreateOn { get; set; }
		public DateTime? ModifiedOn { get; set; }
		public int CreateBy { get; set; }
		public int? ModifiedBy { get; set; }
	}
}
