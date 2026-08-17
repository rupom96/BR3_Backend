using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.VMModel
{
    public class PaymentMode_VM
    {
        public virtual long? PaymentModeId { get; set; }
        public virtual string? Name { get; set; } = null!;
        public virtual string? PrevName { get; set; } = null!;
        public virtual long? LocationId { get; set; }
        public virtual long? CompanyId { get; set; }
        public virtual DateTime? DateOfEntry { get; set; }
        public virtual long? EntryBy { get; set; }
        public virtual string? TreatmentStaus { get; set; }
        public virtual long? ParentId { get; set; }
        public virtual string? ParentName { get; set; }
        public virtual long? PrevParentId { get; set; }
        public virtual string? PrevParentName { get; set; }
        public virtual long? BankId { get; set; }
        public virtual double? CreditCardChargeP { get; set; }
    }
}
