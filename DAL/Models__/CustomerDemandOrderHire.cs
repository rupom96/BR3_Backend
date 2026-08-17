using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CustomerDemandOrder_Hire")]
public partial class CustomerDemandOrderHire
{
    [Key]
    public long CustomerDemandOrderHireId { get; set; }

    public long CustomerDemandOrderId { get; set; }

    public double HireDays { get; set; }

    public int DownPaymentNo { get; set; }

    public double DownPayment { get; set; }

    public double InstallmentNo { get; set; }

    public double? ServiceChargeP { get; set; }

    public double? ServiceCharge { get; set; }

    public double? HireInterestP { get; set; }

    public double? HireInterest { get; set; }

    [Column(TypeName = "date")]
    public DateTime? InterestStartingDate { get; set; }

    public double CurrencyRate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("CustomerDemandOrderId")]
    [InverseProperty("CustomerDemandOrderHires")]
    public virtual CustomerDemandOrder CustomerDemandOrder { get; set; } = null!;
}
