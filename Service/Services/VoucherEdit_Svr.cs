

using DAL.DBContext;
using DAL.Interfaces;
using DAL.Models;
using DAL.Repositories;
using DAL.VMModel;
using NPOI.SS.Formula.Functions;
using Repository.Interfaces;
using Repository.Repositories;
using Repository.VM_Interface;
using Repository.VM_Repositories;
using Service.Common_Service.IServices;
using Service.Common_Service.Services;
using Service.IServices;
using System;
using System.Globalization;

using System.IO;
using System.Linq;
using static Service.Common_Service.Enum_TypeData;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace Service.Services
{
    public class VoucherEdit_Svr : IVoucherEdit_Svr
    {
        #region "Constructor"

        private readonly DB_Context _context;
        //private readonly IAppRead_WriteDbConn<VoucherEdit_VM> AppRead_WriteDbConn;


        //private readonly IVoucherFilter_VMR _VoucherFilter_VMR;

        //public IVoucherFilter_VMR<VoucherEdit_VM> _VoucherFilter_VMR { get; private set; }
        private readonly Voucher_Repo _Voucher_Repo;
        private readonly IPostedTransaction_Repo _PostedTransaction_Repo;

        private readonly IAccount_Repo _Account_Repo;

        private readonly IV_VoucherDetailRows_VMR _V_VoucherDetailRows_VMR;

        private readonly IVoucherDetail_Repo _VoucherDetail_Repo;


        private readonly IBrfeature_Repo _Brfeature_Repo;






        public VoucherEdit_Svr(DB_Context context)
        {
            _context = context;
            //AppRead_WriteDbConn = new AppRead_WriteDbConn<VoucherEdit_VM>(context);
            //_VoucherFilter_VMR = new VoucherFilter_VMR<VoucherEdit_VM>(_context);
            _Voucher_Repo = new Voucher_Repo(context);
            _PostedTransaction_Repo = new PostedTransaction_Repo(context);
            _Account_Repo = new Account_Repo(context);
            _V_VoucherDetailRows_VMR = new V_VoucherDetailRows_VMR(context);
            _VoucherDetail_Repo = new VoucherDetail_Repo(context);
            _Brfeature_Repo = new Brfeature_Repo(context);

        }

        #endregion

        public IList<VoucherVMM> GetVoucherNo(VoucherEdit_VM? Entty)
        {
            //return _VoucherFilter_VMR.GetVoucherNo<T?>(Entty).AsEnumerable();

            var featureObj = new Brfeature();
            featureObj.CompanyId = Entty!.CompanyId;
            var featuresTemp = _Brfeature_Repo.GetBrFeatures(featureObj!)!;
            bool editPermissionOfPostedVouchersisAllowed = featuresTemp.Any(f => f.Name == "EditPermissionOfPostedVouchers" && f.IsAllowed == true);

            if (editPermissionOfPostedVouchersisAllowed)
            {
                return _Voucher_Repo.Voucher_ListWithDateJVtype(Entty!);
            }
            else
            {
                return _Voucher_Repo.Voucher_ListWithDateJVtypeNotApproved(Entty!);
            }


            //return _Voucher_Repo.Voucher_ListWithDateJVtype(Entty!);

        }

        public IList<VoucherVMM> GetVoucherNoColumnWiseEdit(VoucherEdit_VM? Entty)
        {
            //return _VoucherFilter_VMR.GetVoucherNo<T?>(Entty).AsEnumerable();
            return _Voucher_Repo.Voucher_ListWithDateJVtypeColumnWiseEdit(Entty!);

        }

        public IList<Account?> Get_AccountHeadsOfSomeVouchersAsync(VoucherVMMToFetchHeads? Entty)
        {
            //return _VoucherFilter_VMR.GetVoucherNo<T?>(Entty).AsEnumerable();


            return (IList<Account?>)_Account_Repo.Account_HeadsOfSomeVouchers(Entty!);

        }

        public IList<V_VoucherDetailRows_VM>? Get_DetailRowsByVoucherIds(VoucherVMMToFetchHeads? Entty)
        {
            //return _VoucherFilter_VMR.GetVoucherNo<T?>(Entty).AsEnumerable();


            return _V_VoucherDetailRows_VMR.GetRowsByVoucherIds(Entty!);

        }

        public IList<V_VoucherDetailRows_VM>? Get_DetailRowsByFilter(VoucherEdit_VM? Entty)
        {
            //return _VoucherFilter_VMR.GetVoucherNo<T?>(Entty).AsEnumerable();


            return _V_VoucherDetailRows_VMR.GetRowsByFilter(Entty!);

        }





        public double? GetAmountForInsertPostedTransationFromVoucher(string? BalanceType, double? Credit, double? Debit)
        {
            double? amount = 0;

            if (BalanceType == "Debit")
            {
                if (Debit != 0)
                {
                    amount = Debit;
                }
                else if (Credit != 0)
                {
                    amount = -(Credit);
                }
            }
            else if (BalanceType == "Credit")
            {
                if (Debit != 0)
                {
                    amount = -(Debit);
                }
                else if (Credit != 0)
                {
                    amount = Credit;
                }
            }
            return amount;
        }


        public int? ChangeVoucherAccountHeads(ChangeAccountHeads_VM? Entty)
        {
            //return _VoucherFilter_VMR.GetVoucherNo<T?>(Entty).AsEnumerable();


            var dt = _Voucher_Repo.ChangeVoucherAccountHeads(Entty!);


            List<Guid> voucherIdList = (Entty!.VoucherIds ?? string.Empty)
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => Guid.Parse(s.Trim()))
                .ToList();

            List<long> accountsIdsFromList = (Entty!.AccountsIdsFrom ?? string.Empty)
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => long.Parse(s.Trim()))
                .ToList();




            int PostedTransactionAssuarance = 0;
            int voucherTableUpdatePosting = 0;
            foreach (var row in voucherIdList)
            {

                Voucher tempVoucherObj = new Voucher();
                tempVoucherObj.VoucherId = row;

                //delete from postedTransaction 1st

                //delete postedTransactionRows of this voucher

                PostedTransaction_VM? tempObj = new PostedTransaction_VM();
                tempObj.VoucherId = row;

                int deletePostedTransactions_ = (int)_PostedTransaction_Repo.PostedTransaction_Delete(tempObj)!;

                //then again adding in postedTransaction


                IList<PostedTransaction_VM>? rowsToInsertPostTrans = _Voucher_Repo.Get_VoucherInfoForPostedTrans_OnlyPreviouslyPosted(tempVoucherObj);

                if (rowsToInsertPostTrans is not null && rowsToInsertPostTrans.Count() > 0)
                {

                    foreach (var perRow in rowsToInsertPostTrans!)
                    {
                        //jei accountsId gula change korte hobe oigula kortesi ei if taar moddhe
                        if (accountsIdsFromList.Contains((long)perRow!.AccountsId!))
                        {
                            perRow.AccountsId = Entty!.AccountsIdTo;
                            perRow.BalanceType = Entty!.AccountsIdToBalanceType;
                        }

                        perRow.Amount = GetAmountForInsertPostedTransationFromVoucher(perRow.BalanceType, perRow.Credit, perRow.Debit);
                        perRow.CompanyId = Entty!.UserInfos!.CompanyId;
                        perRow.EnteredBy = Entty!.UserInfos!.SecurityUserId;
                        perRow.DateOfEntry = DateTime.Now;

                        PostedTransactionAssuarance = (int)_PostedTransaction_Repo.PostedTransaction_Insert(perRow)!;
                        //RUPOM SHOULD START CODING HERE
                    }
                    tempVoucherObj.Posted = true;
                    tempVoucherObj.PostedBy = Entty!.UserInfos!.SecurityUserId;
                    tempVoucherObj.PostingDate = DateTime.Now;
                    voucherTableUpdatePosting = (int)_Voucher_Repo.Voucher_Posting(tempVoucherObj)!;

                }

            }

            return voucherTableUpdatePosting;

        }


        public int? ChangeVoucherAccountHeadsWithVoucherDetailId(ChangeAccountHeadsByVoucherDetail_VM? Entty)
        {

            int? updatePostedTransactions_ = 0;
            foreach (var row in Entty!.VoucherDetail!)
            {
                VoucherDetail? tempObjVouch = new VoucherDetail();
                tempObjVouch.VoucherDetailId= row.VoucherDetailId;
                tempObjVouch.AccountsId= (long)Entty.AccountsIdTo!;
                var dt = _Voucher_Repo.ChangeVoucherAccountHeadsByVoucherDetail(tempObjVouch!);

                PostedTransaction_VM? tempObj = new PostedTransaction_VM();
                tempObj.VoucherDetailId = row.VoucherDetailId;
                tempObj.Amount = GetAmountForInsertPostedTransationFromVoucher(row.BalanceType, row.Credit, row.Debit);
                tempObj.BalanceType = Entty!.AccountsIdToBalanceType!;
                tempObj.AccountsId = Entty!.AccountsIdTo;

                updatePostedTransactions_ = _PostedTransaction_Repo.PostedTransaction_UpdateByVoucherDetailId(tempObj);

            }

            return updatePostedTransactions_;

        }


        public int? DeleteVoucherAccountHeads(VoucherWithUserInfo_VM Entty)
        {


            int VoucherDetailS_ = 0;
            foreach (var perVoucher in Entty.Voucher)
            {
                //----[Fuctionalities for deleting PostedTransaction then again creating PostedTransaction if the voucher is already Posted, means if I am editing a posted voucher]----


                Voucher? tempVoucherObj = new Voucher();
                tempVoucherObj = _Voucher_Repo.RowWithId(perVoucher);
                perVoucher.Posted = tempVoucherObj.Posted;
                //uporer 3line e dekhtesi, jei voucher Update niye kaaj kortesi oita posted chilo kina

                if (perVoucher.Posted == true && perVoucher.VoucherDetails!.Count != 0)
                {

                    //delete postedTransactionRows of this voucher

                    PostedTransaction_VM? tempObj = new PostedTransaction_VM();
                    tempObj.VoucherId = perVoucher.VoucherId;

                    VoucherDetailS_ = (int)_PostedTransaction_Repo.PostedTransaction_Delete(tempObj)!;

                    //then, insert postedTransaction again
                    int PostedTransactionAssuarance = 0;
                    int voucherTableUpdatePosting = 0;

                    foreach (var perRow in perVoucher!.VoucherDetails)
                    {

                        if (!(perRow.VoucherDetailId != Guid.Empty && perRow.AccountsId == 0)) //maane aami to delete update create shob patahaisi, delete er row gula obviously baad jaabe in creating posted transaction
                        {
                            PostedTransaction_VM? rowsToInsertPostTrans = new PostedTransaction_VM();

                            rowsToInsertPostTrans.VoucherId = perVoucher.VoucherId;
                            rowsToInsertPostTrans.VoucherDetailId = perRow.VoucherDetailId;
                            rowsToInsertPostTrans.Date = tempVoucherObj.Date;
                            rowsToInsertPostTrans.AccountsId = perRow.AccountsId;
                            rowsToInsertPostTrans.Amount = GetAmountForInsertPostedTransationFromVoucher(perRow.BalanceType, perRow.Credit, perRow.Debit);
                            rowsToInsertPostTrans.BalanceType = perRow.BalanceType;
                            rowsToInsertPostTrans.CompanyId = Entty!.UserInfos!.CompanyId;
                            rowsToInsertPostTrans.EnteredBy = Entty!.UserInfos!.SecurityUserId;
                            rowsToInsertPostTrans.DateOfEntry = DateTime.Now;
                            rowsToInsertPostTrans.CurrencyRate = tempVoucherObj.CurrencyRate;
                            rowsToInsertPostTrans.LocationId = tempVoucherObj.LocationId;
                            PostedTransactionAssuarance = (int)_PostedTransaction_Repo.PostedTransaction_Insert(rowsToInsertPostTrans)!;

                        }

                    }
                    perVoucher.Posted = true;
                    perVoucher.PostedBy = Entty!.UserInfos!.SecurityUserId;
                    perVoucher.PostingDate = DateTime.Now;
                    voucherTableUpdatePosting = (int)_Voucher_Repo.Voucher_Posting(perVoucher)!;

                }

                //----[Fuctionalities for VoucherDetails update/delete/insert(edit aarki)]----
                if (perVoucher!.VoucherDetails!.Count != 0)
                {
                    foreach (var VoucherDetail_ in perVoucher!.VoucherDetails!)   //jodi voucher detail rows thake
                    {
                        if (VoucherDetail_.VoucherDetailId != Guid.Empty && VoucherDetail_.AccountsId != 0) //UPDATE
                        {
                            //update voucherDetailRow
                            VoucherDetailS_ = (int)_VoucherDetail_Repo.VoucherDetail_Update<VoucherDetail>(VoucherDetail_)!;
                        }
                        else if (VoucherDetail_.VoucherDetailId != Guid.Empty && VoucherDetail_.AccountsId == 0) //DELETE
                        {
                            //delete voucherDetailRow
                            VoucherDetailS_ = (int)_VoucherDetail_Repo.VoucherDetail_Delete<VoucherDetail>(VoucherDetail_)!;
                        }
                        //else if (VoucherDetail_.VoucherDetailId == Guid.Empty && VoucherDetail_.AccountsId != 0) //INSERT
                        //{
                        //    //insert voucherDetailRow
                        //    VoucherDetail_.VoucherDetailId = Guid.NewGuid();
                        //    VoucherDetail_.VoucherId = Entty.Voucher!.VoucherId;
                        //    VoucherDetail_.DateOfEntry = DateTime.Now;

                        //    int VoucherDetailS_ = (int)_VoucherDetail_Repo.VoucherDetail_Insert<VoucherDetail>(VoucherDetail_)!;
                        //}
                    }
                }


            }

            return VoucherDetailS_;
        }


        public int? DeleteVoucherAccountHeadsByVoucherDetail(VoucherDetailWithUserInfo_VM Entty)
        {

            int? deletePostedTransactions_ = 0;
            int? deleteVoucherDetail = 0;
            foreach (var row in Entty!.VoucherDetail!)
            {

                if (row.VoucherDetailId != Guid.Empty && row.AccountsId != 0) //UPDATE
                {
                    //update postedTransaction

                    PostedTransaction_VM? tempObj = new PostedTransaction_VM();

                    tempObj.AccountsId = row.AccountsId;
                    tempObj.Amount = GetAmountForInsertPostedTransationFromVoucher(row.BalanceType, row.Credit, row.Debit);
                    tempObj.BalanceType = row.BalanceType;
                    tempObj.VoucherDetailId= row.VoucherDetailId;

                    int? postedTransactionUpdateByVoucherDetail = _PostedTransaction_Repo.PostedTransaction_UpdateByVoucherDetailId(tempObj);
                    //update voucherDetailRow
                    VoucherDetail? tempObjVoucherDetail = new VoucherDetail();
                    tempObjVoucherDetail.VoucherDetailId = row.VoucherDetailId;
                    tempObjVoucherDetail.Debit= row.Debit;
                    tempObjVoucherDetail.Credit= row.Credit;
                    int? updateVoucherDetailS_ = _VoucherDetail_Repo.VoucherDetail_UpdateDebitCredit(tempObjVoucherDetail);
                }
                else if (row.VoucherDetailId != Guid.Empty && row.AccountsId == 0) //DELETE
                {
                    PostedTransaction_VM? tempObj = new PostedTransaction_VM();
                    tempObj.VoucherDetailId = row.VoucherDetailId;

                    deletePostedTransactions_ = (int)_PostedTransaction_Repo.PostedTransaction_DeleteByVoucherDetailId(tempObj)!;


                    VoucherDetail? tempObjVoucherDetail = new VoucherDetail();
                    tempObjVoucherDetail.VoucherDetailId = row.VoucherDetailId;

                    deleteVoucherDetail = _VoucherDetail_Repo.VoucherDetail_Delete(tempObjVoucherDetail);

                }

                

            }

            if (!string.IsNullOrWhiteSpace(Entty.VoucherIdsToDelete))
            {
                List<Guid> voucherIdsToDelete = Entty.VoucherIdsToDelete
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => Guid.Parse(s.Trim()))
                    .ToList();

                // Dapper expands the list into IN (@VoucherIds1, @VoucherIds2, ...) -> exact
                // cardinality + parameterized -> index seek on VoucherId (not a full scan).
                var idsParam = new { VoucherIds = voucherIdsToDelete };

                int? deletePostedTransTemp = _PostedTransaction_Repo.PostedTransaction_DeleteByVoucherIds(idsParam);
                int? deleteVoucherDetailTemp = _VoucherDetail_Repo.VoucherDetail_DeleteByVoucherIds(idsParam);
                int? deleteVoucherTemp = _Voucher_Repo.DeleteVoucherByVoucherIds(idsParam);
            }

            return deletePostedTransactions_;
        }


        public int? Delete_VouchersByFilter(VoucherEdit_VM? Entty)
        {
            if (Entty == null || Entty.CompanyId == null || Entty.DateFrom == null || Entty.DateTo == null)
            {
                throw new ArgumentException("CompanyId, DateFrom and DateTo are required.");
            }

            if (Entty.DateFrom > Entty.DateTo)
            {
                throw new ArgumentException("DateFrom cannot be after DateTo.");
            }

            // 0 / missing --> no accounts head filter (same rule as Get_VoucherNo)
            Entty.AccountsId = (Entty.AccountsId.HasValue && Entty.AccountsId.Value > 0) ? Entty.AccountsId : null;

            // Same rule as the dropdown list (Get_VoucherNo), so "All" deletes exactly what the list shows.
            var featureObj = new Brfeature { CompanyId = Entty.CompanyId };
            var features = _Brfeature_Repo.GetBrFeatures(featureObj)!;
            bool editPermissionAllowed = features.Any(f => f.Name == "EditPermissionOfPostedVouchers" && f.IsAllowed == true);

            var result = _Voucher_Repo.DeleteVouchersByFilter(Entty, !editPermissionAllowed);
            return result?.DeletedCount ?? 0;
        }

        public int? Delete_Voucher(VoucherEdit_VM? Entty)
        {
            // delete children first (PostedTransaction, VoucherDetail), parent (Voucher) last.
            // Controller wraps this in a TransactionScope -> all three commit or none.
            // Prefer VoucherIds (bulk); fall back to single VoucherId for older callers.
            List<Guid> ids = Entty?.VoucherIds?
                .Where(id => id != Guid.Empty)
                .Distinct()
                .ToList()
                ?? new List<Guid>();

            if (ids.Count == 0 && Entty?.VoucherId is Guid singleId && singleId != Guid.Empty)
            {
                ids.Add(singleId);
            }

            if (ids.Count == 0)
            {
                return 0;
            }

            var idsParam = new { VoucherIds = ids };

            _PostedTransaction_Repo.PostedTransaction_DeleteByVoucherIds(idsParam);
            _VoucherDetail_Repo.VoucherDetail_DeleteByVoucherIds(idsParam);
            int? deleteVoucher = _Voucher_Repo.DeleteVoucherByVoucherIds(idsParam);

            return deleteVoucher;
        }

    }
}
