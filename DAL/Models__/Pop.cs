using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Pop")]
public partial class Pop
{
    [Key]
    public long PopId { get; set; }

    public long TowerId { get; set; }

    public long AreaId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string PopName { get; set; } = null!;

    [StringLength(500)]
    [Unicode(false)]
    public string? Description { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("AreaId")]
    [InverseProperty("Pops")]
    public virtual Area Area { get; set; } = null!;

    [InverseProperty("ConnectedPop")]
    public virtual ICollection<CrmBuyerSurveyDetail> CrmBuyerSurveyDetailConnectedPops { get; } = new List<CrmBuyerSurveyDetail>();

    [InverseProperty("Pop")]
    public virtual ICollection<CrmBuyerSurveyDetail> CrmBuyerSurveyDetailPops { get; } = new List<CrmBuyerSurveyDetail>();

    [ForeignKey("TowerId")]
    [InverseProperty("Pops")]
    public virtual Tower Tower { get; set; } = null!;
}
