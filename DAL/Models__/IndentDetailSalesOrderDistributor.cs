using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("IndentDetailSalesOrder_Distributor")]
[Index("IndentDetailSalesOrderDistributorId", "ProductId", Name = "NonClusteredIndex-20160107-111542")]
public partial class IndentDetailSalesOrderDistributor
{
    [Key]
    public long IndentDetailSalesOrderDistributorId { get; set; }

    public long? IndentId { get; set; }

    public Guid? SalesOrderId { get; set; }

    public long? ProductId { get; set; }

    [Column("UnitTypeID")]
    public long? UnitTypeId { get; set; }

    [ForeignKey("IndentId")]
    [InverseProperty("IndentDetailSalesOrderDistributors")]
    public virtual IndentDistributor? Indent { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("IndentDetailSalesOrderDistributors")]
    public virtual Product? Product { get; set; }

    [ForeignKey("SalesOrderId")]
    [InverseProperty("IndentDetailSalesOrderDistributors")]
    public virtual SalesOrder? SalesOrder { get; set; }
}
