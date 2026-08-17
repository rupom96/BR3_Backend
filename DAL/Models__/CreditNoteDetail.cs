using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CreditNoteDetail")]
[Index("CreditNoteDetailId", "CreditNoteId", "SalesOrderId", "ProductId", Name = "NonClusteredIndex-20150531-134138")]
[Index("CreditNoteRequisitionId", Name = "NonClusteredIndex-20150531-134155")]
public partial class CreditNoteDetail
{
    [Key]
    public long CreditNoteDetailId { get; set; }

    public long CreditNoteId { get; set; }

    public long? CreditNoteRequisitionId { get; set; }

    public Guid SalesOrderId { get; set; }

    public long ProductId { get; set; }

    public double Quantity { get; set; }

    public long UnitTypeId { get; set; }

    public double Price { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public double CurrencyRate { get; set; }

    [ForeignKey("CreditNoteId")]
    [InverseProperty("CreditNoteDetails")]
    public virtual CreditNote CreditNote { get; set; } = null!;

    [InverseProperty("CreditNoteDetail")]
    public virtual ICollection<CreditNoteDetailSerial> CreditNoteDetailSerials { get; } = new List<CreditNoteDetailSerial>();

    [ForeignKey("ProductId")]
    [InverseProperty("CreditNoteDetails")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("UnitTypeId")]
    [InverseProperty("CreditNoteDetails")]
    public virtual UnitType UnitType { get; set; } = null!;
}
