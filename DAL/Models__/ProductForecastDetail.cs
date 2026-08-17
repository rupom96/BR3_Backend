using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Product_Forecast_Details")]
public partial class ProductForecastDetail
{
    [Key]
    [Column("Product_Forecast_DetailsId")]
    public long ProductForecastDetailsId { get; set; }

    [Column("Product_Forecast_Id")]
    public long ProductForecastId { get; set; }

    [StringLength(200)]
    public string Particular { get; set; } = null!;

    public int Month { get; set; }

    public int Year { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Type { get; set; }

    public long Order { get; set; }

    public double Quantity { get; set; }

    public int? GroupType { get; set; }

    [ForeignKey("ProductForecastId")]
    [InverseProperty("ProductForecastDetails")]
    public virtual ProductForecastMaster ProductForecast { get; set; } = null!;
}
