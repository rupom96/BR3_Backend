using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ReceiveFromProductionFloor")]
public partial class ReceiveFromProductionFloor
{
    [Key]
    [StringLength(25)]
    [Unicode(false)]
    public string RfpfReceiveNo { get; set; } = null!;

    [StringLength(25)]
    [Unicode(false)]
    public string RfpfDeliveryNo { get; set; } = null!;

    [StringLength(10)]
    [Unicode(false)]
    public string? RfpfUser { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime? RfpfDate { get; set; }

    [StringLength(11)]
    [Unicode(false)]
    public string? RfpfTime { get; set; }

    [Column("RfpfLocationID")]
    [StringLength(3)]
    [Unicode(false)]
    public string? RfpfLocationId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? RfpfVerified { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? RfpfVerifiedBy { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime? RfpfVerifiedDate { get; set; }

    [StringLength(11)]
    [Unicode(false)]
    public string? RfpfVerifiedTime { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? RfpfComplete { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? RfpfDone { get; set; }

    public long? RfpfCompanyId { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? RfpfCountryId { get; set; }
}
