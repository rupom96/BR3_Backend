using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models
{

    [Table("BiznessEventTypeDetail")]
    [Index("BiznessEventTypeId", "BiznessEventId", "EventInitial", "PaymentModeId", "GodownId", "LocationId", "CompanyId", "PriceTypeId", Name = "NonClusteredIndex-20190212-111716")]
    [Index("BiznessEventTypeDetailId", "BiznessEventTypeId", "BiznessEventId", "PaymentModeId", "LocationId", "CompanyId", Name = "NonClusteredIndex-20190212-111803")]
    public partial class BiznessEventTypeDetail
    {
        [Key]
        public long BiznessEventTypeDetailId { get; set; }
        public long BiznessEventTypeId { get; set; }
        public long BiznessEventId { get; set; }
        public string? EventInitial { get; set; }
        public string? EventNoFormat { get; set; }
        public string? VoucherInitial { get; set; }
        public string? VoucherNoFormat { get; set; }
        public long PaymentModeId { get; set; }
        public long? GodownId { get; set; }
        public long? VoucherMatchingId { get; set; }
        public DateTime DateOfEntry { get; set; }
        public long LocationId { get; set; }
        public long EnteredBy { get; set; }
        public long CompanyId { get; set; }
        public decimal? SequenceStartsFrom { get; set; }
        public long? PriceTypeId { get; set; }
        public long? DiscountTypeId { get; set; }
        public string? Positive_Negative { get; set; }
        public short DefaultUnitType { get; set; }
        public bool MultipleVoucher { get; set; }

    }
}