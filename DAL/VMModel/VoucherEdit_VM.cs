
using System.Collections.Generic;
using DAL.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace DAL.VMModel
{
    public class VoucherEdit_VM
    {
        [BindProperty]
        public virtual DateTime? DateTo { get; set; }
        public virtual DateTime? DateFrom { get; set; }
        public virtual string? VoucherNo { get; set; }
        public virtual Guid? VoucherId { get; set; }
        /// <summary>Bulk delete: when set, Delete_Voucher uses this list instead of single VoucherId.</summary>
        public virtual List<Guid>? VoucherIds { get; set; }
        public virtual string? VoucherType { get; set; }

        public virtual string? AccountsIds { get; set; }

        public virtual long? AccountsId { get; set; }

        public virtual long? LocationId { get; set; }
        public virtual long? CompanyId { get; set; }


    }
    public class VoucherVMM
    {
        public string? VoucherNo { get; set; }
        public Guid VoucherId { get; set; }
    }

    public class VoucherDeleteResult_VM
    {
        public int DeletedCount { get; set; }
    }

    public class VoucherVMMToFetchHeads
    {
        public string? VoucherIds { get; set; }
        public long? CompanyId { get; set; }
    }

}
