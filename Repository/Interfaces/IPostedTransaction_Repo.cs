using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    public interface IPostedTransaction_Repo
    {
        public int? PostedTransaction_Insert<T>(T? Entty);
        public int? PostedTransaction_Delete<T>(T? Entty);
        public int? PostedTransaction_DeleteByVoucherDetailId<T>(T? Entty);
        public int? PostedTransaction_UpdateByVoucherDetailId<T>(T? Entty);
        public int? PostedTransaction_DeleteByVoucherIds<T>(T? Entty);


    }
}
