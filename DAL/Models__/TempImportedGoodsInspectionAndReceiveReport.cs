using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("temp_ImportedGoodsInspectionAndReceiveReport")]
public partial class TempImportedGoodsInspectionAndReceiveReport
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string ReportName { get; set; } = null!;

    public int UserId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? UserName { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? FromDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ToDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? RecordSetNo { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? ProductName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ModelNo { get; set; }

    [Column("QuantityPO")]
    public double? QuantityPo { get; set; }

    [Column("QuantityPL")]
    public double? QuantityPl { get; set; }

    [Column("QuantityFF")]
    public double? QuantityFf { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? ProductStatus { get; set; }

    public double? StatusQuantity { get; set; }

    public int? NoOfCarton { get; set; }
}
