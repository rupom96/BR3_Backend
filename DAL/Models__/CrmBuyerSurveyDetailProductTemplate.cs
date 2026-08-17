using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CRM_BuyerSurveyDetail_Product_Template")]
public partial class CrmBuyerSurveyDetailProductTemplate
{
    [Key]
    [Column("CRMSurveyTemplateId")]
    public long CrmsurveyTemplateId { get; set; }

    public long ConnectivityTypeId { get; set; }

    public long ProductId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? UnitCostRequired { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string TemplateName { get; set; } = null!;

    public long? RequiredQuantity { get; set; }

    [ForeignKey("ConnectivityTypeId")]
    [InverseProperty("CrmBuyerSurveyDetailProductTemplates")]
    public virtual ConnectivityType ConnectivityType { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("CrmBuyerSurveyDetailProductTemplates")]
    public virtual Product Product { get; set; } = null!;
}
