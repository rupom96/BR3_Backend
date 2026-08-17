using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CRM_InstallationStatus")]
public partial class CrmInstallationStatus
{
    [Key]
    public long InstallationStatusId { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? Name { get; set; }

    public long? CompanyId { get; set; }

    public long? EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("CrmInstallationStatuses")]
    public virtual Company? Company { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("CrmInstallationStatuses")]
    public virtual SecurityUser? EntryByNavigation { get; set; }
}
