using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ReplacementOutDetail")]
[Index("SerialNo", Name = "Ind")]
public partial class ReplacementOutDetail
{
    [Key]
    public long ReplacementOutDetailId { get; set; }

    public long ReplacementOutId { get; set; }

    public long ProductId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string SerialNo { get; set; } = null!;

    public bool? ReplacedIn { get; set; }

    public long Supplierid { get; set; }

    [Column("PInvoiceNo")]
    [StringLength(50)]
    [Unicode(false)]
    public string? PinvoiceNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime InvoiceDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public double ProductCost { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? AdditionalSerialNo { get; set; }

    public long? ManufacturerId { get; set; }

    public long? ComplainReceivedId { get; set; }

    [ForeignKey("ComplainReceivedId")]
    [InverseProperty("ReplacementOutDetails")]
    public virtual ComplainReceived? ComplainReceived { get; set; }

    [ForeignKey("ManufacturerId")]
    [InverseProperty("ReplacementOutDetailManufacturers")]
    public virtual Supplier? Manufacturer { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("ReplacementOutDetails")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("ReplacementOutId")]
    [InverseProperty("ReplacementOutDetails")]
    public virtual ReplacementOut ReplacementOut { get; set; } = null!;

    [ForeignKey("Supplierid")]
    [InverseProperty("ReplacementOutDetailSuppliers")]
    public virtual Supplier Supplier { get; set; } = null!;
}
