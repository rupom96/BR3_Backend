using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SecurityReport_User")]
public partial class SecurityReportUser
{
    [Key]
    public long SecurityReportUserId { get; set; }

    public long? SecurityUserId { get; set; }

    public long? SecurityReportId { get; set; }

    public long? LocationId { get; set; }

    public long? CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("SecurityReportUsers")]
    public virtual Company? Company { get; set; }

    [ForeignKey("LocationId")]
    [InverseProperty("SecurityReportUsers")]
    public virtual Location? Location { get; set; }

    [ForeignKey("SecurityReportId")]
    [InverseProperty("SecurityReportUsers")]
    public virtual SecurityReport? SecurityReport { get; set; }

    [ForeignKey("SecurityUserId")]
    [InverseProperty("SecurityReportUsers")]
    public virtual SecurityUser? SecurityUser { get; set; }
}
