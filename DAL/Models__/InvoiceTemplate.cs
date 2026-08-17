using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("InvoiceTemplate")]
public partial class InvoiceTemplate
{
    [Key]
    public long InvoiceTemplateId { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string TemplateName { get; set; } = null!;

    public long? BuyerId { get; set; }

    public long? BuyerLedgerGroupId { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("InvoiceTemplates")]
    public virtual Buyer? Buyer { get; set; }

    [ForeignKey("BuyerLedgerGroupId")]
    [InverseProperty("InvoiceTemplates")]
    public virtual BuyerLedgerGroup? BuyerLedgerGroup { get; set; }
}
