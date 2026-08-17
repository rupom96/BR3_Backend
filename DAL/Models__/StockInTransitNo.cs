using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("StockInTransitNo")]
[Index("TransitNo", "CompanyId", "LocationId", Name = "STIIC")]
[Index("TransitNo", Name = "STIN")]
public partial class StockInTransitNo
{
    [Key]
    public long TransitNoId { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string TransitNo { get; set; } = null!;

    [StringLength(4)]
    [Unicode(false)]
    public string Year { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("StockInTransitNos")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("StockInTransitNos")]
    public virtual Location Location { get; set; } = null!;
}
