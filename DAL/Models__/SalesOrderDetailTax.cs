using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SalesOrderDetail_Tax")]
[Index("SalesOrderDetailId", "TaxId", "SalesOrderDetailTaxId", "SalesInvoiceDetailId", Name = "NonClusteredIndex-20150617-195653")]
public partial class SalesOrderDetailTax
{
    [Key]
    public long SalesOrderDetailTaxId { get; set; }

    public Guid SalesOrderDetailId { get; set; }

    public long TaxId { get; set; }

    public double TaxAmount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public Guid? SalesInvoiceDetailId { get; set; }

    public long? ChallanOrderDetailId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? AmtPer { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? IsIncluded { get; set; }

    [ForeignKey("ChallanOrderDetailId")]
    [InverseProperty("SalesOrderDetailTaxes")]
    public virtual ChallanOrderDetail? ChallanOrderDetail { get; set; }

    [ForeignKey("SalesInvoiceDetailId")]
    [InverseProperty("SalesOrderDetailTaxes")]
    public virtual SalesInvoiceDetail? SalesInvoiceDetail { get; set; }

    [ForeignKey("SalesOrderDetailId")]
    [InverseProperty("SalesOrderDetailTaxes")]
    public virtual SalesOrderDetail SalesOrderDetail { get; set; } = null!;
}
