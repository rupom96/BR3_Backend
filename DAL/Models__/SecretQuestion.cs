using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SecretQuestion")]
public partial class SecretQuestion
{
    [Key]
    public long SecretQuestionId { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string Question { get; set; } = null!;

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long? EntryBy { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("SecretQuestions")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("SecretQuestions")]
    public virtual SecurityUser? EntryByNavigation { get; set; }

    [InverseProperty("SecretQuestion")]
    public virtual ICollection<SecurityUser> SecurityUsers { get; } = new List<SecurityUser>();
}
