using DAL.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace DAL.VMModel
{
    public class Voucher_VM
    {
        [BindProperty]
        public virtual Voucher? Voucher { get; set; }

        [BindProperty]
        public virtual IList<VoucherDetail>? VoucherDetail { get; set; }
        public virtual  VoucherNo? VoucherNo { get; set; }
        public string? voucherDate { get; set; }
        public virtual SecurityUser? UserInfos { get; set; }
		public virtual Attachment_Data? Attachment { get; set; }

        //rupom voucher cv,dv,jv oita korar ghetis
        public virtual string? VoucherType { get; set; }
        public virtual string? BiznessEventName { get; set; }


    }
}
