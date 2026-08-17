using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ConnectivityType")]
public partial class ConnectivityType
{
    [Key]
    public long ConnectivityTypeId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Name { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Code { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("ConnectivityTypes")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("ConnectivityType")]
    public virtual ICollection<CrmBuyerSurveyDetailProductTemplate> CrmBuyerSurveyDetailProductTemplates { get; } = new List<CrmBuyerSurveyDetailProductTemplate>();

    [InverseProperty("ConnectivityTypeNavigation")]
    public virtual ICollection<CrmBuyerSurveyDetail> CrmBuyerSurveyDetails { get; } = new List<CrmBuyerSurveyDetail>();
}
