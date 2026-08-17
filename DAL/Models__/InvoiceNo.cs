using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("InvoiceNo")]
[Index("InvoiceNoId", "InvoiceNo1", "Year", Name = "NonClusteredIndex-20150531-134647")]
[Index("InvoiceNo1", "CompanyId", "LocationId", Name = "vvv")]
public partial class InvoiceNo
{
    [Key]
    public long InvoiceNoId { get; set; }

    [Column("InvoiceNo")]
    [StringLength(35)]
    [Unicode(false)]
    public string InvoiceNo1 { get; set; } = null!;

    [StringLength(4)]
    [Unicode(false)]
    public string Year { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    public long CompanyId { get; set; }

    public long CountryId { get; set; }

    public long LocationId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("InvoiceNos")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("CountryId")]
    [InverseProperty("InvoiceNos")]
    public virtual Country Country { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("InvoiceNos")]
    public virtual Location Location { get; set; } = null!;
}
