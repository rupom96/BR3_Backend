using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class AccountsAnalysisStakeholders
    {
        public long? AccountsAnalysisStakeHoldersId { get; set; }
        public long? AccountsId { get; set; }
        public string? DefaultGroup { get; set; }
        public string? SubGroupName { get; set; }
        public long? SubGroupId { get; set; }
        public long? CompanyId { get; set; }
        public long? LocationId { get; set; }
    }
}
