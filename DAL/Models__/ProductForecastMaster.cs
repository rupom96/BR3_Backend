using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Product_Forecast_Master")]
public partial class ProductForecastMaster
{
    [Key]
    [Column("Product_Forecast_Id")]
    public long ProductForecastId { get; set; }

    [Column("Product_Forecast_No")]
    [StringLength(50)]
    public string ProductForecastNo { get; set; } = null!;

    public long ProductId { get; set; }

    [Column("Actual_From", TypeName = "datetime")]
    public DateTime ActualFrom { get; set; }

    [Column("Actual_To", TypeName = "datetime")]
    public DateTime ActualTo { get; set; }

    [Column("Forecast_From", TypeName = "datetime")]
    public DateTime ForecastFrom { get; set; }

    [Column("Forecast_To", TypeName = "datetime")]
    public DateTime ForecastTo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateofEntry { get; set; }

    public long? Entryby { get; set; }

    public long? CompanyId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("ProductForecastMasters")]
    public virtual Company? Company { get; set; }

    [ForeignKey("Entryby")]
    [InverseProperty("ProductForecastMasters")]
    public virtual SecurityUser? EntrybyNavigation { get; set; }

    [InverseProperty("ProductForecast")]
    public virtual ICollection<ProductForecastAverageSale> ProductForecastAverageSales { get; } = new List<ProductForecastAverageSale>();

    [InverseProperty("ProductForecast")]
    public virtual ICollection<ProductForecastDetail> ProductForecastDetails { get; } = new List<ProductForecastDetail>();

    [InverseProperty("ProductForecast")]
    public virtual ICollection<ProductForecastImport> ProductForecastImports { get; } = new List<ProductForecastImport>();

    [InverseProperty("ProductForecast")]
    public virtual ICollection<ProductForecastShipment> ProductForecastShipments { get; } = new List<ProductForecastShipment>();
}
