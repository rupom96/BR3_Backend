using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("MultiLevelApprovalConfig")]
public partial class MultiLevelApprovalConfig
{
    [Key]
    public long MultiLevelApprovalConfigId { get; set; }

    public long MultiLevelApprovalMatrixId { get; set; }

    public int ApprovalLevel { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string EnteredBy { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long CompanyId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string CountryId { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("MultiLevelApprovalConfigs")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("MultiLevelApprovalConfig")]
    public virtual ICollection<MultiLevelApprovalConfigDetail> MultiLevelApprovalConfigDetails { get; } = new List<MultiLevelApprovalConfigDetail>();

    [ForeignKey("MultiLevelApprovalMatrixId")]
    [InverseProperty("MultiLevelApprovalConfigs")]
    public virtual MultiLevelApprovalMatrix MultiLevelApprovalMatrix { get; set; } = null!;
}
