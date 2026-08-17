using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("misuser_permission")]
public partial class MisuserPermission
{
    [Key]
    public long Id { get; set; }

    public long UserId { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string ElementId { get; set; } = null!;

    public long CompanyId { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string Code { get; set; } = null!;
}
