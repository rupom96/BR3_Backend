using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models
{
	[Table("Voucher")]
	[Index("Approved", "CompanyId", "Date", Name = "APCD")]
	[Index("CompanyId", "VoucherNo", Name = "Ind")]
	[Index("VoucherNo", "Date", "LocationId", "CompanyId", Name = "Ind3")]
	[Index("Posted", "CompanyId", "Date", Name = "PADC")]
	[Index("Cancelled", "CompanyId", "Date", Name = "VCSA")]
	public partial class Voucher
	{
		[Key]
		public Guid VoucherId { get; set; }

		[StringLength(50)]
		public string? VoucherNo { get; set; } = null!;

		[Column(TypeName = "smalldatetime")]
		public DateTime Date { get; set; }

		[Column(TypeName = "ntext")]
		public string? Description { get; set; } = null!;

		public long PreparedBy { get; set; }

		public bool? Posted { get; set; }

		public long? PostedBy { get; set; }

		[Column(TypeName = "datetime")]
		public DateTime? PostingDate { get; set; }

		public bool? Cancelled { get; set; }

		[Column(TypeName = "datetime")]
		public DateTime? CancelledDate { get; set; }

		public long? CancelledBy { get; set; }

		public long LocationId { get; set; }

		public long CompanyId { get; set; }

		public long? ProjectId { get; set; }

		[StringLength(250)]
		[Unicode(false)]
		public string? ReferenceNo { get; set; }

		[StringLength(3)]
		[Unicode(false)]
		public string? VoucherType { get; set; } = null!;

		public double CurrencyRate { get; set; }

		public bool? Approved { get; set; }

		public long? ApprovedBy { get; set; }

		[Column(TypeName = "datetime")]
		public DateTime? ApprovedDate { get; set; }

		public Guid? AttachmentId { get; set; }

        public Guid? EarlierVoucherId { get; set; } = null!;

        public char? InterimClosed { get; set; } = null!;

        


        // [InverseProperty("Voucher")]
        public virtual ICollection<VoucherDetail> VoucherDetails { get; set; } = new List<VoucherDetail>();
	}
}