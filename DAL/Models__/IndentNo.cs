using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("IndentNo")]
public partial class IndentNo
{
    [Key]
    public long IndentNoId { get; set; }

    [Column("IndentNo")]
    [StringLength(100)]
    [Unicode(false)]
    public string IndentNo1 { get; set; } = null!;

    [StringLength(4)]
    [Unicode(false)]
    public string Year { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    public long CountryId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("IndentNos")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("CountryId")]
    [InverseProperty("IndentNos")]
    public virtual Country Country { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("IndentNos")]
    public virtual Location Location { get; set; } = null!;
}
