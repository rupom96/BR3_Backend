using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CRM_BuyerStatus")]
public partial class CrmBuyerStatus
{
    [Key]
    public long StatusId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string StatusName { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string StatusType { get; set; } = null!;

    public int Priority { get; set; }

    public long CompanyId { get; set; }

    public long EnteredBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [InverseProperty("Status")]
    public virtual ICollection<Buyer> Buyers { get; } = new List<Buyer>();

    [ForeignKey("CompanyId")]
    [InverseProperty("CrmBuyerStatuses")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("Status")]
    public virtual ICollection<CrmBuyerCommunication> CrmBuyerCommunications { get; } = new List<CrmBuyerCommunication>();

    [InverseProperty("Status")]
    public virtual ICollection<CrmBuyerSurveyDetail> CrmBuyerSurveyDetails { get; } = new List<CrmBuyerSurveyDetail>();

    [ForeignKey("EnteredBy")]
    [InverseProperty("CrmBuyerStatuses")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;
}
