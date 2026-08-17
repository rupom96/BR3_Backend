using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CustomerStatusReason")]
public partial class CustomerStatusReason
{
    [Key]
    public long CustomerStatusReasonId { get; set; }

    [StringLength(50)]
    public string? Reason { get; set; }

    [InverseProperty("CustomerStatusReason")]
    public virtual ICollection<CustomerStatus> CustomerStatuses { get; } = new List<CustomerStatus>();
}
