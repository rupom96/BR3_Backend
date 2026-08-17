using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Buyer_Credentials")]
[Index("BuyerCredentialId", "BuyerId", "Rmalock", Name = "Ind")]
[Index("BuyerId", "EntryBy", Name = "Ind1")]
[Index("BuyerId", Name = "Ind2")]
[Index("BuyerId", Name = "UQ__Buyer_Cr__4B81C62B725A59DA", IsUnique = true)]
public partial class BuyerCredential
{
    [Key]
    public long BuyerCredentialId { get; set; }

    public long? BuyerId { get; set; }

    public bool? LockingStatus { get; set; }

    [Column("RMALock")]
    public bool? Rmalock { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    public long? EntryBy { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("BuyerCredential")]
    public virtual Buyer? Buyer { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("BuyerCredentials")]
    public virtual SecurityUser? EntryByNavigation { get; set; }
}
