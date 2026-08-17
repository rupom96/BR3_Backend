using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("MultiLevelApproval")]
public partial class MultiLevelApproval
{
    [Key]
    public long MultiLevelApprovalId { get; set; }

    public long BiznessEventId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string BiznessEventNo { get; set; } = null!;

    public int ApprovalLevel { get; set; }

    [Unicode(false)]
    public string? Remarks { get; set; }

    public long UserId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime ApprovalDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? AllowedDateFrom { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? AllowedDateTo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? AllowedUptoDate { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? AllowedAmount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? AllowedQty { get; set; }

    public int? AllowedDays { get; set; }

    public long CompanyId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CountryId { get; set; }

    [ForeignKey("BiznessEventId")]
    [InverseProperty("MultiLevelApprovals")]
    public virtual BiznessEvent BiznessEvent { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("MultiLevelApprovals")]
    public virtual Company Company { get; set; } = null!;
}
