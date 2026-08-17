using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CRM_CommunicationType")]
public partial class CrmCommunicationType
{
    [Key]
    public long CommunicationTypeId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string CommunicationType { get; set; } = null!;

    public long CompanyId { get; set; }

    public long EnteredBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("CrmCommunicationTypes")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("CommunicationType")]
    public virtual ICollection<CrmBuyerCommunication> CrmBuyerCommunicationCommunicationTypes { get; } = new List<CrmBuyerCommunication>();

    [InverseProperty("NextCommunicationType")]
    public virtual ICollection<CrmBuyerCommunication> CrmBuyerCommunicationNextCommunicationTypes { get; } = new List<CrmBuyerCommunication>();

    [ForeignKey("EnteredBy")]
    [InverseProperty("CrmCommunicationTypes")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;
}
