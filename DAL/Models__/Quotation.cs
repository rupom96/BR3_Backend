using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Quotation")]
public partial class Quotation
{
    [Key]
    public long QuotationId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string QuotationNo { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string? CustomerName { get; set; }

    [Column("CPName")]
    [StringLength(30)]
    [Unicode(false)]
    public string Cpname { get; set; } = null!;

    [Column("CPDesignation")]
    [StringLength(30)]
    [Unicode(false)]
    public string? Cpdesignation { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Address1 { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Address2 { get; set; }

    [Column(TypeName = "date")]
    public DateTime Date { get; set; }

    public long PreparedBy { get; set; }

    public double? ServiceCharge { get; set; }

    public double? Commission { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    /// <summary>
    /// whther the quotation is for Products or Package; we are treating PC as a package 
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? ProductPackage { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("Quotations")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("Quotations")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("PreparedBy")]
    [InverseProperty("Quotations")]
    public virtual SecurityUser PreparedByNavigation { get; set; } = null!;

    [InverseProperty("Quotation")]
    public virtual ICollection<QuotationDetail> QuotationDetails { get; } = new List<QuotationDetail>();

    [InverseProperty("Quotation")]
    public virtual ICollection<SalesOrder> SalesOrders { get; } = new List<SalesOrder>();
}
