using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("TMP_VoucherGenerationLog")]
[Index("TmpVoucherGenerationLogId", "TmpVoucherGenerationId", "BiznessEventName", "EventNo", "EventDate", "EventModeId", "BiznessEventTypeId", "ChequeNo", "SendBankId", "UserId", "LocationId", "CompanyId", Name = "NonClusteredIndex-20190706-173652")]
public partial class TmpVoucherGenerationLog
{
    [Key]
    [Column("TMP_VoucherGenerationLogId")]
    public long TmpVoucherGenerationLogId { get; set; }

    [Column("TMP_VoucherGenerationId")]
    public long TmpVoucherGenerationId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string BiznessEventName { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string EventNo { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime EventDate { get; set; }

    public long EventModeId { get; set; }

    public double EventTotalAmount { get; set; }

    public long? BiznessEventTypeId { get; set; }

    public long? ContractorId { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? ChequeNo { get; set; }

    public long? BankId { get; set; }

    public long? SendBankId { get; set; }

    public long UserId { get; set; }

    public long LocationId { get; set; }

    public long CompanyId { get; set; }

    public Guid VoucherId { get; set; }
}
