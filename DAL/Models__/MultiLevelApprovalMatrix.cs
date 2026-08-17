using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("MultiLevelApprovalMatrix")]
public partial class MultiLevelApprovalMatrix
{
    [Key]
    public long MultiLevelApprovalMatrixId { get; set; }

    public long BiznessEventId { get; set; }

    public bool IsSpecified { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? AllInitiator { get; set; }

    public bool IsGroupSpecified { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? AllProductGroup { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string EnteredBy { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long CompanyId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string CountryId { get; set; } = null!;

    [ForeignKey("BiznessEventId")]
    [InverseProperty("MultiLevelApprovalMatrices")]
    public virtual BiznessEvent BiznessEvent { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("MultiLevelApprovalMatrices")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("MultiLevelApprovalMatrix")]
    public virtual ICollection<MultiLevelApprovalConfig> MultiLevelApprovalConfigs { get; } = new List<MultiLevelApprovalConfig>();

    [InverseProperty("MultiLevelApprovalMatrix")]
    public virtual ICollection<MultiLevelApprovalMatrixInitiator> MultiLevelApprovalMatrixInitiators { get; } = new List<MultiLevelApprovalMatrixInitiator>();

    [InverseProperty("MultiLevelApprovalMatrix")]
    public virtual ICollection<MultiLevelApprovalMatrixProductGroup> MultiLevelApprovalMatrixProductGroups { get; } = new List<MultiLevelApprovalMatrixProductGroup>();
}
