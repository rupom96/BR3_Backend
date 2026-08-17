using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("RMATransferReceive")]
public partial class RmatransferReceive
{
    [Key]
    [Column("RMATransferReceiveId")]
    public Guid RmatransferReceiveId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string TransferReceiveNo { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    public long ProductId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Serial { get; set; } = null!;

    public long LocationId { get; set; }

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("RmatransferReceives")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("RmatransferReceives")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("RmatransferReceives")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("RmatransferReceives")]
    public virtual Product Product { get; set; } = null!;
}
