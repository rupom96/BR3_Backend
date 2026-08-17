using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("GroupChangesLog")]
public partial class GroupChangesLog
{
    [Key]
    public long GroupChangesLogId { get; set; }

    public long? BuyerId { get; set; }

    public long? PreviousGroupId { get; set; }

    public long? CurrentGroupId { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Remarks { get; set; }
}
