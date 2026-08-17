using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SalesDetail_Collection")]
public partial class SalesDetailCollection
{
    [Key]
    public long SalesDetailCollectionId { get; set; }

    public Guid? SalesDetailId { get; set; }

    public Guid? CollectionId { get; set; }

    public double? Amount { get; set; }

    [ForeignKey("CollectionId")]
    [InverseProperty("SalesDetailCollections")]
    public virtual Collection? Collection { get; set; }

    [ForeignKey("SalesDetailId")]
    [InverseProperty("SalesDetailCollections")]
    public virtual SalesDetail? SalesDetail { get; set; }
}
