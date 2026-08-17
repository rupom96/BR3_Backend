using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[PrimaryKey("RfpfdReceiveNo", "RfpfdProductCode")]
[Table("ReceiveFromProductionFloorDetail")]
public partial class ReceiveFromProductionFloorDetail
{
    [Key]
    [StringLength(25)]
    [Unicode(false)]
    public string RfpfdReceiveNo { get; set; } = null!;

    [Key]
    [StringLength(70)]
    [Unicode(false)]
    public string RfpfdProductCode { get; set; } = null!;

    public double? RfpfdQuantity { get; set; }

    public double? RfpfdPrice { get; set; }

    public long? RfpfdUnitType { get; set; }

    public double? RfpfdAppQuantity { get; set; }

    public double? RfpfdReceiveQuantity { get; set; }

    public long RfpfdOrder { get; set; }
}
