using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SalesOrder_POS")]
public partial class SalesOrderPo
{
    [Key]
    [Column("SalesOrderPOSId")]
    public Guid SalesOrderPosid { get; set; }

    public Guid SalesOrderId { get; set; }

    public double GivenAmount { get; set; }

    public double ChangeAmount { get; set; }

    [ForeignKey("SalesOrderId")]
    [InverseProperty("SalesOrderPos")]
    public virtual SalesOrder SalesOrder { get; set; } = null!;
}
