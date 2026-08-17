using DAL.Models;
using DAL.VMModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.VM_Interface
{
    public interface IV_VoucherDetailRows_VMR
    {
        public IList<V_VoucherDetailRows_VM>? GetRowsByVoucherId(Voucher? Entity);
        public IList<V_VoucherDetailRows_VM>? GetRowsByPrevVoucherId(Voucher? Entity);
        public IList<V_VoucherDetailRows_VM>? GetCounterAccHeadDetails(V_VoucherDetailRows_VM? Entity);

        public IList<V_VoucherDetailRows_VM>? GetRowsByVoucherIds(VoucherVMMToFetchHeads? Entity);
        public IList<V_VoucherDetailRows_VM>? GetRowsByFilter(VoucherEdit_VM? Entity);
    }
}
