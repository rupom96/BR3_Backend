using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.VMModel
{
    public class V_AnalysisGroupByAccIdMoreInfo_VM
    {
        public long? AnalysisGroupId { get; set; }
        public long? AnalysisHeadId { get; set; }
        public string? InputName { get; set; }
        public string? OptionName { get; set; }
        public long? AccountsId { get; set; }
        public long? CompanyId { get; set; }
        public long? LocationId { get; set; }
    }
}
