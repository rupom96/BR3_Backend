
using DAL.Models;
using DAL.VMModel;

namespace Service.IServices
{
    public interface IVoucherEdit_Svr
    {
        public IList<VoucherVMM>? GetVoucherNo(VoucherEdit_VM? Entty);
        public IList<VoucherVMM> GetVoucherNoColumnWiseEdit(VoucherEdit_VM? Entty);

        public int? ChangeVoucherAccountHeads(ChangeAccountHeads_VM? Entty);
        public int? ChangeVoucherAccountHeadsWithVoucherDetailId(ChangeAccountHeadsByVoucherDetail_VM? Entty);

        public IList<Account?> Get_AccountHeadsOfSomeVouchersAsync(VoucherVMMToFetchHeads? Entty);


        public IList<V_VoucherDetailRows_VM>? Get_DetailRowsByVoucherIds(VoucherVMMToFetchHeads? Entty);
        public IList<V_VoucherDetailRows_VM>? Get_DetailRowsByFilter(VoucherEdit_VM? Entty);

        public int? DeleteVoucherAccountHeads(VoucherWithUserInfo_VM Entty);

        public int? DeleteVoucherAccountHeadsByVoucherDetail(VoucherDetailWithUserInfo_VM Entty);

        public int? Delete_Voucher(VoucherEdit_VM? Entty);

        public int? Delete_VouchersByFilter(VoucherEdit_VM? Entty);



    }
}
