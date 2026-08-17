using DAL.Models;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    public interface IVoucherNo_Repo
    {
        public IEnumerable<T?> VoucherNo_List<T>(T? Entty);
        public int? VoucherNo_Insert<T>(T? Entty);

        public int? VoucherNo_Update<T>(T? Entty);

        public int? VoucherNo_Delete<T>(T? Entty);
    }
}
