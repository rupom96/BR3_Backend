using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PaymentRequisitionDetail")]
public partial class PaymentRequisitionDetail
{
    [Key]
    public long PaymentRequisitionDetailId { get; set; }

    public long PaymentRequisitionId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string PurchaseNo { get; set; } = null!;

    public double? RequisitionAmount { get; set; }

    [ForeignKey("PaymentRequisitionId")]
    [InverseProperty("PaymentRequisitionDetails")]
    public virtual PaymentRequisition PaymentRequisition { get; set; } = null!;
}
