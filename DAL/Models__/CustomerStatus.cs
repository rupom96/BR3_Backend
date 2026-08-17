using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CustomerStatus")]
public partial class CustomerStatus
{
    [Key]
    public long CustomerStatusId { get; set; }

    public long BuyerId { get; set; }

    public long CustomerStatusReasonId { get; set; }

    [Column(TypeName = "date")]
    public DateTime StatusDate { get; set; }

    public long CompanyId { get; set; }

    public long EmployeeId { get; set; }

    [Column(TypeName = "date")]
    public DateTime? DateOfEntry { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("CustomerStatuses")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("CustomerStatuses")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("CustomerStatusReasonId")]
    [InverseProperty("CustomerStatuses")]
    public virtual CustomerStatusReason CustomerStatusReason { get; set; } = null!;

    [ForeignKey("EmployeeId")]
    [InverseProperty("CustomerStatuses")]
    public virtual Employee Employee { get; set; } = null!;
}
