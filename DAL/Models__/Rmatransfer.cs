using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("RMATransfer")]
[Index("RmatransferId", "Date", "LocationFrom", "LocationTo", "Approved", Name = "NonClusteredIndex-20150531-135943")]
[Index("RmatransferId", "LocationFrom", "LocationTo", "EntryBy", Name = "NonClusteredIndex-20150531-135956")]
public partial class Rmatransfer
{
    [Key]
    [Column("RMATransferId")]
    public Guid RmatransferId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    public long LocationFrom { get; set; }

    public long LocationTo { get; set; }

    public bool? Approved { get; set; }

    public long? Approveby { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ApprovalDateTime { get; set; }

    public bool? Transfered { get; set; }

    public long CompanyId { get; set; }

    public bool? Received { get; set; }

    public long? CanceledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancellationDateTime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CancelRemarks { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long? EntryBy { get; set; }

    [ForeignKey("Approveby")]
    [InverseProperty("RmatransferApprovebyNavigations")]
    public virtual SecurityUser? ApprovebyNavigation { get; set; }

    [ForeignKey("CanceledBy")]
    [InverseProperty("RmatransferCanceledByNavigations")]
    public virtual SecurityUser? CanceledByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("Rmatransfers")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("RmatransferEntryByNavigations")]
    public virtual SecurityUser? EntryByNavigation { get; set; }

    [ForeignKey("LocationFrom")]
    [InverseProperty("RmatransferLocationFromNavigations")]
    public virtual Location LocationFromNavigation { get; set; } = null!;

    [ForeignKey("LocationTo")]
    [InverseProperty("RmatransferLocationToNavigations")]
    public virtual Location LocationToNavigation { get; set; } = null!;

    [InverseProperty("Rmatransfer")]
    public virtual ICollection<RmatransferDetail> RmatransferDetails { get; } = new List<RmatransferDetail>();
}
