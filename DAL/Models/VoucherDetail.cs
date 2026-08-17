using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DAL.Models
{
    [Table("VoucherDetail")]
    [Index("VoucherId", "AccountsId", Name = "Ind5")]
    [Index("AccountsId", Name = "vcc")]
    [Index("VoucherId", "VoucherDetailId", "AccountsId", Name = "vvvv")]
    public partial class VoucherDetail
    {
        [Key]
        public Guid VoucherDetailId { get; set; }

        public Guid VoucherId { get; set; }

        public long? BiznessEventId { get; set; }

        public long? SubeventId { get; set; }

        public long? BiznessEventTypeId { get; set; }

        [StringLength(5000)]
        [Unicode(false)]
        public string? Particulars { get; set; }

        public long AccountsId { get; set; }

        public double Debit { get; set; }

        public double Credit { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime DateOfEntry { get; set; }

        public long? ProjectId { get; set; }

        [StringLength(1)]
        [Unicode(false)]
        public string? AccountsAnalysis { get; set; }

        //  public byte[]? Attachment { get; set; }

        [StringLength(300)]
        [Unicode(false)]
        public string? FilePath { get; set; }

        public int? VoucherDetailOrderBy { get; set; }

        public int? EmployeeId { get; set; }

        public int? BuyerId { get; set; }

        public int? SupplierId { get; set; }

        public int? LocationId { get; set; }

        public int? DepartmentId { get; set; }

        public int? AccountsAnalysis1 { get; set; }

        public int? AccountsAnalysis2 { get; set; }

        //rupom additionally added this to handle dynamic event's(lc, tender) voucher creation
        public string? BiznessEventName { get; set; }


        //rupom additionally added this to handle when voucher will get created, and posted after the creation automatically, balance type ta thaake accountTable ae, accountHead er shathe related
        public string? BalanceType { get; set; } = null!;

    }
}