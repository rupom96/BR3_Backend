using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Buyer_Additional")]
public partial class BuyerAdditional
{
    [Key]
    public long BuyerAdditionalId { get; set; }

    public long BuyerId { get; set; }

    public long? BuyerDepartmentId { get; set; }

    public long? BuyerSectionId { get; set; }

    public long? BuyerDesignationId { get; set; }

    public long? EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    public long? CompanyId { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("BuyerAdditionals")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("BuyerDepartmentId")]
    [InverseProperty("BuyerAdditionals")]
    public virtual BuyerDepartment? BuyerDepartment { get; set; }

    [ForeignKey("BuyerDesignationId")]
    [InverseProperty("BuyerAdditionals")]
    public virtual BuyerDesignation? BuyerDesignation { get; set; }

    [ForeignKey("BuyerSectionId")]
    [InverseProperty("BuyerAdditionals")]
    public virtual BuyerSection? BuyerSection { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("BuyerAdditionals")]
    public virtual Company? Company { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("BuyerAdditionals")]
    public virtual SecurityUser? EntryByNavigation { get; set; }
}
