using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SalesDetail")]
[Index("SalesDetailId", "SalesOrderDetailId", "SalesOrderId", Name = "sss")]
[Index("SalesOrderId", "SalesOrderDetailId", "SerialNo", "SalesDetailId", Name = "ssss")]
public partial class SalesDetail
{
    [Key]
    public Guid SalesDetailId { get; set; }

    public Guid SalesOrderDetailId { get; set; }

    public Guid SalesOrderId { get; set; }

    public long? ChallanOrderDetailId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string SerialNo { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? WarrantyCard { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? AditionalSerialNo { get; set; }

    [Column(TypeName = "date")]
    public DateTime? ManufacturingDate { get; set; }

    [Column(TypeName = "date")]
    public DateTime? ExpiryDate { get; set; }

    [InverseProperty("SalesDetail")]
    public virtual ICollection<SalesDetailAdditionalInformation> SalesDetailAdditionalInformations { get; } = new List<SalesDetailAdditionalInformation>();

    [InverseProperty("SalesDetail")]
    public virtual ICollection<SalesDetailCollection> SalesDetailCollections { get; } = new List<SalesDetailCollection>();

    [ForeignKey("SalesOrderId")]
    [InverseProperty("SalesDetails")]
    public virtual SalesOrder SalesOrder { get; set; } = null!;

    [ForeignKey("SalesOrderDetailId")]
    [InverseProperty("SalesDetails")]
    public virtual SalesOrderDetail SalesOrderDetail { get; set; } = null!;
}
