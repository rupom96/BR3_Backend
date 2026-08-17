

using DAL.VMModel;

namespace Repository.VM_Interface
{
    public interface IVoucherFilter_VMR<T>
    {
        IEnumerable<T?> GetVoucherNo<T>(T? Entty);
        //public IList<VoucherPosting_VM>? Get_Vouchers(VoucherEdit_VM? Entty);

    }
}


