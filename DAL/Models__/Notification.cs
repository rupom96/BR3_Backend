using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Notification")]
public partial class Notification
{
    [Key]
    public long NotificationId { get; set; }

    /// <summary>
    /// Error, Promt,Confirmation,Validation
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string Type { get; set; } = null!;

    [StringLength(4)]
    [Unicode(false)]
    public string Code { get; set; } = null!;

    [StringLength(250)]
    [Unicode(false)]
    public string Description { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }
}
