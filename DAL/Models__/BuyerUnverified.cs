using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Buyer_Unverified")]
public partial class BuyerUnverified
{
    [Key]
    [Column("Buyer_UnverifiedId")]
    public long BuyerUnverifiedId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string FirstName { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string? LastName { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? Email { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PhoneNo { get; set; }

    public long CompanyId { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? CompanyName { get; set; }

    public long LocationId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    public long EnteredBy { get; set; }

    public long? BuyerId { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Password { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? CompanyAddress { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? UserType { get; set; }

    public bool? EmailVerified { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string? Code { get; set; }

    public long? TeamId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("BuyerUnverifieds")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EnteredBy")]
    [InverseProperty("BuyerUnverifieds")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("BuyerUnverifieds")]
    public virtual Location Location { get; set; } = null!;

    [InverseProperty("CreatedByNavigation")]
    public virtual ICollection<SupportTicketComment> SupportTicketComments { get; } = new List<SupportTicketComment>();

    [InverseProperty("AssignedToNavigation")]
    public virtual ICollection<SupportTicketingChangeLog> SupportTicketingChangeLogAssignedToNavigations { get; } = new List<SupportTicketingChangeLog>();

    [InverseProperty("BuyerUnverified")]
    public virtual ICollection<SupportTicketingChangeLog> SupportTicketingChangeLogBuyerUnverifieds { get; } = new List<SupportTicketingChangeLog>();

    [InverseProperty("BuyerUnverified")]
    public virtual ICollection<SupportTicketing> SupportTicketings { get; } = new List<SupportTicketing>();

    [ForeignKey("TeamId")]
    [InverseProperty("BuyerUnverifieds")]
    public virtual Team? Team { get; set; }

    [InverseProperty("TeamLeader")]
    public virtual ICollection<Team> Teams { get; } = new List<Team>();
}
