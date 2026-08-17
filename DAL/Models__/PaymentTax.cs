using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Payment_Tax")]
public partial class PaymentTax
{
    [Key]
    public long PaymentTaxId { get; set; }

    public long? PaymentId { get; set; }

    public long? TaxId { get; set; }

    public double? Amount { get; set; }

    public long? CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    public long? EntryBy { get; set; }

    [ForeignKey("PaymentId")]
    [InverseProperty("PaymentTaxes")]
    public virtual Payment? Payment { get; set; }

    [ForeignKey("TaxId")]
    [InverseProperty("PaymentTaxes")]
    public virtual Tax? Tax { get; set; }
}
