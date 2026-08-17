using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PDT_ProductionRatioInputMaterialDetail_Tax")]
public partial class PdtProductionRatioInputMaterialDetailTax
{
    [Key]
    public long ProductionRatioInputMaterialDetailTaxId { get; set; }

    [Column("ptrRatioID")]
    [StringLength(50)]
    [Unicode(false)]
    public string PtrRatioId { get; set; } = null!;

    public long TaxId { get; set; }

    public double TaxAmount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long? EnteredBy { get; set; }

    [ForeignKey("EnteredBy")]
    [InverseProperty("PdtProductionRatioInputMaterialDetailTaxes")]
    public virtual SecurityUser? EnteredByNavigation { get; set; }
}
