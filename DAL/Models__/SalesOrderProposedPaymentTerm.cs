using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SalesOrder_ProposedPaymentTerms")]
public partial class SalesOrderProposedPaymentTerm
{
    [Key]
    public long SalesOrderProposedPaymentTermsId { get; set; }

    public Guid? SalesOrderId { get; set; }

    public long? PaymentModeId { get; set; }

    public double? Amount { get; set; }
}
