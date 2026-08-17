using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CampaignDetail")]
public partial class CampaignDetail
{
    [Key]
    public long CampaignDetailId { get; set; }

    public long CampaignId { get; set; }

    public long DepartmentId { get; set; }

    public long EmployeeId { get; set; }

    [ForeignKey("CampaignId")]
    [InverseProperty("CampaignDetails")]
    public virtual Campaign Campaign { get; set; } = null!;

    [ForeignKey("DepartmentId")]
    [InverseProperty("CampaignDetails")]
    public virtual Department Department { get; set; } = null!;

    [ForeignKey("EmployeeId")]
    [InverseProperty("CampaignDetails")]
    public virtual Employee Employee { get; set; } = null!;
}
