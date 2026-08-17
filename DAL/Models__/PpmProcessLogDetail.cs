using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PPM_ProcessLogDetail")]
public partial class PpmProcessLogDetail
{
    [Key]
    [Column("PPMProcessLogDetailId")]
    public long PpmprocessLogDetailId { get; set; }

    [Column("PPMProcessLogId")]
    public long PpmprocessLogId { get; set; }

    public long PackageId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime ExecutionStart { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime ExecutionEnd { get; set; }

    [ForeignKey("PackageId")]
    [InverseProperty("PpmProcessLogDetails")]
    public virtual PpmPackage Package { get; set; } = null!;

    [ForeignKey("PpmprocessLogId")]
    [InverseProperty("PpmProcessLogDetails")]
    public virtual PpmProcessLog PpmprocessLog { get; set; } = null!;
}
