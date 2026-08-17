using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Collection_Tax")]
public partial class CollectionTax
{
    [Key]
    public long CollectionTaxId { get; set; }

    public Guid? CollectionId { get; set; }

    public long? TaxId { get; set; }

    public double? Amount { get; set; }

    public long? CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    public long? EntryBy { get; set; }

    [ForeignKey("CollectionId")]
    [InverseProperty("CollectionTaxes")]
    public virtual Collection? Collection { get; set; }

    [ForeignKey("TaxId")]
    [InverseProperty("CollectionTaxes")]
    public virtual Tax? Tax { get; set; }
}
