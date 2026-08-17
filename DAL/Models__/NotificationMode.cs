using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("NotificationMode")]
public partial class NotificationMode
{
    [Key]
    public long NotificationModeId { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? Mode { get; set; }
}
