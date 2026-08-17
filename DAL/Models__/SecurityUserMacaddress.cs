using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SecurityUser_MACAddress")]
public partial class SecurityUserMacaddress
{
    [Key]
    [Column("SecurityUserMACAddressId")]
    public long SecurityUserMacaddressId { get; set; }

    public long SecurityUserId { get; set; }

    [Column("MACAddress")]
    [StringLength(100)]
    [Unicode(false)]
    public string Macaddress { get; set; } = null!;

    public long CompanyId { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("SecurityUserMacaddresses")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("SecurityUserMacaddressEntryByNavigations")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("SecurityUserId")]
    [InverseProperty("SecurityUserMacaddressSecurityUsers")]
    public virtual SecurityUser SecurityUser { get; set; } = null!;
}
