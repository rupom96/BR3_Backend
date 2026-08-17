using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.VMModel
{
    public class UserAndReqInputInfos
    {
        public IList<RequiredInputInfos_VM> InputQueryInfos { get; set; } = null!;
        public long? CompanyId { get; set; }
        public long? LocationId { get; set; }

    }
}
