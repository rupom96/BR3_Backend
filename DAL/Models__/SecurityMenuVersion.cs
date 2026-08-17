using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SecurityMenu_Version")]
public partial class SecurityMenuVersion
{
    [Key]
    public long SecurityMenuVersionId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string VersionNumber { get; set; } = null!;

    public long VersionSerial { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime VersionDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string CreatedBy { get; set; } = null!;
}
