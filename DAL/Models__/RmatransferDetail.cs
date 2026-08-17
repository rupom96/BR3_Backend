using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("RMATransferDetail")]
[Index("RmatransferDetailId", "RmatransferId", "ProductId", Name = "NonClusteredIndex-20150531-140021")]
[Index("ProductId", Name = "NonClusteredIndex-20150531-140032")]
public partial class RmatransferDetail
{
    [Key]
    [Column("RMATransferDetailId")]
    public Guid RmatransferDetailId { get; set; }

    [Column("RMATransferId")]
    public Guid RmatransferId { get; set; }

    public long ProductId { get; set; }

    public double Unit { get; set; }

    public long UnitTypeId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("RmatransferDetails")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("RmatransferDetails")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("RmatransferId")]
    [InverseProperty("RmatransferDetails")]
    public virtual Rmatransfer Rmatransfer { get; set; } = null!;

    [InverseProperty("RmatransferDetail")]
    public virtual ICollection<RmatransferDetailSerial> RmatransferDetailSerials { get; } = new List<RmatransferDetailSerial>();

    [ForeignKey("UnitTypeId")]
    [InverseProperty("RmatransferDetails")]
    public virtual UnitType UnitType { get; set; } = null!;
}
