using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.VMModel
{
    public class V_VoucherDetailRows_VM
    {
        public Guid? VoucherDetailId { get; set; }
        public Guid? VoucherId { get; set; }
        public string? VoucherNo { get; set; }
        public DateTime? Date { get; set; }
        public long? AccountsId { get; set; }
        public string? AccountsName { get; set; }

        public long? AccGroupId { get; set; }
        public string? AccGroupName { get; set; }


        //rupom additionally added this to handle when voucher will get created, and posted after the creation automatically, balance type ta thaake accountTable ae, accountHead er shathe related
        public string? BalanceType { get; set; } = null!;
        public string? IdentificationType { get; set; } = null!;
        public long? ControlAccountId { get; set; }
        public string? ControlAccountName { get; set; }
        public long? ProjectId { get; set; }
        public string? ProjectCode { get; set; }
        public string? ProjectName { get; set; }
        public string? Particulars { get; set; }
        public double? Debit { get; set; }
        public double? Credit { get; set; }
        public long? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public long? SupplierId { get; set; }
        public string? SupplierName { get; set; }
        public long? LocationId { get; set; }
        public string? LocationName { get; set; }
        public long? BuyerId { get; set; }
        public string? BuyerName { get; set; }
        public long? BiznessEventTypeId { get; set; }
        public string? BiznessEventTypeName { get; set; }
        public long? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }

        public long? AccountsAnalysis1Id { get; set; }
        public string? AccountsAnalysis1Name { get; set; }
        public string? AccountsAnalysis1InputName { get; set; }

        public long? AccountsAnalysis2Id { get; set; }
        public string? AccountsAnalysis2Name { get; set; }
        public string? AccountsAnalysis2InputName { get; set; }

        public DateTime? DateOfEntry { get; set; }

        public long? CounterAccountsId { get; set; }

        public bool? Posted { get; set; }
        public bool? Cancelled { get; set; }


        

        public IList<RequiredInputInfos_VM>? NameClues { get; set; }
    }

}
