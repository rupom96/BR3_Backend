using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[PrimaryKey("DfpfdDeliveryNo", "DfpfdProductCode")]
[Table("DeliveryFromProductionFloorDetail")]
public partial class DeliveryFromProductionFloorDetail
{
    public long DfpfdOrder { get; set; }

    [Key]
    [StringLength(25)]
    [Unicode(false)]
    public string DfpfdDeliveryNo { get; set; } = null!;

    [Key]
    [StringLength(70)]
    [Unicode(false)]
    public string DfpfdProductCode { get; set; } = null!;

    public double? DfpfdQuantity { get; set; }

    public double? DfpfdPrice { get; set; }

    public long? DfpfdUnitType { get; set; }

    public double? DfpfdAppQuantity { get; set; }

    public double? DfpfdReceiveQuantity { get; set; }

    public Guid? JobOrderDetailId { get; set; }

    [ForeignKey("JobOrderDetailId")]
    [InverseProperty("DeliveryFromProductionFloorDetails")]
    public virtual PdtJobOrderDetail? JobOrderDetail { get; set; }
}
