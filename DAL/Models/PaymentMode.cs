using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class PaymentMode
    {
        [Key]
        public long PaymentModeId { get; set; }

        [StringLength(100)]
        [Unicode(false)]
        public string Name { get; set; } = null!;

        public long LocationId { get; set; }

        public long CompanyId { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime DateOfEntry { get; set; }

        public long EntryBy { get; set; }

        [StringLength(1)]
        [Unicode(false)]
        public string? TreatmentStaus { get; set; }
        public long? ParentId { get; set; }
        public long? BankId { get; set; }
        public double? CreditCardChargeP { get; set; }



    }
}
