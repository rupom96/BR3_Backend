using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("OMS_Configuration")]
public partial class OmsConfiguration
{
    [Key]
    [Column("ConfigID")]
    public long ConfigId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ProcessType { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string ProcessName { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string CaptionName { get; set; } = null!;

    public bool IsAllowed { get; set; }

    [Column("CompanyID")]
    public long CompanyId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("OmsConfigurations")]
    public virtual Company Company { get; set; } = null!;
}
