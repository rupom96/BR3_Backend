
using DAL.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace DAL.VMModel
{
    public class MultiVouchAgtVouchers_VM
    {
        [BindProperty]
        public virtual IList<VoucherPrevVouch_VM>? MultiVouchAgtVouchers { get; set; }
        public virtual string? AllVoucherDate { get; set; }
        public virtual SecurityUser? UserInfos { get; set; }
    }
}
