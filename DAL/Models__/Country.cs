using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Country")]
public partial class Country
{
    [Key]
    public long CountryId { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? Code { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long? EntryBy { get; set; }

    [InverseProperty("Country")]
    public virtual ICollection<AllCompany> AllCompanies { get; } = new List<AllCompany>();

    [InverseProperty("Country")]
    public virtual ICollection<Bank> Banks { get; } = new List<Bank>();

    [InverseProperty("Country")]
    public virtual ICollection<Bearer> Bearers { get; } = new List<Bearer>();

    [InverseProperty("Country")]
    public virtual ICollection<BuyerBusiness> BuyerBusinesses { get; } = new List<BuyerBusiness>();

    [InverseProperty("Country")]
    public virtual ICollection<BuyerPersonal> BuyerPersonals { get; } = new List<BuyerPersonal>();

    [InverseProperty("Country")]
    public virtual ICollection<Company> Companies { get; } = new List<Company>();

    [ForeignKey("EntryBy")]
    [InverseProperty("Countries")]
    public virtual SecurityUser? EntryByNavigation { get; set; }

    [InverseProperty("Country")]
    public virtual ICollection<IndentNo> IndentNos { get; } = new List<IndentNo>();

    [InverseProperty("Country")]
    public virtual ICollection<InvoiceNo> InvoiceNos { get; } = new List<InvoiceNo>();

    [InverseProperty("PortCountry")]
    public virtual ICollection<PortInformation> PortInformations { get; } = new List<PortInformation>();

    [InverseProperty("CountryofOrigion")]
    public virtual ICollection<ProductAdditional> ProductAdditionals { get; } = new List<ProductAdditional>();

    [InverseProperty("Country")]
    public virtual ICollection<SalesOrderNo> SalesOrderNos { get; } = new List<SalesOrderNo>();

    [InverseProperty("Country")]
    public virtual ICollection<StockTransferInvoiceNo> StockTransferInvoiceNos { get; } = new List<StockTransferInvoiceNo>();

    [InverseProperty("Country")]
    public virtual ICollection<Supplier> SupplierCountries { get; } = new List<Supplier>();

    [InverseProperty("PersonalCountry")]
    public virtual ICollection<Supplier> SupplierPersonalCountries { get; } = new List<Supplier>();

    [InverseProperty("Country")]
    public virtual ICollection<SurveyNo> SurveyNos { get; } = new List<SurveyNo>();
}
