using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ProductTheftProtection")]
public partial class ProductTheftProtection
{
    [Key]
    public long ProductTheftId { get; set; }

    public long? ProductId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? SerialNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Date { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    public bool? Locked { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("ProductTheftProtections")]
    public virtual Product? Product { get; set; }
}
