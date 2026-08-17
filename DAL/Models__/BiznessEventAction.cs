using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("BiznessEvent_Action")]
public partial class BiznessEventAction
{
    [Key]
    public long BiznessEventActionId { get; set; }

    public long? SecurityActionId { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal? AllowedPositiveDefault { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal? AllowedNegativeDefault { get; set; }
}
