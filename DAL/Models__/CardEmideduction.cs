using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CardEMIDeduction")]
public partial class CardEmideduction
{
    [Key]
    [Column("CardEMIDeductionId")]
    public long CardEmideductionId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Name { get; set; }

    public int? NoOfInstallment { get; set; }

    public double? DeductionRate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    [InverseProperty("Emi")]
    public virtual ICollection<ChequeDetail> ChequeDetails { get; } = new List<ChequeDetail>();
}
