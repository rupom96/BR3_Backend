using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class PostedTransaction
    {
        [Key]
        public long PostedTransactionId { get; set; }
        public Guid VoucherId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime Date { get; set; }
        public long AccountsId { get; set; }
        public double Amount { get; set; }
        [StringLength(6)]
        [Unicode(false)]
        public string BalanceType { get; set; } = null!;
        public long? BiznessEventId { get; set; }
        public long? SubeventId { get; set; }
        public long? BiznessEventTypeId { get; set; }
        public long CompanyId { get; set; }
        public double CurrencyRate { get; set; }
        public long LocationId { get; set; }
        public long EnteredBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime DateOfEntry { get; set; }
        public Guid? VoucherDetailId { get; set; }
    }
}
