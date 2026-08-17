using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("MultiLevelApprovalMatrix_Initiator")]
public partial class MultiLevelApprovalMatrixInitiator
{
    [Key]
    [Column("MultiLevelApprovalMatrix_InitiatorId")]
    public long MultiLevelApprovalMatrixInitiatorId { get; set; }

    public long MultiLevelApprovalMatrixId { get; set; }

    public long Initiator { get; set; }

    [ForeignKey("MultiLevelApprovalMatrixId")]
    [InverseProperty("MultiLevelApprovalMatrixInitiators")]
    public virtual MultiLevelApprovalMatrix MultiLevelApprovalMatrix { get; set; } = null!;
}
