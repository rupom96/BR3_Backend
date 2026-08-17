using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SalesOrder_ISP")]
public partial class SalesOrderIsp
{
    [Key]
    [Column("SalesOrder_ISPId")]
    public long SalesOrderIspid { get; set; }

    public Guid? SalesOrderId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? StartDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EndDate { get; set; }

    public double? DownTimeHour { get; set; }

    public double? DownTimeAmount { get; set; }

    public Guid? SalesOrderDetailId { get; set; }

    public long? ServiceUpgradeDowngradeId { get; set; }

    [ForeignKey("SalesOrderId")]
    [InverseProperty("SalesOrderIsps")]
    public virtual SalesOrder? SalesOrder { get; set; }

    [ForeignKey("SalesOrderDetailId")]
    [InverseProperty("SalesOrderIsps")]
    public virtual SalesOrderDetail? SalesOrderDetail { get; set; }
}
