using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("GreetingsMessage")]
public partial class GreetingsMessage
{
    [Key]
    public long MessageId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string MessageName { get; set; } = null!;

    [StringLength(500)]
    [Unicode(false)]
    public string MessageDetails { get; set; } = null!;

    public long BiznessEventId { get; set; }

    public long CompanyId { get; set; }
}
