using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("LCInterest")]
public partial class Lcinterest
{
    [Key]
    [Column("LCInterestId")]
    public long LcinterestId { get; set; }

    [Column("LCOptionText")]
    [StringLength(200)]
    [Unicode(false)]
    public string LcoptionText { get; set; } = null!;

    [Column(TypeName = "date")]
    public DateTime DateFrom { get; set; }

    [Column(TypeName = "date")]
    public DateTime DateTo { get; set; }

    public double InterestRate { get; set; }
}
