using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SurveyNo")]
public partial class SurveyNo
{
    [Key]
    public long SurveyNoId { get; set; }

    [Column("SurveyNo")]
    [StringLength(35)]
    [Unicode(false)]
    public string SurveyNo1 { get; set; } = null!;

    [StringLength(4)]
    [Unicode(false)]
    public string Year { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    public long CompanyId { get; set; }

    public long CountryId { get; set; }

    public long LocationId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("SurveyNos")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("CountryId")]
    [InverseProperty("SurveyNos")]
    public virtual Country Country { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("SurveyNos")]
    public virtual Location Location { get; set; } = null!;
}
