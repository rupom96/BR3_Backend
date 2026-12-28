using DAL.Models;
using DAL.VMModel;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    public interface IVoucher_Repo
    {
        IEnumerable<T?> Voucher_List<T>(T? Entty);
        int? Voucher_Insert<T>(T? Entty);
        public Voucher RowWithId(Voucher? Entity);

        IList<VoucherVMM> Voucher_ListWithDateJVtype(VoucherEdit_VM? Entty);

        public IList<VoucherPrevVouch_VM> GetPrevVouchNo(VoucherEdit_VM? Entity);
        public IList<VoucherPrevVouch_VM> GetPrevVouchNoWithLocation(VoucherEdit_VM? Entity);


        public int? Voucher_Update<T>(T? Entty);

        //public IList<Voucher> GetPrevVouchNo(VoucherEdit_VM? Entity);

        public int? PrevVoucher_InterimYesUpdate<T>(T? Entty);
        public IList<VoucherPosting_VM>? Get_VouchersForPosting(VoucherEdit_VM? Entity);
        public IList<VoucherPosting_VM>? Get_VoucherForPostingByVoucherNo(VoucherEdit_VM? Entity);


        public IList<VoucherPosting_VM>? Get_VouchersForApproval(VoucherEdit_VM? Entity);

        public IList<Voucher>? Get_VoucherTypes();
        public int? Voucher_Posting<T>(T? Entty);
        public int? Voucher_Approval<T>(T? Entty);
        public IList<VoucherPrevVouch_VM> Get_PostedVouchersNoInterim(VoucherSearch_VM? Entity);
        public IList<VoucherVMM> Voucher_ListWithDateJVtypeColumnWiseEdit(VoucherEdit_VM? Entty);
        public int? ChangeVoucherAccountHeads<T>(T? Entty);

        public IList<PostedTransaction_VM>? Get_VoucherInfoForPostedTrans_OnlyPreviouslyPosted(Voucher? Entity);
        public IList<VoucherVMM> Voucher_ListWithDateJVtypeNotApproved(VoucherEdit_VM? Entty);

        public int? DeleteVoucherByVoucherIds<T>(T? Entty);

        // Deletes every voucher matching the Voucher Edit filters in one batch. Returns the deleted count.
        public VoucherDeleteResult_VM? DeleteVouchersByFilter(VoucherEdit_VM? Entty, bool onlyNotApproved);


    }
}
