using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.VMModel
{
    public class NameAgtAccSetupSend_VM
    {
        public long? AccountsId { get; set; }
        public string? AccountsName { get; set; }
        public string? DefaultGroup { get; set; }
        public string? SubGroupName { get; set; }
        public long? SubGroupId { get; set; }
        public long? CompanyId { get; set; }
        public long? LocationId { get; set; }
    }
}
