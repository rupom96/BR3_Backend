using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.VMModel
{
    public class ChangeAccountHeads_VM
    {
        public string? VoucherIds { get; set; }
        public string? AccountsIdsFrom { get; set; }
        public long? AccountsIdTo { get; set; }
        public string? AccountsIdToBalanceType { get; set; }


        public SecurityUser? UserInfos { get; set; }

    }

    public class ChangeAccountHeadsByVoucherDetail_VM
    {
        public IList<VoucherDetail>? VoucherDetail { get; set; }
        //public string? AccountsIdsFrom { get; set; }
        public long? AccountsIdTo { get; set; }
        public string? AccountsIdToBalanceType { get; set; }


        public SecurityUser? UserInfos { get; set; }

    }
}
