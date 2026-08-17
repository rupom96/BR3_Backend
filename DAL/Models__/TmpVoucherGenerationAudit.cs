using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("TMP_VoucherGeneration_Audit")]
public partial class TmpVoucherGenerationAudit
{
    [Key]
    [Column("TMP_VoucherGenerationId")]
    public long TmpVoucherGenerationId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? BiznessEventName { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? EventNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EventDate { get; set; }

    public long? EventModeId { get; set; }

    public double? EventTotalAmount { get; set; }

    public long? BiznessEventTypeId { get; set; }

    public long? ContractorId { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? ChequeNo { get; set; }

    public long? BankId { get; set; }

    public long? SendBankId { get; set; }

    public long? UserId { get; set; }

    public long? LocationId { get; set; }

    public long? CompanyId { get; set; }

    [Column("Audit_Action")]
    [StringLength(20)]
    [Unicode(false)]
    public string? AuditAction { get; set; }

    [Column("Audit_Date", TypeName = "datetime")]
    public DateTime? AuditDate { get; set; }
}
