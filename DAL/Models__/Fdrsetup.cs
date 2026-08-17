using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("FDRSetup")]
public partial class Fdrsetup
{
    [Key]
    [Column("FDRId")]
    public long Fdrid { get; set; }

    [Column("FDRNo")]
    [StringLength(100)]
    [Unicode(false)]
    public string Fdrno { get; set; } = null!;

    public long BankId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string Beneficiary { get; set; } = null!;

    public double Amount { get; set; }

    public double InterestRate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime OpeningDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime MaturityDate { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string Matured { get; set; } = null!;

    public long CompanyId { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    [ForeignKey("BankId")]
    [InverseProperty("Fdrsetups")]
    public virtual Bank Bank { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("Fdrsetups")]
    public virtual Company Company { get; set; } = null!;
}
