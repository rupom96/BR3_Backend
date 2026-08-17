using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.VMModel
{
    public class SP_GetPreferencesFromVoucherMatchingDetail_VM
    {
        public long? VoucherMatchingId { get; set; }
        public string? LCNo { get; set; }
        public string? EventNo { get; set; }
        public long? CompanyId { get; set; }
        public long? LocationId { get; set; }
        public long? VoucherMatchingDetailId { get; set; }
        public string? VoucherMatchingInitial { get; set; }
        public string? Description { get; set; }
        public string? Particulars { get; set; }
        public long? AccountsId { get; set; }
        public string? AccountsName { get; set; }
        public long? ControlAccountId { get; set; }
        public string? ControlAccountName { get; set; }
        public double? Debit { get; set; }
        public double? Credit { get; set; }
        public long? AccountsAnalysis1Id { get; set; }
        public string? AccountsAnalysis1Name { get; set; }
        public string? AccountsAnalysis1InputName { get; set; }

        public IList<RequiredInputInfos_VM>? NameClues { get; set; }


    }
}
