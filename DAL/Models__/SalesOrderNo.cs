using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SalesOrderNo")]
public partial class SalesOrderNo
{
    [Key]
    public long SalesOrderNoId { get; set; }

    [Column("SalesOrderNo")]
    [StringLength(35)]
    [Unicode(false)]
    public string SalesOrderNo1 { get; set; } = null!;

    [StringLength(4)]
    public string Year { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    public long CountryId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("SalesOrderNos")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("CountryId")]
    [InverseProperty("SalesOrderNos")]
    public virtual Country Country { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("SalesOrderNos")]
    public virtual Location Location { get; set; } = null!;
}
