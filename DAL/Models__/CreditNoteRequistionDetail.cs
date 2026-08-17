using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CreditNoteRequistionDetail")]
[Index("CreditNoteRequistionId", Name = "NonClusteredIndex-20150429-184631")]
[Index("CreditNoteRequisitionDetailId", "CreditNoteRequistionId", "ProductId", Name = "NonClusteredIndex-20150531-134254")]
public partial class CreditNoteRequistionDetail
{
    [Key]
    public long CreditNoteRequisitionDetailId { get; set; }

    public long CreditNoteRequistionId { get; set; }

    public Guid SalesOrderId { get; set; }

    public long ProductId { get; set; }

    public double Amount { get; set; }

    public double Quantity { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("CreditNoteRequistionId")]
    [InverseProperty("CreditNoteRequistionDetails")]
    public virtual CreditNoteRequisition CreditNoteRequistion { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("CreditNoteRequistionDetails")]
    public virtual Product Product { get; set; } = null!;
}
