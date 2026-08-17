using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.VMModel
{
	public class SecurityUserDetailLocation_VM
	{
		public long SecurityUserDetailLocationId { get; set; }
		public long SecurityUserId { get; set; }
		public long LocationId { get; set; }
		public long CompanyId { get; set; }
		public DateTime DateOfEntry { get; set; }
		public string? Phone { get; set; }
		public string? Phone2 { get; set; }

	}
}
