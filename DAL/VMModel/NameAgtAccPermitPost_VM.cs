using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.VMModel
{
    public class NameAgtAccPermitPost_VM
    {
        public long? AccountsId { get; set; }
        public long? SecurityUserId { get; set; }
        public IList<AccAnStakeHolderMod_VM>? StakeHolderTb { get; set; }
        public IList<AccAnalysisMod_VM>? Case2Tb { get; set; }

    }
}
