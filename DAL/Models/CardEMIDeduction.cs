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
    public class CardEMIDeduction
    {
        [Key]
        //[Column("CardEMIDeductionId")]
        public long CardEMIDeductionId { get; set; }

        [StringLength(50)]
        [Unicode(false)]
        public string? Name { get; set; }

        public int? NoOfInstallment { get; set; }

        public double? DeductionRate { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DateOfEntry { get; set; }

        public long? EMIBankId { get; set; }


    }
}
