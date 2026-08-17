using DAL.Models;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    public interface IVoucherDetail_Repo
    {
        public IEnumerable<T?> VoucherDetail_List<T>(T? Entty);
        public int? VoucherDetail_Insert<T>(T? Entty);
        public IList<VoucherDetail> RowsWithVouchId(Voucher? Entty);
        public int? VoucherDetail_Update<T>(T? Entty);
        public int? VoucherDetail_Delete<T>(T? Entty);

        public IList<VoucherDetail> RowsWithAnalysisId(VoucherDetail? Entty);

        public int? VoucherDetail_InsertForLC<T>(T? Entty);

        public int? VoucherDetail_InsertForEvent<T>(T? Entty);

        public int? VoucherDetail_DeleteByVoucherIds<T>(T? Entty);

        public int? VoucherDetail_UpdateDebitCredit<T>(T? Entty);





    }
}
