using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CRM_Source")]
public partial class CrmSource
{
    [Key]
    public long SourceId { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string Code { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [StringLength(500)]
    [Unicode(false)]
    public string? Description { get; set; }

    public long CompanyId { get; set; }

    public long EnteredBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [InverseProperty("Source")]
    public virtual ICollection<Buyer> Buyers { get; } = new List<Buyer>();

    [ForeignKey("CompanyId")]
    [InverseProperty("CrmSources")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EnteredBy")]
    [InverseProperty("CrmSources")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;
}
