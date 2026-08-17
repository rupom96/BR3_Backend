using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models
{
    [Table("Company")]
    public partial class Company
    {
        [Key]
        public long CompanyId { get; set; }

        [StringLength(50)]
        [Unicode(false)]
        public string? Code { get; set; }

        [StringLength(100)]
        [Unicode(false)]
        public string Name { get; set; } = null!;

        [StringLength(200)]
        [Unicode(false)]
        public string Address { get; set; } = null!;

        [StringLength(50)]
        [Unicode(false)]
        public string Phone { get; set; } = null!;

        [StringLength(30)]
        [Unicode(false)]
        public string? Fax { get; set; }

        [StringLength(50)]
        [Unicode(false)]
        public string Email { get; set; } = null!;

        [Column("URL")]
        [StringLength(50)]
        [Unicode(false)]
        public string? Url { get; set; }

        [StringLength(2)]
        [Unicode(false)]
        public string CurrencySign { get; set; } = null!;

        [StringLength(10)]
        [Unicode(false)]
        public string CurrencyFormat { get; set; } = null!;

        [StringLength(1)]
        [Unicode(false)]
        public string CommaSeparator { get; set; } = null!;

        [StringLength(1)]
        [Unicode(false)]
        public string? CostUpdated { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? LastClosing { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime OpeningDate { get; set; }

        [StringLength(2)]
        [Unicode(false)]
        public string BaseCurrency { get; set; } = null!;

        [StringLength(2)]
        [Unicode(false)]
        public string? SecondaryCurrency { get; set; }

        public double? ConversionRate { get; set; }

        [StringLength(1)]
        [Unicode(false)]
        public string? FinancialYear { get; set; }

        [StringLength(1)]
        [Unicode(false)]
        public string? BuyerUpdated { get; set; }

        [StringLength(1)]
        [Unicode(false)]
        public string? SupplierUpdated { get; set; }

        public long CountryId { get; set; }

        [Column(TypeName = "image")]
        public byte[]? CmpLogo { get; set; }

        [StringLength(50)]
        [Unicode(false)]
        public string? TimeZoneName { get; set; }

        [StringLength(50)]
        [Unicode(false)]
        public string? TimeZoneKey { get; set; }

        [Column("ParentCompanyYN")]
        [StringLength(1)]
        [Unicode(false)]
        public string ParentCompanyYn { get; set; } = null!;

        public long? ParentCompanyId { get; set; }

        [Column("TINNo")]
        [StringLength(100)]
        [Unicode(false)]
        public string? Tinno { get; set; }

        [StringLength(100)]
        [Unicode(false)]
        public string? TaxCircle { get; set; }

        [StringLength(100)]
        [Unicode(false)]
        public string? VatRegNo { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime DateOfEntry { get; set; }

        public long? EntryBy { get; set; }

        public long? LanguageId { get; set; }

        public string? CompanyLogo { get; set; }

        public double? OverDueInterestPerInvoiceMonthly { get; set; }

        public double? ChequeDishonorCharge { get; set; }

        [StringLength(200)]
        public string? NameBangla { get; set; }

        [StringLength(300)]
        public string? AddressBangla { get; set; }

        public long? BusinessTypeId { get; set; }

        [Column("IRCNo")]
        [StringLength(50)]
        [Unicode(false)]
        public string? Ircno { get; set; }

        [Column("BINNo")]
        [StringLength(50)]
        [Unicode(false)]
        public string? Binno { get; set; }

        [StringLength(500)]
        [Unicode(false)]
        public string? VatRatio { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? LastSafeMode { get; set; }

        public long? FinancialActivityId { get; set; }

        public long? FinancialSubActivityId { get; set; }
    }
}