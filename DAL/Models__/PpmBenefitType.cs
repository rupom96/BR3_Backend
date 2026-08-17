using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PPM_BenefitType")]
public partial class PpmBenefitType
{
    [Key]
    [Column("PPMBenefitTypeId")]
    public long PpmbenefitTypeId { get; set; }

    [StringLength(250)]
    public string Name { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? Code { get; set; }

    [InverseProperty("BenefitType")]
    public virtual ICollection<PpmBenefit> PpmBenefits { get; } = new List<PpmBenefit>();
}
