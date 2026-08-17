using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Mobile_SendInvite")]
public partial class MobileSendInvite
{
    [Key]
    [Column("Mobile_SendInviteId")]
    public long MobileSendInviteId { get; set; }

    [StringLength(25)]
    [Unicode(false)]
    public string PhoneNo { get; set; } = null!;

    public long BuyerId { get; set; }

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("MobileSendInvites")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("MobileSendInvites")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("MobileSendInvites")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;
}
