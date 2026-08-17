using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SecurityAction")]
public partial class SecurityAction
{
    [Key]
    public long SecurityActionId { get; set; }

    [StringLength(50)]
    public string Name { get; set; } = null!;

    public bool? GeneralAction { get; set; }
}
