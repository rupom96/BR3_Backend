using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CostSheet_CNF")]
public partial class CostSheetCnf
{
    [Key]
    [Column("CostSheetCNFId")]
    public long CostSheetCnfid { get; set; }

    public long CostSheetId { get; set; }

    [Column("CNFAgentId")]
    public long CnfagentId { get; set; }

    public double GodownRent { get; set; }

    public double Misc { get; set; }

    public double AgencyComm { get; set; }

    public double PortDamarage { get; set; }

    public double? ShippingBill { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? InvoiceNo { get; set; }

    [Column(TypeName = "date")]
    public DateTime? Date { get; set; }

    [Column("CNFAccountId")]
    public long? CnfaccountId { get; set; }

    [Column("CNFPaymentVoucherId")]
    public Guid? CnfpaymentVoucherId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("CnfaccountId")]
    [InverseProperty("CostSheetCnfs")]
    public virtual Account? Cnfaccount { get; set; }

    [ForeignKey("CnfagentId")]
    [InverseProperty("CostSheetCnfs")]
    public virtual AllCompany Cnfagent { get; set; } = null!;

    [ForeignKey("CnfpaymentVoucherId")]
    [InverseProperty("CostSheetCnfs")]
    public virtual Voucher? CnfpaymentVoucher { get; set; }

    [ForeignKey("CostSheetId")]
    [InverseProperty("CostSheetCnfs")]
    public virtual CostSheet CostSheet { get; set; } = null!;
}
