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
    public class PostedTransaction_Repo : GenericRepository<PostedTransaction>, IPostedTransaction_Repo
    {
        #region "Constructor"
        private new readonly DB_Context _context;
        private readonly IAppRead_WriteDbConn<PostedTransaction> AppRead_WriteDbConn;
        private readonly IAppRead_WriteDbConn<PostedTransaction_VM> AppRead_WriteDbConnVM;



        public PostedTransaction_Repo(DB_Context context) : base(context)
        {
            _context = context;
            AppRead_WriteDbConn = new AppRead_WriteDbConn<PostedTransaction>(_context);
            AppRead_WriteDbConnVM = new AppRead_WriteDbConn<PostedTransaction_VM>(_context);
        }
        #endregion

        private string sql = "";


        public int? PostedTransaction_Insert<T>(T? Entty)
        {
            try
            {
                sql = @"INSERT INTO PostedTransaction
                  (VoucherId, VoucherDetailId, Date, AccountsId, Amount, BalanceType, CompanyId, CurrencyRate, LocationId, EnteredBy, DateOfEntry)
                  VALUES              
                  (@VoucherId,@VoucherDetailId,@Date,@AccountsId,@Amount,@BalanceType,@CompanyId,@CurrencyRate,@LocationId,@EnteredBy,@DateOfEntry)";
                return AppRead_WriteDbConn.Execute(sql, Entty!);
            }
            catch (Exception)
            {
                throw;
            }

        }
        public int? PostedTransaction_Delete<T>(T? Entty)
        {
            try
            {
                sql = @"DELETE PostedTransaction
                  Where VoucherId=@VoucherId";
                return AppRead_WriteDbConn.Execute(sql, Entty!);
            }
            catch (Exception)
            {
                throw;
            }

        }

        public int? PostedTransaction_DeleteByVoucherDetailId<T>(T? Entty)
        {
            try
            {
                sql = @"DELETE From PostedTransaction
                  Where VoucherDetailId=@VoucherDetailId";
                return AppRead_WriteDbConn.Execute(sql, Entty!);
            }
            catch (Exception)
            {
                throw;
            }

        }

        public int? PostedTransaction_UpdateByVoucherDetailId<T>(T? Entty)
        {
            try
            {
                sql = @"UPDATE PostedTransaction SET AccountsId=@AccountsId, Amount= @Amount, BalanceType=@BalanceType
                  WHERE VoucherDetailId=@VoucherDetailId";
                return AppRead_WriteDbConn.Execute(sql, Entty!);
            }
            catch (Exception)
            {
                throw;
            }

        }

        public int? PostedTransaction_DeleteByVoucherIds<T>(T? Entty)
        {
            try
            {
                sql = @"DELETE FROM PostedTransaction WHERE VoucherId IN @VoucherIds";
                return AppRead_WriteDbConn.Execute(sql, Entty!);
            }
            catch (Exception)
            {
                throw;
            }


        }
    }
}
