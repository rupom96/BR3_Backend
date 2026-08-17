using Dapper.Contrib.Extensions;

namespace DAL.Models
{
    [Table("Area")]
    public class Area
    {

        public long AreaId { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public long DistrictId { get; set; }
        public long Incharge { get; set; }
        public DateTime DateOfEntry { get; set; }
        public long EnteredBy { get; set; }
        public long CompanyId { get; set; }


    }
}
