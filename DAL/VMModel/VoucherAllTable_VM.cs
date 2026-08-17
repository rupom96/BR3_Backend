using DAL.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.VMModel
{
    public class VoucherAllTable_VM
    {
        public virtual Voucher? Voucher { get; set; }
        public virtual IList<V_VoucherDetailRows_VM>? V_VoucherDetailRows { get; set; }
        public virtual Attachment_Data? Attachment { get; set; }
        public virtual Location? Location { get; set; }
    }
}
