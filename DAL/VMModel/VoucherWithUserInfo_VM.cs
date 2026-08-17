using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.VMModel
{
    public class VoucherWithUserInfo_VM
    {
        public IList<Voucher> Voucher { get; set; }

        public virtual SecurityUser? UserInfos { get; set; }

    }

    public class VoucherDetailWithUserInfo_VM
    {
        public IList<VoucherDetail> VoucherDetail { get; set; }
        public string? VoucherIdsToDelete { get; set; }
        public virtual SecurityUser? UserInfos { get; set; }

    }
}
