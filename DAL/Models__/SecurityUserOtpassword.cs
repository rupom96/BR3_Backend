using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SecurityUser_OTPassword")]
public partial class SecurityUserOtpassword
{
    [Key]
    [Column("SecurityUserOTPId")]
    public Guid SecurityUserOtpid { get; set; }

    public long SecurityUserId { get; set; }

    [Column("OTPPassword")]
    [StringLength(100)]
    [Unicode(false)]
    public string Otppassword { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime ValidTill { get; set; }

    public long CompanyId { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("SecurityUserOtpasswords")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("SecurityUserOtpasswordEntryByNavigations")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("SecurityUserId")]
    [InverseProperty("SecurityUserOtpasswordSecurityUsers")]
    public virtual SecurityUser SecurityUser { get; set; } = null!;
}
