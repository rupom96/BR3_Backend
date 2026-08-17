using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("BusinessType")]
public partial class BusinessType
{
    [Key]
    public long BusinessTypeId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string BusinessTypeName { get; set; } = null!;

    [StringLength(200)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    [InverseProperty("BusinessType")]
    public virtual ICollection<Company> Companies { get; } = new List<Company>();
}
