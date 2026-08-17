using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PPM_ProcessLog")]
public partial class PpmProcessLog
{
    [Key]
    [Column("PPMProcessLogId")]
    public long PpmprocessLogId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime ProcessStartTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime ProcessEndTime { get; set; }

    public long ProcessStartedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [InverseProperty("PpmprocessLog")]
    public virtual ICollection<PpmProcessLogDetail> PpmProcessLogDetails { get; } = new List<PpmProcessLogDetail>();

    [ForeignKey("ProcessStartedBy")]
    [InverseProperty("PpmProcessLogs")]
    public virtual SecurityUser ProcessStartedByNavigation { get; set; } = null!;
}
