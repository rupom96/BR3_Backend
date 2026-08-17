using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SalesOrder_DownTime")]
public partial class SalesOrderDownTime
{
    [Key]
    public long DownTimeId { get; set; }

    public Guid? SalesOrderId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Date { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? StartDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EndDate { get; set; }

    public double? DownTime { get; set; }

    public double? UpTime { get; set; }

    public double? TolerenceHour { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CalculateOn { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EntryDate { get; set; }

    public long? EntryBy { get; set; }

    [Column("CRM_BuyerSurveyDetailId")]
    public long? CrmBuyerSurveyDetailId { get; set; }

    [ForeignKey("CrmBuyerSurveyDetailId")]
    [InverseProperty("SalesOrderDownTimes")]
    public virtual CrmBuyerSurveyDetail? CrmBuyerSurveyDetail { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("SalesOrderDownTimes")]
    public virtual SecurityUser? EntryByNavigation { get; set; }

    [ForeignKey("SalesOrderId")]
    [InverseProperty("SalesOrderDownTimes")]
    public virtual SalesOrder? SalesOrder { get; set; }
}
