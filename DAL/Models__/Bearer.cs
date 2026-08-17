using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Bearer")]
public partial class Bearer
{
    [Key]
    public long BearerId { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string Code { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? ContactPerson { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string Address1 { get; set; } = null!;

    [StringLength(250)]
    [Unicode(false)]
    public string? Address2 { get; set; }

    public long CountryId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Fax { get; set; }

    [StringLength(25)]
    [Unicode(false)]
    public string Phone { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? CellPhone { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Email { get; set; } = null!;

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EnteredBy { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("Bearers")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("CountryId")]
    [InverseProperty("Bearers")]
    public virtual Country Country { get; set; } = null!;

    [ForeignKey("EnteredBy")]
    [InverseProperty("Bearers")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [InverseProperty("Bearer")]
    public virtual ICollection<LpurchaseInAdditional> LpurchaseInAdditionals { get; } = new List<LpurchaseInAdditional>();

    [InverseProperty("Bearer")]
    public virtual ICollection<ReplacementOut> ReplacementOuts { get; } = new List<ReplacementOut>();
}
