using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ProcurementRequisitionDetail")]
public partial class ProcurementRequisitionDetail
{
    [Key]
    public long ProcurementRequisitionDetailId { get; set; }

    public long ProcurementRequisitionId { get; set; }

    [Column("EventID")]
    public long? EventId { get; set; }

    [Column("SubEventID")]
    public long? SubEventId { get; set; }

    public long? PlaceOfWorkId { get; set; }

    public long? WorkDetailId { get; set; }

    public long ProductId { get; set; }

    public long UnitTypeId { get; set; }

    public double Quantity { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Purpose { get; set; }

    public double? ApprovedQty { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ApprovalTime { get; set; }

    [StringLength(10)]
    public string? DeliveryQty { get; set; }

    [Column("POQty")]
    [StringLength(10)]
    public string? Poqty { get; set; }

    [Column("TOQty")]
    [StringLength(10)]
    public string? Toqty { get; set; }

    [Column("TOLocationFrom")]
    public long? TolocationFrom { get; set; }

    [Column("TOLocationTo")]
    public long? TolocationTo { get; set; }

    [Column(TypeName = "date")]
    public DateTime? RequiredDate { get; set; }

    [Column("CRM_BuyerSurveyDetailId")]
    public long? CrmBuyerSurveyDetailId { get; set; }

    public double? Price { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("ProcurementRequisitionDetails")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("CrmBuyerSurveyDetailId")]
    [InverseProperty("ProcurementRequisitionDetails")]
    public virtual CrmBuyerSurveyDetail? CrmBuyerSurveyDetail { get; set; }

    [ForeignKey("ProcurementRequisitionId")]
    [InverseProperty("ProcurementRequisitionDetails")]
    public virtual ProcurementRequisition ProcurementRequisition { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("ProcurementRequisitionDetails")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("TolocationFrom")]
    [InverseProperty("ProcurementRequisitionDetailTolocationFromNavigations")]
    public virtual Location? TolocationFromNavigation { get; set; }

    [ForeignKey("TolocationTo")]
    [InverseProperty("ProcurementRequisitionDetailTolocationToNavigations")]
    public virtual Location? TolocationToNavigation { get; set; }

    [ForeignKey("UnitTypeId")]
    [InverseProperty("ProcurementRequisitionDetails")]
    public virtual UnitType UnitType { get; set; } = null!;
}
