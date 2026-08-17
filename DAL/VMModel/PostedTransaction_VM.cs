using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.VMModel
{
    public class PostedTransaction_VM
    {

        public long? PostedTransactionId { get; set; }
        public Guid? VoucherId { get; set; }
        public Guid? VoucherDetailId { get; set; }
        public DateTime? Date { get; set; }
        public long? AccountsId { get; set; }
        public double? Amount { get; set; }

        public string? BalanceType { get; set; } = null!;

        public long? CompanyId { get; set; }
        public double? CurrencyRate { get; set; }
        public long? LocationId { get; set; }
        public long? EnteredBy { get; set; }
        public DateTime? DateOfEntry { get; set; }
        public double? Credit { get; set; }
        public double? Debit { get; set; }


    }
}
