using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CSSheet")]
public partial class Cssheet
{
    [Key]
    [Column("CSId")]
    public long Csid { get; set; }

    [Column("CSNo")]
    [StringLength(30)]
    [Unicode(false)]
    public string Csno { get; set; } = null!;

    [Column("CSCreateDate", TypeName = "datetime")]
    public DateTime CscreateDate { get; set; }

    [Column("CSCreatedBy")]
    public long CscreatedBy { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ApprovedDate { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? ApprovalRemarks { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancellationDateTime { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? CancellationRemarks { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [Column("CSDetail")]
    [StringLength(1000)]
    [Unicode(false)]
    public string? Csdetail { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("Cssheets")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("CscreatedBy")]
    [InverseProperty("Cssheets")]
    public virtual Employee CscreatedByNavigation { get; set; } = null!;

    [InverseProperty("Cs")]
    public virtual ICollection<CssheetDetail> CssheetDetails { get; } = new List<CssheetDetail>();

    [ForeignKey("EntryBy")]
    [InverseProperty("Cssheets")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("Cssheets")]
    public virtual Location Location { get; set; } = null!;
}
