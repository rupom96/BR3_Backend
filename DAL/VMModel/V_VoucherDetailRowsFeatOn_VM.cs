using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.VMModel
{
    public class V_VoucherDetailRowsFeatOn_VM
    {
        public Guid? VoucherDetailId { get; set; }
        public Guid? VoucherId { get; set; }
        public string? VoucherNo { get; set; }
        public long? AccountsId { get; set; }
        public string? AccountsName { get; set; }
        public long? ControlAccountId { get; set; }
        public string? ControlAccountName { get; set; }
        public long? ProjectId { get; set; }
        public string? ProjectCode { get; set; }
        public string? ProjectName { get; set; }
        public string? Particulars { get; set; }
        public int? Debit { get; set; }
        public int? Credit { get; set; }
        public long? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public long? SupplierId { get; set; }
        public string? SupplierName { get; set; }
        public long? LocationId { get; set; }
        public string? LocationName { get; set; }
        public long? BuyerId { get; set; }
        public string? BuyerName { get; set; }

        public long? AccountsAnalysis1Id { get; set; }
        public long? AccountsAnalysis1Name { get; set; }
        public long? AccountsAnalysis1InputName { get; set; }


        public string? AccountsAnalysis2Name { get; set; }
        public long? AccountsAnalysis2Id { get; set; }
        public long? AccountsAnalysis2InputName { get; set; }

        public DateTime? DateOfEntry { get; set; }

    }
}
