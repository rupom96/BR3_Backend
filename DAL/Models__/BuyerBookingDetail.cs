using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("BuyerBookingDetail")]
public partial class BuyerBookingDetail
{
    [Key]
    public long BuyerBookingDetailId { get; set; }

    public long BuyerBookingId { get; set; }

    public long ProductId { get; set; }

    public long UnitTypeId { get; set; }

    public double Quantity { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateofEntry { get; set; }

    public double SoldQuantity { get; set; }

    [ForeignKey("BuyerBookingId")]
    [InverseProperty("BuyerBookingDetails")]
    public virtual BuyerBooking BuyerBooking { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("BuyerBookingDetails")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("UnitTypeId")]
    [InverseProperty("BuyerBookingDetails")]
    public virtual UnitType UnitType { get; set; } = null!;
}
