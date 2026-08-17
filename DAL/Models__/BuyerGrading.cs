using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("BuyerGrading")]
public partial class BuyerGrading
{
    [Key]
    public long BuyerGradingId { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string Code { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string? Name { get; set; }

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateofEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("BuyerGradings")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("BuyerGradings")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [InverseProperty("BuyerGrade")]
    public virtual ICollection<PpmPackageDetailBuyerGroupGrade> PpmPackageDetailBuyerGroupGrades { get; } = new List<PpmPackageDetailBuyerGroupGrade>();
}
