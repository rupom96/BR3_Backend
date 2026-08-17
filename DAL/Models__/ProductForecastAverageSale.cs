using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Product_Forecast_AverageSales")]
public partial class ProductForecastAverageSale
{
    [Key]
    [Column("Product_Forecast_AverageSalesId")]
    public long ProductForecastAverageSalesId { get; set; }

    [Column("Product_Forecast_Id")]
    public long ProductForecastId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime From { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime To { get; set; }

    public double Quantity { get; set; }

    [ForeignKey("ProductForecastId")]
    [InverseProperty("ProductForecastAverageSales")]
    public virtual ProductForecastMaster ProductForecast { get; set; } = null!;
}
