using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("TransactionAgingDetail")]
public partial class TransactionAgingDetail
{
    [Key]
    public Guid TransactionAgingDetailId { get; set; }

    public Guid? TransactionAgingId { get; set; }

    /// <summary>
    /// C=Collection,S=SalesReturn....
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? Type { get; set; }

    [StringLength(50)]
    public string? Number { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Date { get; set; }

    public double? Amount { get; set; }

    public long? UserId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    public long? SettledBy { get; set; }

    [ForeignKey("SettledBy")]
    [InverseProperty("TransactionAgingDetails")]
    public virtual Employee? SettledByNavigation { get; set; }

    [ForeignKey("TransactionAgingId")]
    [InverseProperty("TransactionAgingDetails")]
    public virtual TransactionAging? TransactionAging { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("TransactionAgingDetails")]
    public virtual SecurityUser? User { get; set; }
}
