using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Product_Forecast_Import")]
public partial class ProductForecastImport
{
    [Key]
    [Column("Product_Forecast_ImportId")]
    public long ProductForecastImportId { get; set; }

    [Column("Product_Forecast_Id")]
    public long ProductForecastId { get; set; }

    [StringLength(200)]
    public string Particular { get; set; } = null!;

    public int Month { get; set; }

    public int Year { get; set; }

    [StringLength(50)]
    public string Type { get; set; } = null!;

    [Column("Shipment_Reference_No")]
    [StringLength(500)]
    public string ShipmentReferenceNo { get; set; } = null!;

    public long Order { get; set; }

    public int? GroupType { get; set; }

    [ForeignKey("ProductForecastId")]
    [InverseProperty("ProductForecastImports")]
    public virtual ProductForecastMaster ProductForecast { get; set; } = null!;
}
