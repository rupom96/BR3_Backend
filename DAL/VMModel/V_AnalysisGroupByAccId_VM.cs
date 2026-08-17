using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.VMModel
{
    public class V_AnalysisGroupByAccId_VM
    {
        public long? AnalysisGroupId { get; set; }
        public string? Name { get; set; }
        public long? AccountsId { get; set; }
        public long? CompanyId { get; set; }
        public long? LocationId { get; set; }

    }
}
