using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("StockTransferReceiveNo")]
public partial class StockTransferReceiveNo
{
    [Key]
    public long TransferReceiveNoId { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string TransferReceiveNo { get; set; } = null!;

    [StringLength(4)]
    [Unicode(false)]
    public string Year { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("StockTransferReceiveNos")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("StockTransferReceiveNos")]
    public virtual Location Location { get; set; } = null!;
}
