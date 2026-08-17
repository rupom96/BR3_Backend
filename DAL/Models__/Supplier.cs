using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Supplier")]
[Index("SupplierId", "GroupId", "Name", "LocationId", "CompanyId", "Active", Name = "NonClusteredIndex-20150531-140905")]
[Index("SupplierId", "GroupId", "Name", "CompanyName", Name = "NonClusteredIndex-20150531-140924")]
public partial class Supplier
{
    [Key]
    public long SupplierId { get; set; }

    public long GroupId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string Code { get; set; } = null!;

    [StringLength(5)]
    [Unicode(false)]
    public string Initial { get; set; } = null!;

    [StringLength(500)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [StringLength(500)]
    [Unicode(false)]
    public string? ContactPerson { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CompanyName { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? Designation { get; set; }

    public long? ProfessionId { get; set; }

    [StringLength(1000)]
    [Unicode(false)]
    public string? Address { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? BusinessAddress1 { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? BusinessAddress2 { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? PersonalAddress1 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PersonalAddress2 { get; set; }

    public long CountryId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Fax { get; set; }

    [StringLength(70)]
    [Unicode(false)]
    public string? Phone { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Email { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateofEntry { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? BusinessZip { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? PersonalZip { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? PersonalFax { get; set; }

    [StringLength(70)]
    [Unicode(false)]
    public string? PersonalPhone { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? PersonalEmail { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? BusinessMobile1 { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? BusinessMobile2 { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? BusinessMobile3 { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? PersonalMobile { get; set; }

    public long? PersonalCountryId { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Notes { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? OpeningDate { get; set; }

    public double? OpeningBalance { get; set; }

    public long LocationId { get; set; }

    public long CompanyId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Active { get; set; }

    public long EntryBy { get; set; }

    public long? AsCompanyId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? VatRegNo { get; set; }

    [Column("TIN")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Tin { get; set; }

    public long? ReferenceId { get; set; }

    public long? EmployeeId { get; set; }

    [InverseProperty("Supplier")]
    public virtual ICollection<AdjustmentRequisition> AdjustmentRequisitions { get; } = new List<AdjustmentRequisition>();

    [InverseProperty("Supplier")]
    public virtual ICollection<Adjustment> Adjustments { get; } = new List<Adjustment>();

    [InverseProperty("Vendor")]
    public virtual ICollection<Amc> Amcs { get; } = new List<Amc>();

    [ForeignKey("AsCompanyId")]
    [InverseProperty("SupplierAsCompanies")]
    public virtual Company? AsCompany { get; set; }

    [InverseProperty("Supplier")]
    public virtual ICollection<Buyer> Buyers { get; } = new List<Buyer>();

    [InverseProperty("Supplier")]
    public virtual ICollection<ChequeAwbpayment> ChequeAwbpayments { get; } = new List<ChequeAwbpayment>();

    [ForeignKey("CompanyId")]
    [InverseProperty("SupplierCompanies")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("CountryId")]
    [InverseProperty("SupplierCountries")]
    public virtual Country Country { get; set; } = null!;

    [InverseProperty("Supplier")]
    public virtual ICollection<CssheetDetail> CssheetDetails { get; } = new List<CssheetDetail>();

    [InverseProperty("Supplier")]
    public virtual ICollection<DebitNote> DebitNotes { get; } = new List<DebitNote>();

    [ForeignKey("EmployeeId")]
    [InverseProperty("Suppliers")]
    public virtual Employee? Employee { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("Suppliers")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [InverseProperty("Supplier")]
    public virtual ICollection<Grn> Grns { get; } = new List<Grn>();

    [ForeignKey("GroupId")]
    [InverseProperty("Suppliers")]
    public virtual SupplierGroup Group { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("Suppliers")]
    public virtual Location Location { get; set; } = null!;

    [InverseProperty("Supplier")]
    public virtual ICollection<LpurchaseIn> LpurchaseIns { get; } = new List<LpurchaseIn>();

    [InverseProperty("Supplier")]
    public virtual ICollection<PaymentRequisition> PaymentRequisitions { get; } = new List<PaymentRequisition>();

    [InverseProperty("Supplier")]
    public virtual ICollection<Payment> Payments { get; } = new List<Payment>();

    [ForeignKey("PersonalCountryId")]
    [InverseProperty("SupplierPersonalCountries")]
    public virtual Country? PersonalCountry { get; set; }

    [InverseProperty("Lcsupplier")]
    public virtual ICollection<Pinvoice> PinvoiceLcsuppliers { get; } = new List<Pinvoice>();

    [InverseProperty("Supplier")]
    public virtual ICollection<Pinvoice> PinvoiceSuppliers { get; } = new List<Pinvoice>();

    [InverseProperty("SpecificSupplier")]
    public virtual ICollection<PreImportInDetail> PreImportInDetails { get; } = new List<PreImportInDetail>();

    [InverseProperty("Lcsupplier")]
    public virtual ICollection<PreImportIn> PreImportInLcsuppliers { get; } = new List<PreImportIn>();

    [InverseProperty("Supplier")]
    public virtual ICollection<PreImportIn> PreImportInSuppliers { get; } = new List<PreImportIn>();

    [InverseProperty("Makers")]
    public virtual ICollection<ProductAdditional> ProductAdditionalMakers { get; } = new List<ProductAdditional>();

    [InverseProperty("PreferredSupplier")]
    public virtual ICollection<ProductAdditional> ProductAdditionalPreferredSuppliers { get; } = new List<ProductAdditional>();

    [ForeignKey("ProfessionId")]
    [InverseProperty("Suppliers")]
    public virtual Profession? Profession { get; set; }

    [InverseProperty("Lcsupplier")]
    public virtual ICollection<PurchaseOrder> PurchaseOrderLcsuppliers { get; } = new List<PurchaseOrder>();

    [InverseProperty("Supplier")]
    public virtual ICollection<PurchaseOrder> PurchaseOrderSuppliers { get; } = new List<PurchaseOrder>();

    [InverseProperty("Supplier")]
    public virtual ICollection<PurchaseReturn> PurchaseReturns { get; } = new List<PurchaseReturn>();

    [InverseProperty("Supplier")]
    public virtual ICollection<ReplacedProductInDetail> ReplacedProductInDetails { get; } = new List<ReplacedProductInDetail>();

    [InverseProperty("Supplier")]
    public virtual ICollection<ReplacedProductIn> ReplacedProductIns { get; } = new List<ReplacedProductIn>();

    [InverseProperty("Manufacturer")]
    public virtual ICollection<ReplacementOutDetail> ReplacementOutDetailManufacturers { get; } = new List<ReplacementOutDetail>();

    [InverseProperty("Supplier")]
    public virtual ICollection<ReplacementOutDetail> ReplacementOutDetailSuppliers { get; } = new List<ReplacementOutDetail>();

    [InverseProperty("Supplier")]
    public virtual ICollection<ReplacementOut> ReplacementOuts { get; } = new List<ReplacementOut>();

    [InverseProperty("Supplier")]
    public virtual ICollection<SupplierMonthlyBalance> SupplierMonthlyBalances { get; } = new List<SupplierMonthlyBalance>();

    [InverseProperty("Supplier")]
    public virtual ICollection<TransactionAging> TransactionAgings { get; } = new List<TransactionAging>();

    [InverseProperty("PurchaseFromNavigation")]
    public virtual ICollection<VehicleInformation> VehicleInformations { get; } = new List<VehicleInformation>();

    [InverseProperty("Supplier")]
    public virtual ICollection<VehicleRenewableCharge> VehicleRenewableCharges { get; } = new List<VehicleRenewableCharge>();
}
