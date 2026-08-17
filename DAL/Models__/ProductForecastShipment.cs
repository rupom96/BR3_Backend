using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Product_Forecast_Shipment")]
public partial class ProductForecastShipment
{
    [Key]
    [Column("Product_Forecast_ShipmentId")]
    public long ProductForecastShipmentId { get; set; }

    [Column("Product_Forecast_Id")]
    public long ProductForecastId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string ShipmentNo { get; set; } = null!;

    public double LeadTime { get; set; }

    [ForeignKey("ProductForecastId")]
    [InverseProperty("ProductForecastShipments")]
    public virtual ProductForecastMaster ProductForecast { get; set; } = null!;
}
