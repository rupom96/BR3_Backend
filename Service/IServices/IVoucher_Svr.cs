using DAL.Models;
using DAL.VMModel;
using System.Collections.Generic;

namespace Service.IServices
{
	public interface IVoucher_Svr
    {
        public IList<Brfeature> GetBrFeatures(Brfeature? Entity);

        public IEnumerable<T?> GetAccountHead<T>(T? Entty);

        public IEnumerable<T?> GetProject<T>(T? Entty);

        public IEnumerable<T?> GetControlAccount<T>(ControlAccount? Entty);
        public IEnumerable<T?> GetAllBuyerEmpSupLoc<T>(T? Entty);
        public VoucherAllTable_VM? GetVoucherAllInfo(VoucherAllTable_VM? Entity);


        public Task<Voucher_VM> PostVoucherAsync<T>(Voucher_VM? Entty);

        public Task<Voucher_VM> PostVoucherLCAsync<T>(Voucher_VM? Entty);
        public Task<Voucher_VM> PostVoucherEventAsync<T>(Voucher_VM? Entty);

        public Task<Voucher_VM> UpdateVoucherAsync<T>(Voucher_VM? Entty);

        //public IEnumerable<T?> GetCashBankIdentification<T>(CashAndBankIdentification? Entty);
        public CashAndBankIdentification? GetCashBankIdentification<T>(T? Entty);

        public IEnumerable<T?> GetHeadByIdentificationType<T>(T? Entty);

        public IList<CashAndBankIdentification?> GetCashBankRows(CashAndBankIdentification? Entity);
        public IList<Account> GetAccHeadCashBankBoth<T>(T? Entty);
        public IList<Account> HeadWithoutBankCash<T>(T? Entty);


        //public IList<Voucher> GetPrevVouchNo(VoucherEdit_VM? Entty);
        public IList<VoucherPrevVouch_VM> GetPrevVouchNo(VoucherEdit_VM? Entty);

        public VoucherAllTable_VM? PrevVouchfAllInfo4VouchAgVouch(VoucherAllTable_VM? Entity);
        public Voucher GetPrevVoucherNoById(Voucher? Entty);

        public IList<RequiredInputInfos_VM> GetAllInputSetByAccId(Account? Entty);
        public IList<PerInputInfo_VM> GetAllAutoCompOpts(IList<RequiredInputInfos_VM> jsonObj);

        public VoucherAllTable_VM? GetVoucherAllInfoFeatOn(VoucherAllTable_VM? Entity);

        public IList<VoucherPosting_VM>? Get_VouchersForPosting(VoucherEdit_VM entity);
        public IList<VoucherPosting_VM>? Get_VoucherForPostingByVoucherNo(VoucherEdit_VM entity);

        public IList<VoucherPosting_VM>? Get_VouchersForApproval(VoucherEdit_VM entity);

        public IList<Voucher>? Get_VoucherTypes();

        public Task<SendVouchers_VM> VoucherPostingAsync<T>(SendVouchers_VM? Entty);
        public Task<SendVouchers_VM> VoucherApprovalAsync<T>(SendVouchers_VM? Entty);

        public Task<SendVouchers_VM> VoucherPostingLCBr24Async<T>(SendVouchers_VM? Entty);

        public IList<PaymentMode>? Get_PaymentModeOpts(PaymentMode entity);
        public IList<PaymentMode>? Get_SubPaymentModeOpts(PaymentMode entity);

        public IList<ChequeDetail>? Get_AuthorizationNoOpts();

        public IList<VoucherPrevVouch_VM> Get_PostedVouchersNoInterim(VoucherSearch_VM? Entty);

        public IList<SP_GetPreferencesFromVoucherMatchingDetail_VM?> GetVoucherLCPreferenceFeatOn(SP_GetPreferencesFromVoucherMatchingDetail_VM? Entity);
        public IList<SP_GetPreferencesFromVoucherMatchingDetail_VM?> GetVoucherEventPreferenceFeatOn(SP_GetPreferencesFromVoucherMatchingDetail_VM? Entity);



    }
}
