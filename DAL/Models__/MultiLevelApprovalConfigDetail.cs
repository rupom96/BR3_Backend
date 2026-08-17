using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("MultiLevelApprovalConfigDetail")]
public partial class MultiLevelApprovalConfigDetail
{
    [Key]
    public long MultiLevelApprovalConfigDetailId { get; set; }

    public long MultiLevelApprovalConfigId { get; set; }

    public long UserId { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? ValueLimit { get; set; }

    [ForeignKey("MultiLevelApprovalConfigId")]
    [InverseProperty("MultiLevelApprovalConfigDetails")]
    public virtual MultiLevelApprovalConfig MultiLevelApprovalConfig { get; set; } = null!;
}
