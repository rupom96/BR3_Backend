using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CollectionNo")]
public partial class CollectionNo
{
    [Key]
    public long CollectionNoId { get; set; }

    [Column("CollectionNo")]
    [StringLength(50)]
    public string CollectionNo1 { get; set; } = null!;

    [StringLength(4)]
    public string Year { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string Initial { get; set; } = null!;

    public long LocationId { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("CollectionNos")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("CollectionNos")]
    public virtual Location Location { get; set; } = null!;
}
