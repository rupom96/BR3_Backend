using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("UserEntryExit")]
[Index("EntryDate", "UserId", Name = "NonClusteredIndex-20150728-114907")]
[Index("UserId", "UserEntryExitId", Name = "NonClusteredIndex-20150728-114925")]
[Index("Ipaddress", Name = "test")]
public partial class UserEntryExit
{
    [Column(TypeName = "datetime")]
    public DateTime EntryDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime ExitDate { get; set; }

    [Column("IPAddress")]
    [StringLength(50)]
    [Unicode(false)]
    public string Ipaddress { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [Key]
    public long UserEntryExitId { get; set; }

    [Column("UserID")]
    public long? UserId { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("UserEntryExits")]
    public virtual SecurityUser? User { get; set; }
}
