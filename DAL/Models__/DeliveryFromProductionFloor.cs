using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("DeliveryFromProductionFloor")]
public partial class DeliveryFromProductionFloor
{
    [Key]
    [StringLength(25)]
    [Unicode(false)]
    public string DfpfDeliveryNo { get; set; } = null!;

    [StringLength(10)]
    [Unicode(false)]
    public string? DfpfUser { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DfpfDate { get; set; }

    [StringLength(11)]
    [Unicode(false)]
    public string? DfpfTime { get; set; }

    [Column("DfpfLocationID")]
    [StringLength(10)]
    [Unicode(false)]
    public string? DfpfLocationId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? DfpfVerified { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? DfpfVerifiedBy { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime? DfpfVerifiedDate { get; set; }

    [StringLength(11)]
    [Unicode(false)]
    public string? DfpfVerifiedTime { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? DfpfComplete { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? DfpfDone { get; set; }

    public long? DfpfCompanyId { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? DfpfCountryId { get; set; }
}
