using DAL.DBContext;
using DAL.Interfaces;
using DAL.Models;
using DAL.Repositories;
using DAL.VMModel;
using NPOI.POIFS.Properties;
using NPOI.SS.Formula.Functions;
using Repository.Interfaces;
using System;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Repository.Repositories
{
    public class Voucher_Repo : GenericRepository<Voucher>, IVoucher_Repo
    {
        #region "Constructor"
        private new readonly DB_Context _context;
        private readonly IAppRead_WriteDbConn<Voucher> AppRead_WriteDbConn;
        private readonly IAppRead_WriteDbConn<VoucherVMM> AppRead_WriteDbConns;

        private readonly IAppRead_WriteDbConn<VoucherPrevVouch_VM> AppRead_WriteDbConnPrevVouchNo;
        private readonly IAppRead_WriteDbConn<VoucherPosting_VM> AppRead_WriteDbConnVoucherPosting;
        private readonly IAppRead_WriteDbConn<PostedTransaction_VM> AppRead_WriteDbConnPostTrans;

        private readonly IAppRead_WriteDbConn<ChangeAccountHeads_VM> AppRead_WriteDbConnChangeAccHeads;
        private readonly IAppRead_WriteDbConn<VoucherDeleteResult_VM> AppRead_WriteDbConnDeleteResult;




        public Voucher_Repo(DB_Context context) : base(context)
        {
            _context = context;
            AppRead_WriteDbConn = new AppRead_WriteDbConn<Voucher>(_context);
            AppRead_WriteDbConns = new AppRead_WriteDbConn<VoucherVMM>(_context);
            AppRead_WriteDbConnPrevVouchNo = new AppRead_WriteDbConn<VoucherPrevVouch_VM>(_context);
            AppRead_WriteDbConnVoucherPosting = new AppRead_WriteDbConn<VoucherPosting_VM>(_context);
            AppRead_WriteDbConnPostTrans = new AppRead_WriteDbConn<PostedTransaction_VM>(_context);
            AppRead_WriteDbConnChangeAccHeads = new AppRead_WriteDbConn<ChangeAccountHeads_VM>(_context);
            AppRead_WriteDbConnDeleteResult = new AppRead_WriteDbConn<VoucherDeleteResult_VM>(_context);

            // Connection = new SqlConnection(_context.Database.GetDbConnection().ConnectionString)!;
        }
        #endregion

        private string sql = "";



        public IEnumerable<T?> Voucher_List<T>(T? Entty)
        {
            try
            {
                sql = @"SELECT * FROM Voucher";
                return (IEnumerable<T?>)AppRead_WriteDbConn.Query(sql, Entty!);
            }
            catch (Exception)
            {
                throw;
            }

        }


        public IList<VoucherVMM> Voucher_ListWithDateJVtype(VoucherEdit_VM? Entty)
        //"JV,CV,DV" ---> 'JV', 'CV', 'DV'
        {
            try
            {
                //sql = @"select VoucherNo,VoucherId from Voucher where (@VoucherType = 'All' OR @VoucherType = '' OR (VoucherType = @VoucherType)) and CompanyId=@CompanyId and LocationId=@LocationId and (Approved IS NULL or Approved = 0) and (Cancelled IS NULL or Cancelled = 0) and Date Between @DateFrom and @DateTo ORDER BY Date DESC;";

                sql = @"select VoucherNo,VoucherId from Voucher where (@VoucherType = 'All' OR @VoucherType = '' OR (VoucherType = @VoucherType)) and CompanyId=@CompanyId and (Cancelled IS NULL or Cancelled = 0) and (@AccountsId IS NULL OR @AccountsId = 0 OR EXISTS (SELECT 1 FROM VoucherDetail vd WHERE vd.VoucherId = Voucher.VoucherId AND vd.AccountsId = @AccountsId)) and Date Between @DateFrom and @DateTo ORDER BY Date DESC;";
                //sql = @"select VoucherNo,VoucherId from Voucher where (@VoucherType = 'All' OR @VoucherType = '' 
                //        OR VoucherType IN (
                //              SELECT LTRIM(RTRIM(T.C.value('.', 'nvarchar(100)')))
                //              FROM (SELECT CAST('<x>' + REPLACE(@VoucherType, ',', '</x><x>') + '</x>' AS xml) AS X) V
                //              CROSS APPLY V.X.nodes('/x') AS T(C)
                //             ))
                //        and Date Between @DateFrom and @DateTo 
                //        Order By Date DESC;";

                return (IList<VoucherVMM>)AppRead_WriteDbConns.Query(sql, param: Entty!);



            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IList<VoucherVMM> Voucher_ListWithDateJVtypeNotApproved(VoucherEdit_VM? Entty)
        //"JV,CV,DV" ---> 'JV', 'CV', 'DV'
        {
            try
            {
                sql = @"select VoucherNo,VoucherId from Voucher where (@VoucherType = 'All' OR @VoucherType = '' OR (VoucherType = @VoucherType)) and CompanyId=@CompanyId and (Approved IS NULL or Approved = 0) and (Cancelled IS NULL or Cancelled = 0) and (@AccountsId IS NULL OR @AccountsId = 0 OR EXISTS (SELECT 1 FROM VoucherDetail vd WHERE vd.VoucherId = Voucher.VoucherId AND vd.AccountsId = @AccountsId)) and Date Between @DateFrom and @DateTo ORDER BY Date DESC;";

                //sql = @"select VoucherNo,VoucherId from Voucher where (@VoucherType = 'All' OR @VoucherType = '' OR (VoucherType = @VoucherType)) and CompanyId=@CompanyId and LocationId=@LocationId and (Cancelled IS NULL or Cancelled = 0) and Date Between @DateFrom and @DateTo ORDER BY Date DESC;";

                //sql = @"select VoucherNo,VoucherId from Voucher where (@VoucherType = 'All' OR @VoucherType = '' 
                //        OR VoucherType IN (
                //              SELECT LTRIM(RTRIM(T.C.value('.', 'nvarchar(100)')))
                //              FROM (SELECT CAST('<x>' + REPLACE(@VoucherType, ',', '</x><x>') + '</x>' AS xml) AS X) V
                //              CROSS APPLY V.X.nodes('/x') AS T(C)
                //             ))
                //        and Date Between @DateFrom and @DateTo 
                //        Order By Date DESC;";

                return (IList<VoucherVMM>)AppRead_WriteDbConns.Query(sql, param: Entty!);



            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public IList<VoucherVMM> Voucher_ListWithDateJVtypeColumnWiseEdit(VoucherEdit_VM? Entty)
        //"JV,CV,DV" ---> 'JV', 'CV', 'DV'
        {
            try
            {
                //sql = @"select VoucherNo,VoucherId from Voucher where (@VoucherType = 'All' OR @VoucherType = '' OR (VoucherType = @VoucherType)) and CompanyId=@CompanyId and LocationId=@LocationId and (Approved IS NULL or Approved = 0) and (Cancelled IS NULL or Cancelled = 0) and Date Between @DateFrom and @DateTo ORDER BY Date DESC;";

                //sql = @"select VoucherNo,VoucherId from Voucher where (@VoucherType = 'All' OR @VoucherType = '' OR (VoucherType = @VoucherType)) and CompanyId=@CompanyId and LocationId=@LocationId and (Cancelled IS NULL or Cancelled = 0) and Date Between @DateFrom and @DateTo ORDER BY Date DESC;";

                //sql = @"select VoucherNo,VoucherId from Voucher where (@VoucherType = 'All' OR @VoucherType = '' 
                //        OR VoucherType IN (
                //              SELECT LTRIM(RTRIM(T.C.value('.', 'nvarchar(100)')))
                //              FROM (SELECT CAST('<x>' + REPLACE(@VoucherType, ',', '</x><x>') + '</x>' AS xml) AS X) V
                //              CROSS APPLY V.X.nodes('/x') AS T(C)
                //             ))
                //        and Date Between @DateFrom and @DateTo 
                //        Order By Date DESC;";

                sql = @"select DISTINCT Voucher.VoucherNo,VoucherDetail.VoucherId, Voucher.Date from Voucher left join VoucherDetail on Voucher.VoucherId=VoucherDetail.VoucherId where

						(@VoucherType = 'All' OR @VoucherType = '' 
                        OR Voucher.VoucherType IN (
                              SELECT LTRIM(RTRIM(T.C.value('.', 'nvarchar(100)')))
                              FROM (SELECT CAST('<x>' + REPLACE(@VoucherType, ',', '</x><x>') + '</x>' AS xml) AS X) V
                              CROSS APPLY V.X.nodes('/x') AS T(C)
                             ))
						AND (@AccountsIds = 'All' OR @AccountsIds = '' 
                        OR VoucherDetail.AccountsId
						IN (
                              SELECT LTRIM(RTRIM(T.C.value('.', 'nvarchar(100)')))
                              FROM (SELECT CAST('<x>' + REPLACE(@AccountsIds, ',', '</x><x>') + '</x>' AS xml) AS X) V
                              CROSS APPLY V.X.nodes('/x') AS T(C)
                             ))
                        and Voucher.Date Between @DateFrom and @DateTo 
                        Order By Voucher.Date DESC;";

                return (IList<VoucherVMM>)AppRead_WriteDbConns.Query(sql, param: Entty!);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public Voucher RowWithId(Voucher? Entity)
        {
            try
            {
                sql = @"select * from Voucher where VoucherId=@VoucherId";
                return AppRead_WriteDbConn.QuerySingle(sql, Entity!)!;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IList<VoucherPrevVouch_VM> GetPrevVouchNo(VoucherEdit_VM? Entity)
        {
            try
            {

                //sql = @"SELECT DISTINCT dbo.Voucher.VoucherId, dbo.Voucher.VoucherNo
                //  FROM dbo.VoucherAgainstVoucherTemplate LEFT OUTER JOIN
                //  dbo.VoucherDetail ON dbo.VoucherAgainstVoucherTemplate.AccountsId = dbo.VoucherDetail.AccountsId LEFT OUTER JOIN
                //  dbo.Voucher ON dbo.VoucherDetail.VoucherId = dbo.Voucher.VoucherId
                //  WHERE (dbo.VoucherDetail.AccountsId IS NOT NULL) AND (dbo.Voucher.EarlierVoucherId IS NULL) AND (dbo.Voucher.InterimClosed <> 'Y') OR
                //  (dbo.Voucher.InterimClosed IS NULL) AND (dbo.Voucher.CompanyId = @CompanyId) AND (dbo.Voucher.LocationId = @LocationId) AND (dbo.Voucher.Approved = 1) AND (dbo.Voucher.Posted = 1) AND (dbo.Voucher.Date BETWEEN @DateFrom AND 
                //  @DateTo)";

                //sql = @"SELECT DISTINCT dbo.Voucher.VoucherId, dbo.Voucher.VoucherNo, dbo.Voucher.Date
                //        FROM     dbo.VoucherAgainstVoucherTemplate LEFT OUTER JOIN
                //                          dbo.VoucherDetail ON dbo.VoucherAgainstVoucherTemplate.AccountsId = dbo.VoucherDetail.AccountsId LEFT OUTER JOIN
                //                          dbo.Voucher ON dbo.VoucherDetail.VoucherId = dbo.Voucher.VoucherId
                //        WHERE  (dbo.VoucherDetail.AccountsId IS NOT NULL) AND (dbo.Voucher.InterimClosed <> 'Y') OR
                //                          (dbo.Voucher.InterimClosed IS NULL) AND (dbo.Voucher.Date BETWEEN @DateFrom AND 
                //                          @DateTo) AND (dbo.Voucher.Approved = 1) AND (dbo.Voucher.Posted = 1) AND (dbo.Voucher.CompanyId = @CompanyId)
                //        ORDER BY dbo.Voucher.Date DESC, dbo.Voucher.VoucherNo";

                sql = @"SELECT dbo.Voucher.VoucherId, dbo.Voucher.VoucherNo, dbo.Voucher.Description, dbo.Buyer.Name AS BuyerName, dbo.Buyer.Phone AS BuyerPhone, dbo.PaymentMode.Name AS CollectionMode, 
                                          dbo.Collection.CollectedAmount, dbo.Collection.Remarks, dbo.Location.Name AS Location
                        FROM     dbo.Voucher LEFT OUTER JOIN
                                          dbo.Buyer RIGHT OUTER JOIN
                                          dbo.Location RIGHT OUTER JOIN
                                          dbo.PaymentMode RIGHT OUTER JOIN
                                          dbo.Collection ON dbo.PaymentMode.PaymentModeId = dbo.Collection.CollectionModeId ON dbo.Location.LocationId = dbo.Collection.LocationId ON dbo.Buyer.BuyerId = dbo.Collection.BuyerId ON 
                                          dbo.Voucher.VoucherId = dbo.Collection.VoucherId RIGHT OUTER JOIN
                                          dbo.VoucherAgainstVoucherTemplate LEFT OUTER JOIN
                                          dbo.VoucherDetail ON dbo.VoucherAgainstVoucherTemplate.AccountsId = dbo.VoucherDetail.AccountsId ON dbo.Voucher.VoucherId = dbo.VoucherDetail.VoucherId
                        WHERE  (dbo.VoucherDetail.AccountsId IS NOT NULL) AND (dbo.Voucher.InterimClosed <> 'Y' OR
                                          dbo.Voucher.InterimClosed IS NULL) AND (dbo.Voucher.Date BETWEEN @DateFrom AND @DateTo) AND (dbo.Voucher.Approved = 1) AND (dbo.Voucher.Posted = 1) AND (dbo.Voucher.CompanyId = @CompanyId)
                        ORDER BY dbo.Voucher.Date DESC, dbo.Voucher.VoucherNo";

                return (IList<VoucherPrevVouch_VM>)AppRead_WriteDbConnPrevVouchNo.Query(sql, Entity!)!;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IList<VoucherPrevVouch_VM> GetPrevVouchNoWithLocation(VoucherEdit_VM? Entity)
        {
            try
            {

                sql = @"SELECT dbo.Voucher.VoucherId, dbo.Voucher.VoucherNo, dbo.Voucher.Description, dbo.Buyer.Name AS BuyerName, dbo.Buyer.Phone AS BuyerPhone, dbo.PaymentMode.Name AS CollectionMode, 
                                          dbo.Collection.CollectedAmount, dbo.Collection.Remarks, dbo.Location.Name AS Location
                        FROM     dbo.Voucher LEFT OUTER JOIN
                                          dbo.Buyer RIGHT OUTER JOIN
                                          dbo.Location RIGHT OUTER JOIN
                                          dbo.PaymentMode RIGHT OUTER JOIN
                                          dbo.Collection ON dbo.PaymentMode.PaymentModeId = dbo.Collection.CollectionModeId ON dbo.Location.LocationId = dbo.Collection.LocationId ON dbo.Buyer.BuyerId = dbo.Collection.BuyerId ON 
                                          dbo.Voucher.VoucherId = dbo.Collection.VoucherId RIGHT OUTER JOIN
                                          dbo.VoucherAgainstVoucherTemplate LEFT OUTER JOIN
                                          dbo.VoucherDetail ON dbo.VoucherAgainstVoucherTemplate.AccountsId = dbo.VoucherDetail.AccountsId ON dbo.Voucher.VoucherId = dbo.VoucherDetail.VoucherId
                        WHERE  (dbo.VoucherDetail.AccountsId IS NOT NULL) AND (dbo.Voucher.InterimClosed <> 'Y' OR
                                          dbo.Voucher.InterimClosed IS NULL) AND (dbo.Voucher.Date BETWEEN @DateFrom AND @DateTo) AND (dbo.Voucher.Approved = 1) AND (dbo.Voucher.Posted = 1) AND (dbo.Voucher.CompanyId = @CompanyId) AND (dbo.Collection.LocationId = @LocationId) 
                        ORDER BY dbo.Voucher.Date DESC, dbo.Voucher.VoucherNo";

                return (IList<VoucherPrevVouch_VM>)AppRead_WriteDbConnPrevVouchNo.Query(sql, Entity!)!;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IList<VoucherPrevVouch_VM> Get_PostedVouchersNoInterim(VoucherSearch_VM? Entity)
        {
            try
            {

                //sql = @"SELECT dbo.Voucher.VoucherId, dbo.Voucher.VoucherNo, dbo.Voucher.Description, dbo.Buyer.Name AS BuyerName, dbo.Buyer.Phone AS BuyerPhone, dbo.PaymentMode.Name AS CollectionMode, 
                //  dbo.PaymentMode.PaymentModeId AS CollectionModeId, dbo.Collection.CollectedAmount, dbo.Collection.Remarks, dbo.ChequeDetail.AuthorizationNo, dbo.Voucher.LocationId, dbo.Location.Name AS LocationName, 
                //  dbo.VoucherAgainstVoucherTemplate.AccountsId AS ExistingHeadId, dbo.Accounts.Name AS ExistingHeadName, dbo.VoucherAgainstVoucherTemplate.CounterAccountsId AS CounterHeadId, 
                //  Accounts_2.Name AS CounterHeadName, dbo.VoucherDetail.Debit, dbo.VoucherDetail.Credit, CASE WHEN dbo.VoucherDetail.Debit > 0 THEN dbo.VoucherDetail.Debit ELSE dbo.VoucherDetail.Credit END AS Amount, dbo.Voucher.ReferenceNo, dbo.VoucherDetail.ProjectId, dbo.VoucherDetail.Particulars AS ExistingParticulars
                //    FROM     dbo.Buyer RIGHT OUTER JOIN
                //                      dbo.ChequeDetail RIGHT OUTER JOIN
                //                      dbo.Collection ON dbo.ChequeDetail.CollectionId = dbo.Collection.CollectionId ON dbo.Buyer.BuyerId = dbo.Collection.BuyerId RIGHT OUTER JOIN
                //                      dbo.Accounts AS Accounts_2 RIGHT OUTER JOIN
                //                      dbo.VoucherAgainstVoucherTemplate LEFT OUTER JOIN
                //                      dbo.Accounts ON dbo.VoucherAgainstVoucherTemplate.AccountsId = dbo.Accounts.AccountsId ON Accounts_2.AccountsId = dbo.VoucherAgainstVoucherTemplate.CounterAccountsId LEFT OUTER JOIN
                //                      dbo.VoucherDetail ON dbo.VoucherAgainstVoucherTemplate.AccountsId = dbo.VoucherDetail.AccountsId LEFT OUTER JOIN
                //                      dbo.Voucher LEFT OUTER JOIN
                //                      dbo.Location ON dbo.Voucher.LocationId = dbo.Location.LocationId ON dbo.VoucherDetail.VoucherId = dbo.Voucher.VoucherId ON dbo.Collection.VoucherId = dbo.Voucher.VoucherId LEFT OUTER JOIN
                //                      dbo.PaymentMode ON dbo.Collection.CollectionModeId = dbo.PaymentMode.PaymentModeId
                //    WHERE  (dbo.VoucherDetail.AccountsId IS NOT NULL) AND (dbo.Voucher.InterimClosed <> 'Y' OR
                //                      dbo.Voucher.InterimClosed IS NULL) AND (dbo.Voucher.Date BETWEEN @DateFrom AND @DateTo) AND (dbo.Voucher.Approved = 1) AND (dbo.Voucher.Posted = 1) AND (dbo.Voucher.CompanyId = @CompanyId)

                //     AND (CASE WHEN @LocationId=0 THEN 1 WHEN dbo.Voucher.LocationId = @LocationId THEN 1 ELSE 0 END=1)
                //     AND (CASE WHEN (@CollectionModeName is null or @CollectionModeName='') THEN 1 WHEN dbo.PaymentMode.Name = @CollectionModeName THEN 1 ELSE 0 END=1)
                //     AND (CASE WHEN @AuthorizationNo is null or @AuthorizationNo='' THEN 1 WHEN dbo.ChequeDetail.AuthorizationNo = @AuthorizationNo THEN 1 ELSE 0 END=1)

                //    ORDER BY dbo.Voucher.Date DESC, dbo.Voucher.VoucherNo";


                //sql = @"SELECT dbo.Voucher.VoucherId, dbo.Voucher.VoucherNo, dbo.Voucher.Description, dbo.Buyer.Name AS BuyerName, dbo.Buyer.Phone AS BuyerPhone, (CASE WHEN PaymentMode.ParentId IS NULL or PaymentMode.ParentId=0 THEN PaymentMode.Name ELSE PaymentMode_1.Name END) AS CollectionMode, (CASE WHEN PaymentMode.ParentId IS NULL or PaymentMode.ParentId=0 THEN PaymentMode.PaymentModeId ELSE PaymentMode_1.PaymentModeId END) AS CollectionModeId,(CASE WHEN PaymentMode.ParentId IS NOT NULL THEN PaymentMode.Name ELSE NULL END) AS SubCollectionMode, (CASE WHEN PaymentMode.ParentId IS NOT NULL THEN PaymentMode.PaymentModeId ELSE NULL END) AS SubCollectionModeId, dbo.Collection.CollectedAmount, dbo.Collection.Remarks, dbo.ChequeDetail.AuthorizationNo, dbo.Voucher.LocationId, dbo.Location.Name AS LocationName, 
                //                          dbo.VoucherAgainstVoucherTemplate.AccountsId AS ExistingHeadId, dbo.Accounts.Name AS ExistingHeadName, dbo.VoucherAgainstVoucherTemplate.CounterAccountsId AS CounterHeadId, Accounts_2.Name AS CounterHeadName, 
                //                          dbo.VoucherDetail.Debit, dbo.VoucherDetail.Credit, CASE WHEN dbo.VoucherDetail.Debit > 0 THEN dbo.VoucherDetail.Debit ELSE dbo.VoucherDetail.Credit END AS Amount, dbo.Voucher.ReferenceNo, dbo.VoucherDetail.ProjectId, 
                //                          dbo.VoucherDetail.Particulars AS ExistingParticulars
                //        FROM     dbo.PaymentMode LEFT OUTER JOIN
                //                          dbo.PaymentMode AS PaymentMode_1 ON dbo.PaymentMode.ParentId = PaymentMode_1.PaymentModeId RIGHT OUTER JOIN
                //                          dbo.Collection LEFT OUTER JOIN
                //                          dbo.ChequeDetail ON dbo.Collection.CollectionId = dbo.ChequeDetail.CollectionId LEFT OUTER JOIN
                //                          dbo.Buyer ON dbo.Collection.BuyerId = dbo.Buyer.BuyerId RIGHT OUTER JOIN
                //                          dbo.Voucher LEFT OUTER JOIN
                //                          dbo.Location ON dbo.Voucher.LocationId = dbo.Location.LocationId ON dbo.Collection.VoucherId = dbo.Voucher.VoucherId RIGHT OUTER JOIN
                //                          dbo.Accounts AS Accounts_2 RIGHT OUTER JOIN
                //                          dbo.VoucherAgainstVoucherTemplate LEFT OUTER JOIN
                //                          dbo.Accounts ON dbo.VoucherAgainstVoucherTemplate.AccountsId = dbo.Accounts.AccountsId ON Accounts_2.AccountsId = dbo.VoucherAgainstVoucherTemplate.CounterAccountsId LEFT OUTER JOIN
                //                          dbo.VoucherDetail ON dbo.VoucherAgainstVoucherTemplate.AccountsId = dbo.VoucherDetail.AccountsId ON dbo.Voucher.VoucherId = dbo.VoucherDetail.VoucherId ON 
                //                          dbo.PaymentMode.PaymentModeId = dbo.Collection.CollectionModeId
                //        WHERE  (dbo.VoucherDetail.AccountsId IS NOT NULL) AND (dbo.Voucher.InterimClosed <> 'Y' OR dbo.Voucher.InterimClosed IS NULL) AND (dbo.Voucher.Date BETWEEN @DateFrom AND @DateTo) AND (dbo.Voucher.Approved = 1) AND (dbo.Voucher.Posted = 1) AND (dbo.Voucher.CompanyId = @CompanyId) AND (CASE WHEN @LocationId=0 THEN 1 WHEN dbo.Voucher.LocationId = @LocationId THEN 1 ELSE 0 END=1) AND (CASE WHEN (@CollectionModeName is null or @CollectionModeName='') THEN 1 WHEN PaymentMode.Name = @CollectionModeName THEN 1 ELSE 0 END=1) AND (CASE WHEN (@SubCollectionModeName is null or @SubCollectionModeName='') THEN 1 WHEN PaymentMode_1.Name = @SubCollectionModeName THEN 1 ELSE 0 END=1) AND (CASE WHEN @AuthorizationNo is null or @AuthorizationNo='' THEN 1 WHEN dbo.ChequeDetail.AuthorizationNo = @AuthorizationNo THEN 1 ELSE 0 END=1)
                //        ORDER BY dbo.Voucher.Date DESC, dbo.Voucher.VoucherNo";

                sql = @"SELECT dbo.Voucher.VoucherId, dbo.Voucher.VoucherNo, dbo.Voucher.Description, dbo.Buyer.Name AS BuyerName, dbo.Buyer.Phone AS BuyerPhone, (CASE WHEN PaymentMode.ParentId IS NULL or PaymentMode.ParentId=0 THEN PaymentMode.Name ELSE PaymentMode_1.Name END) AS CollectionMode, (CASE WHEN PaymentMode.ParentId IS NULL or PaymentMode.ParentId=0 THEN PaymentMode.PaymentModeId ELSE PaymentMode_1.PaymentModeId END) AS CollectionModeId,(CASE WHEN PaymentMode.ParentId IS NOT NULL THEN PaymentMode.Name ELSE NULL END) AS SubCollectionMode, (CASE WHEN PaymentMode.ParentId IS NOT NULL THEN PaymentMode.PaymentModeId ELSE NULL END) AS SubCollectionModeId, dbo.Collection.CollectedAmount, dbo.Collection.Remarks, dbo.ChequeDetail.AuthorizationNo, dbo.Voucher.LocationId, dbo.Location.Name AS LocationName, 
                  dbo.VoucherAgainstVoucherTemplate.AccountsId AS ExistingHeadId, dbo.Accounts.Name AS ExistingHeadName, dbo.VoucherAgainstVoucherTemplate.CounterAccountsId AS CounterHeadId, Accounts_2.Name AS CounterHeadName, 
                  dbo.VoucherDetail.Debit, dbo.VoucherDetail.Credit, CASE WHEN dbo.VoucherDetail.Debit > 0 THEN dbo.VoucherDetail.Debit ELSE dbo.VoucherDetail.Credit END AS Amount, dbo.Voucher.ReferenceNo, dbo.VoucherDetail.ProjectId, 
                  dbo.VoucherDetail.Particulars AS ExistingParticulars,
                  dbo.VoucherDetail.Particulars AS CounterParticulars
FROM     dbo.PaymentMode LEFT OUTER JOIN
                  dbo.PaymentMode AS PaymentMode_1 ON dbo.PaymentMode.ParentId = PaymentMode_1.PaymentModeId RIGHT OUTER JOIN
                  dbo.Collection LEFT OUTER JOIN
                  dbo.ChequeDetail ON dbo.Collection.CollectionId = dbo.ChequeDetail.CollectionId LEFT OUTER JOIN
                  dbo.Buyer ON dbo.Collection.BuyerId = dbo.Buyer.BuyerId RIGHT OUTER JOIN
                  dbo.Voucher LEFT OUTER JOIN
                  dbo.Location ON dbo.Voucher.LocationId = dbo.Location.LocationId ON dbo.Collection.VoucherId = dbo.Voucher.VoucherId RIGHT OUTER JOIN
                  dbo.Accounts AS Accounts_2 RIGHT OUTER JOIN
                  dbo.VoucherAgainstVoucherTemplate LEFT OUTER JOIN
                  dbo.Accounts ON dbo.VoucherAgainstVoucherTemplate.AccountsId = dbo.Accounts.AccountsId ON Accounts_2.AccountsId = dbo.VoucherAgainstVoucherTemplate.CounterAccountsId LEFT OUTER JOIN
                  dbo.VoucherDetail ON dbo.VoucherAgainstVoucherTemplate.AccountsId = dbo.VoucherDetail.AccountsId ON dbo.Voucher.VoucherId = dbo.VoucherDetail.VoucherId ON 
                  dbo.PaymentMode.PaymentModeId = dbo.Collection.CollectionModeId
WHERE  (dbo.VoucherDetail.AccountsId IS NOT NULL) AND (dbo.Voucher.InterimClosed <> 'Y' OR dbo.Voucher.InterimClosed IS NULL) AND (dbo.Voucher.Date BETWEEN @DateFrom AND @DateTo) AND (dbo.Voucher.Approved = 1) AND (dbo.Voucher.Posted = 1) AND (dbo.Voucher.CompanyId = @CompanyId) AND (CASE WHEN @LocationId=0 THEN 1 WHEN dbo.Voucher.LocationId = @LocationId THEN 1 ELSE 0 END=1) AND (CASE WHEN (@CollectionModeName is null or @CollectionModeName='') THEN 1 WHEN ((CASE WHEN PaymentMode.ParentId IS NULL OR
                  PaymentMode.ParentId = 0 THEN PaymentMode.Name ELSE PaymentMode_1.Name END) = @CollectionModeName) THEN 1 ELSE 0 END=1) AND (CASE WHEN (@SubCollectionModeName is null or @SubCollectionModeName='') THEN 1 WHEN ((CASE WHEN PaymentMode.ParentId IS NOT NULL THEN PaymentMode.Name ELSE NULL END) = @SubCollectionModeName) THEN 1 ELSE 0 END=1) AND (CASE WHEN @AuthorizationNo is null or @AuthorizationNo='' THEN 1 WHEN dbo.ChequeDetail.AuthorizationNo = @AuthorizationNo THEN 1 ELSE 0 END=1)
ORDER BY dbo.Voucher.Date DESC, dbo.Voucher.VoucherNo";

                return (IList<VoucherPrevVouch_VM>)AppRead_WriteDbConnPrevVouchNo.Query(sql, Entity!)!;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IList<VoucherPosting_VM>? Get_VouchersForPosting(VoucherEdit_VM? Entity)
        {
            try
            {

                sql = @"select v.VoucherId, v.VoucherNo, l.Name as LocationName, v.Date as VoucherDateTime,CAST(v.Description  AS NVARCHAR(MAX)) Description, v.VoucherType
                        ,SUM(vd.Credit) as Amount
                        from Voucher v left join VoucherDetail vd on v.VoucherId= vd.VoucherId 
			                           left join Location as l on v.LocationId=l.LocationId
                        where v.CompanyId=@CompanyId and v.Approved=1 and (v.Posted<>1 or v.Posted IS NULL) and (v.Cancelled<>1 or v.Cancelled IS NULL) and (Date between @DateFrom and @DateTo) and (@LocationId IS NULL OR (@LocationId is not null and l.LocationId=@LocationId)) and (@VoucherType IS NULL OR (@VoucherType is not null and v.VoucherType=@VoucherType))
                        group by v.VoucherId, v.VoucherNo, v.LocationId, l.Name, v.Date, v.VoucherType , CAST(v.Description  AS NVARCHAR(MAX))";

                return (IList<VoucherPosting_VM>?)AppRead_WriteDbConnVoucherPosting.Query(sql, Entity!)!;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IList<VoucherPosting_VM>? Get_VoucherForPostingByVoucherNo(VoucherEdit_VM? Entity)
        {
            try
            {

                sql = @"select v.VoucherId, v.VoucherNo, l.Name as LocationName, v.Date as VoucherDateTime,CAST(v.Description  AS NVARCHAR(MAX)) Description, v.VoucherType
                        ,SUM(vd.Credit) as Amount
                        from Voucher v left join VoucherDetail vd on v.VoucherId= vd.VoucherId 
			                           left join Location as l on v.LocationId=l.LocationId
                        where v.Approved=1 and (v.Posted<>1 or v.Posted IS NULL) and (v.Cancelled<>1 or v.Cancelled IS NULL) and v.VoucherNo=@VoucherNo and v.CompanyId=@CompanyId
                        group by v.VoucherId, v.VoucherNo, v.LocationId, l.Name, v.Date, v.VoucherType , CAST(v.Description  AS NVARCHAR(MAX))";

                return (IList<VoucherPosting_VM>?)AppRead_WriteDbConnVoucherPosting.Query(sql, Entity!)!;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IList<VoucherPosting_VM>? Get_VouchersForApproval(VoucherEdit_VM? Entity)
        {
            try
            {

                sql = @"select v.VoucherId, v.VoucherNo, l.Name as LocationName, v.Date as VoucherDateTime,CAST(v.Description  AS NVARCHAR(MAX)) Description, v.VoucherType, su.Name as PreparedBy
                        ,SUM(vd.Debit) as Amount
                        from Voucher v 
						Left join SecurityUser su ON v.PreparedBy = su.SecurityUserId
						left join VoucherDetail vd on v.VoucherId= vd.VoucherId 
			            left join Location as l on v.LocationId=l.LocationId
                        where (v.Approved<>1 or v.Approved IS NULL) and (v.Posted<>1 or v.Posted IS NULL) and (v.Cancelled<>1 or v.Cancelled IS NULL) and (Date between @DateFrom and @DateTo) and (@LocationId IS NULL OR(@LocationId is not null and l.LocationId = @LocationId)) and(@VoucherType IS NULL OR(@VoucherType is not null and v.VoucherType = @VoucherType))
                        group by v.VoucherId, v.VoucherNo, v.LocationId, l.Name, v.Date, v.VoucherType ,su.Name, CAST(v.Description  AS NVARCHAR(MAX))";


                return (IList<VoucherPosting_VM>?)AppRead_WriteDbConnVoucherPosting.Query(sql, Entity!)!;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IList<Voucher>? Get_VoucherTypes()
        {
            try
            {

                sql = @"select distinct VoucherType from Voucher";

                return (IList<Voucher>?)AppRead_WriteDbConn.Query(sql)!;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public IList<PostedTransaction_VM>? Get_VoucherInfoForPostedTrans(Voucher? Entity)
        {
            try
            {

                sql = @"SELECT dbo.VoucherDetail.VoucherId, dbo.VoucherDetail.VoucherDetailId, dbo.Voucher.Date, dbo.VoucherDetail.AccountsId, dbo.Accounts.BalanceType, dbo.VoucherDetail.Credit, dbo.VoucherDetail.Debit, dbo.Voucher.CurrencyRate, 
                                          dbo.Voucher.LocationId
                        FROM     dbo.Voucher LEFT JOIN
                                          dbo.VoucherDetail ON dbo.Voucher.VoucherId = dbo.VoucherDetail.VoucherId LEFT JOIN
                                          dbo.Accounts ON dbo.VoucherDetail.AccountsId = dbo.Accounts.AccountsId
                        WHERE  (dbo.Voucher.Posted <> 1 OR
                                          dbo.Voucher.Posted IS NULL) AND (dbo.VoucherDetail.VoucherId = @VoucherId) AND (dbo.Voucher.Cancelled = 0 OR
                                          dbo.Voucher.Cancelled IS NULL)";

                return (IList<PostedTransaction_VM>?)AppRead_WriteDbConnPostTrans.Query(sql, Entity!)!;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IList<PostedTransaction_VM>? Get_VoucherInfoForPostedTrans_OnlyPreviouslyPosted(Voucher? Entity)
        {
            try
            {

                sql = @"SELECT dbo.VoucherDetail.VoucherId, dbo.VoucherDetail.VoucherDetailId, dbo.Voucher.Date, dbo.VoucherDetail.AccountsId, dbo.Accounts.BalanceType, dbo.VoucherDetail.Credit, dbo.VoucherDetail.Debit, dbo.Voucher.CurrencyRate, 
                                          dbo.Voucher.LocationId
                        FROM     dbo.Voucher LEFT JOIN
                                          dbo.VoucherDetail ON dbo.Voucher.VoucherId = dbo.VoucherDetail.VoucherId LEFT JOIN
                                          dbo.Accounts ON dbo.VoucherDetail.AccountsId = dbo.Accounts.AccountsId
                        WHERE   dbo.Voucher.Posted = 1 AND (dbo.VoucherDetail.VoucherId = @VoucherId) AND (dbo.Voucher.Cancelled = 0 OR
                                          dbo.Voucher.Cancelled IS NULL)";

                return (IList<PostedTransaction_VM>?)AppRead_WriteDbConnPostTrans.Query(sql, Entity!)!;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public int? Voucher_Insert<T>(T? Entty)
        {
            try
            {

                sql = @"INSERT INTO Voucher
                  (VoucherId, VoucherNo, Date, Description, PreparedBy, Posted, PostedBy, PostingDate, Cancelled, CancelledDate, CancelledBy, LocationId, CompanyId, ProjectId, ReferenceNo, VoucherType, CurrencyRate, Approved, ApprovedBy, ApprovedDate, AttachmentId, EarlierVoucherId, InterimClosed)
                  VALUES              
                  (@VoucherId,@VoucherNo,@Date,@Description,@PreparedBy,@Posted,@PostedBy,@PostingDate,@Cancelled,@CancelledDate,@CancelledBy,@LocationId,@CompanyId,@ProjectId,@ReferenceNo,@VoucherType,@CurrencyRate,@Approved,@ApprovedBy,@ApprovedDate, @AttachmentId, @EarlierVoucherId, @InterimClosed)";
                return AppRead_WriteDbConn.Execute(sql, Entty!);
            }
            catch (Exception)
            {
                throw;
            }

        }

        public int? Voucher_Update<T>(T? Entty)
        {
            try
            {

                sql = @"UPDATE Voucher SET ReferenceNo = @ReferenceNo, Description=@Description, AttachmentId=@AttachmentId WHERE  (VoucherId = @VoucherId )";
                return AppRead_WriteDbConn.Execute(sql, Entty!);
            }
            catch (Exception)
            {
                throw;
            }

        }
        public int? PrevVoucher_InterimYesUpdate<T>(T? Entty)
        {
            try
            {

                sql = @"UPDATE Voucher SET InterimClosed = 'Y' WHERE  (VoucherId = @VoucherId )";
                return AppRead_WriteDbConn.Execute(sql, Entty!);
            }
            catch (Exception)
            {
                throw;
            }

        }
        public int? Voucher_Posting<T>(T? Entty)
        {
            try
            {

                sql = @"UPDATE Voucher SET Posted = @Posted, PostedBy=@PostedBy, PostingDate=@PostingDate WHERE  (VoucherId = @VoucherId )";
                return AppRead_WriteDbConn.Execute(sql, Entty!);
            }
            catch (Exception)
            {
                throw;
            }

        }
        public int? Voucher_Approval<T>(T? Entty)
        {
            try
            {

                sql = @"UPDATE Voucher SET Approved = @Approved, ApprovedBy=@ApprovedBy, ApprovedDate=@ApprovedDate WHERE  (VoucherId = @VoucherId )";
                return AppRead_WriteDbConn.Execute(sql, Entty!);
            }
            catch (Exception)
            {
                throw;
            }

        }


        public int? ChangeVoucherAccountHeads<T>(T? Entty)
        {
            try
            {

                sql = @"UPDATE VoucherDetail SET AccountsId = @AccountsIdTo WHERE
                        VoucherDetail.VoucherId
						IN (
                              SELECT LTRIM(RTRIM(T.C.value('.', 'nvarchar(100)')))
                              FROM (SELECT CAST('<x>' + REPLACE(@VoucherIds, ',', '</x><x>') + '</x>' AS xml) AS X) V
                              CROSS APPLY V.X.nodes('/x') AS T(C)
                             )
                        AND
                        VoucherDetail.AccountsId
						IN (
                              SELECT LTRIM(RTRIM(T.C.value('.', 'nvarchar(100)')))
                              FROM (SELECT CAST('<x>' + REPLACE(@AccountsIdsFrom, ',', '</x><x>') + '</x>' AS xml) AS X) V
                              CROSS APPLY V.X.nodes('/x') AS T(C)
                             )
                        ";
                return AppRead_WriteDbConnChangeAccHeads.Execute(sql, Entty!);
            }
            catch (Exception)
            {
                throw;
            }

        }

        public int? ChangeVoucherAccountHeadsByVoucherDetail<T>(T? Entty)
        {
            try
            {

                sql = @"UPDATE VoucherDetail SET AccountsId = @AccountsId WHERE
                        VoucherDetailId= @VoucherDetailId
                        ";
                return AppRead_WriteDbConnChangeAccHeads.Execute(sql, Entty!);
            }
            catch (Exception)
            {
                throw;
            }

        }

        public VoucherDeleteResult_VM? DeleteVouchersByFilter(VoucherEdit_VM? Entty, bool onlyNotApproved)
        {
            // The matching ids are captured in #VoucherIdsToDelete BEFORE any delete runs, because the
            // AccountsId filter reads VoucherDetail, and VoucherDetail is deleted in this same batch.
            // One batch = one round trip, and no per-id SQL parameter (so no 2100-parameter limit).
            string deleteByFilterSql = @"
                CREATE TABLE #VoucherIdsToDelete (VoucherId UNIQUEIDENTIFIER NOT NULL PRIMARY KEY);

                INSERT INTO #VoucherIdsToDelete (VoucherId)
                SELECT Voucher.VoucherId FROM Voucher
                WHERE (@VoucherType = 'All' OR @VoucherType = '' OR Voucher.VoucherType = @VoucherType)
                  AND Voucher.CompanyId = @CompanyId
                  AND (Voucher.Cancelled IS NULL OR Voucher.Cancelled = 0)
                  AND (@OnlyNotApproved = 0 OR Voucher.Approved IS NULL OR Voucher.Approved = 0)
                  AND (@AccountsId IS NULL OR @AccountsId = 0 OR EXISTS
                       (SELECT 1 FROM VoucherDetail vd WHERE vd.VoucherId = Voucher.VoucherId AND vd.AccountsId = @AccountsId))
                  AND Voucher.Date BETWEEN @DateFrom AND @DateTo;

                DELETE pt FROM PostedTransaction pt INNER JOIN #VoucherIdsToDelete d ON d.VoucherId = pt.VoucherId;
                DELETE vd FROM VoucherDetail vd     INNER JOIN #VoucherIdsToDelete d ON d.VoucherId = vd.VoucherId;
                DELETE v  FROM Voucher v            INNER JOIN #VoucherIdsToDelete d ON d.VoucherId = v.VoucherId;

                SELECT COUNT(*) AS DeletedCount FROM #VoucherIdsToDelete;";

            var param = new
            {
                DateFrom = Entty!.DateFrom,
                DateTo = Entty.DateTo,
                VoucherType = Entty.VoucherType,
                CompanyId = Entty.CompanyId,
                AccountsId = Entty.AccountsId,
                OnlyNotApproved = onlyNotApproved
            };

            return AppRead_WriteDbConnDeleteResult.QuerySingle(deleteByFilterSql, param);
        }

        public int? DeleteVoucherByVoucherIds<T>(T? Entty)
        {
            try
            {

                sql = @"DELETE FROM Voucher WHERE VoucherId IN @VoucherIds";
                return AppRead_WriteDbConnChangeAccHeads.Execute(sql, Entty!);
            }
            catch (Exception)
            {
                throw;
            }

        }



    }
}
