using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("MultiLevelApprovalMatrix_ProductGroup")]
public partial class MultiLevelApprovalMatrixProductGroup
{
    [Key]
    [Column("MultiLevelApprovalMatrix_ProductGroupId")]
    public long MultiLevelApprovalMatrixProductGroupId { get; set; }

    public long MultiLevelApprovalMatrixId { get; set; }

    public long InitiatorId { get; set; }

    public long ProductGroup { get; set; }

    [ForeignKey("MultiLevelApprovalMatrixId")]
    [InverseProperty("MultiLevelApprovalMatrixProductGroups")]
    public virtual MultiLevelApprovalMatrix MultiLevelApprovalMatrix { get; set; } = null!;
}
