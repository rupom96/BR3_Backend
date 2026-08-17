using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.VMModel
{
    public class AccAnalysisMod_VM
    {
        public long? AnalysisGroupId { get; set; }
        public long? AccountsId { get; set; }
        public string? DefaultGroup { get; set; }
        public bool? Checked { get; set; }
        public long? CompanyId { get; set; }
        public long? LocationId { get; set; }
        public long? EntryBy { get; set; }
        public DateTime? DateOfEntry { get; set; }

    }
}
