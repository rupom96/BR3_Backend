using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("BookingSold")]
public partial class BookingSold
{
    [Key]
    public long BookingSoldId { get; set; }

    public long BuyerBookingId { get; set; }

    public Guid SalesOrderId { get; set; }

    public long ProductId { get; set; }

    public double SoldQuantity { get; set; }

    public long UnitTypeId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long LocationId { get; set; }

    public long CompanyId { get; set; }

    public long? EnteredBy { get; set; }

    [ForeignKey("BuyerBookingId")]
    [InverseProperty("BookingSolds")]
    public virtual BuyerBooking BuyerBooking { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("BookingSolds")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("BookingSolds")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("BookingSolds")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("SalesOrderId")]
    [InverseProperty("BookingSolds")]
    public virtual SalesOrder SalesOrder { get; set; } = null!;

    [ForeignKey("UnitTypeId")]
    [InverseProperty("BookingSolds")]
    public virtual UnitType UnitType { get; set; } = null!;
}
