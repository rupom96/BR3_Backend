using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("TempPartyLedgerAllTransection")]
public partial class TempPartyLedgerAllTransection
{
    [Key]
    public long RowId { get; set; }

    public long? CompanyId { get; set; }

    public long? UserId { get; set; }

    public long? BuyerId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Date { get; set; }

    public double? Amount { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Tag { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Type { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? OriginalSalesOrderId { get; set; }

    [StringLength(500)]
    public string? CollectionType { get; set; }

    public string? RemarksForQuotationNo { get; set; }

    [Column("OPB")]
    [StringLength(100)]
    [Unicode(false)]
    public string? Opb { get; set; }
}
