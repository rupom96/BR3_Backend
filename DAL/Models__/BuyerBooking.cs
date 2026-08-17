using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("BuyerBooking")]
public partial class BuyerBooking
{
    [Key]
    public long BuyerBookingId { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string BookingCode { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string AllBuyer { get; set; } = null!;

    public long? BuyerId { get; set; }

    public long Bookedby { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long? ApproveBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime BookingDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateofEntry { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? FullComplete { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime ClearDate { get; set; }

    public long LocationId { get; set; }

    public long CompanyId { get; set; }

    public long RequestedBy { get; set; }

    [ForeignKey("ApproveBy")]
    [InverseProperty("BuyerBookingApproveByNavigations")]
    public virtual SecurityUser? ApproveByNavigation { get; set; }

    [ForeignKey("Bookedby")]
    [InverseProperty("BuyerBookingBookedbyNavigations")]
    public virtual SecurityUser BookedbyNavigation { get; set; } = null!;

    [InverseProperty("BuyerBooking")]
    public virtual ICollection<BookingSold> BookingSolds { get; } = new List<BookingSold>();

    [ForeignKey("BuyerId")]
    [InverseProperty("BuyerBookings")]
    public virtual Buyer? Buyer { get; set; }

    [InverseProperty("BuyerBooking")]
    public virtual ICollection<BuyerBookingDetail> BuyerBookingDetails { get; } = new List<BuyerBookingDetail>();

    [ForeignKey("CompanyId")]
    [InverseProperty("BuyerBookings")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("BuyerBookings")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("RequestedBy")]
    [InverseProperty("BuyerBookings")]
    public virtual Employee RequestedByNavigation { get; set; } = null!;
}
