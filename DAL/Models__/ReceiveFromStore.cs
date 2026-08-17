using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ReceiveFromStore")]
public partial class ReceiveFromStore
{
    [Key]
    [StringLength(25)]
    [Unicode(false)]
    public string RfsReceiveNo { get; set; } = null!;

    [StringLength(25)]
    [Unicode(false)]
    public string RfsTransitNo { get; set; } = null!;

    [StringLength(10)]
    [Unicode(false)]
    public string? RfsUser { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime? RfsDate { get; set; }

    [StringLength(11)]
    [Unicode(false)]
    public string? RfsTime { get; set; }

    [Column("RfsLocationID")]
    [StringLength(3)]
    [Unicode(false)]
    public string? RfsLocationId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? RfsVerified { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? RfsVerifiedBy { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime? RfsVerifiedDate { get; set; }

    [StringLength(11)]
    [Unicode(false)]
    public string? RfsVerifiedTime { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? RfsComplete { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? RfsDone { get; set; }

    public long? RfsCompanyId { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? RfsCountryId { get; set; }
}
