using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[PrimaryKey("RfsdReceiveNo", "RfsdProductCode")]
[Table("ReceiveFromStoreDetail")]
public partial class ReceiveFromStoreDetail
{
    public long RfsdOrder { get; set; }

    [Key]
    [StringLength(25)]
    [Unicode(false)]
    public string RfsdReceiveNo { get; set; } = null!;

    [Key]
    [StringLength(70)]
    [Unicode(false)]
    public string RfsdProductCode { get; set; } = null!;

    public double? RfsdQuantity { get; set; }

    public double? RfsdPrice { get; set; }

    public long? RfsdUnitType { get; set; }

    public double? RfsdAppQuantity { get; set; }
}
