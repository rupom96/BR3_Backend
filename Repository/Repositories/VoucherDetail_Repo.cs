using DAL.DBContext;
using DAL.Interfaces;
using DAL.Models;
using DAL.Repositories;
using Repository.Interfaces;

namespace Repository.Repositories
{
    public class VoucherDetail_Repo : GenericRepository<VoucherDetail>, IVoucherDetail_Repo
    {
        #region "Constructor" 
        private new readonly DB_Context _context;
        private readonly IAppRead_WriteDbConn<VoucherDetail> AppRead_WriteDbConn;
        public VoucherDetail_Repo(DB_Context context) : base(context)
        {
            _context = context;
            AppRead_WriteDbConn = new AppRead_WriteDbConn<VoucherDetail>(_context);
        }
        #endregion


        private string sql = "";



        public IEnumerable<T?> VoucherDetail_List<T>(T? Entty)
        {
            try
            {
                sql = @"SELECT * FROM VoucherDetail";
                return (IEnumerable<T?>)AppRead_WriteDbConn.Query(sql, Entty!);
            }
            catch (Exception)
            {
                throw;
            }

        }

        public IList<VoucherDetail> RowsWithVouchId(Voucher? Entty)
        {
            try
            {
                sql = @"SELECT * FROM VoucherDetail where VoucherId=@VoucherId";
                return (IList<VoucherDetail>)AppRead_WriteDbConn.Query(sql, Entty!);
            }
            catch (Exception)
            {
                throw;
            }

        }

        public IList<VoucherDetail> RowsWithAnalysisId(VoucherDetail? Entty)
        {
            try
            {
                sql = @"SELECT * FROM VoucherDetail where (AccountsAnalysis1=@AccountsAnalysis1 or AccountsAnalysis2=@AccountsAnalysis2)";
                return (IList<VoucherDetail>)AppRead_WriteDbConn.Query(sql, Entty!);
            }
            catch (Exception)
            {
                throw;
            }

        }


        public int? VoucherDetail_Insert<T>(T? Entty)
        {
            try
            {

                sql = @"INSERT INTO VoucherDetail
                  (VoucherDetailId, VoucherId, BiznessEventId, SubeventId, BiznessEventTypeId, Particulars, AccountsId, Debit, Credit, DateOfEntry, ProjectId, AccountsAnalysis, FilePath, VoucherDetailOrderBy, EmployeeId, LocationId, BuyerId, SupplierId, AccountsAnalysis1, AccountsAnalysis2)
                  VALUES 
                  (@VoucherDetailId,@VoucherId,@BiznessEventId,@SubeventId,@BiznessEventTypeId,@Particulars,@AccountsId,@Debit,@Credit,@DateOfEntry,@ProjectId,@AccountsAnalysis,@FilePath,@VoucherDetailOrderBy,@EmployeeId,@LocationId,@BuyerId,@SupplierId, @AccountsAnalysis1, @AccountsAnalysis2)";
                return AppRead_WriteDbConn.Execute(sql, Entty!);
            }
            catch (Exception)
            {
                throw;
            }

        }
        public int? VoucherDetail_InsertForLC<T>(T? Entty)
        {
            try
            {

                sql = @"INSERT INTO VoucherDetail
                  (VoucherDetailId, VoucherId, BiznessEventId, SubeventId, BiznessEventTypeId, Particulars, AccountsId, Debit, Credit, DateOfEntry, ProjectId, AccountsAnalysis, FilePath, VoucherDetailOrderBy, EmployeeId, LocationId, BuyerId, SupplierId, AccountsAnalysis1, AccountsAnalysis2)
                  VALUES 
                  (@VoucherDetailId,@VoucherId,(Select TOP 1 BiznessEventId from BiznessEvent where Name='PreImportIn'),@SubeventId,@BiznessEventTypeId,@Particulars,@AccountsId,@Debit,@Credit,@DateOfEntry,@ProjectId,@AccountsAnalysis,@FilePath,@VoucherDetailOrderBy,@EmployeeId,@LocationId,@BuyerId,@SupplierId, @AccountsAnalysis1, @AccountsAnalysis2)";
                return AppRead_WriteDbConn.Execute(sql, Entty!);
            }
            catch (Exception)
            {
                throw;
            }

        }

        public int? VoucherDetail_InsertForEvent<T>(T? Entty)
        {
            try
            {

                sql = @"INSERT INTO VoucherDetail
                  (VoucherDetailId, VoucherId, BiznessEventId, SubeventId, BiznessEventTypeId, Particulars, AccountsId, Debit, Credit, DateOfEntry, ProjectId, AccountsAnalysis, FilePath, VoucherDetailOrderBy, EmployeeId, LocationId, BuyerId, SupplierId, DepartmentId, AccountsAnalysis1, AccountsAnalysis2)
                  VALUES 
                  (@VoucherDetailId,@VoucherId,(Select TOP 1 BiznessEventId from BiznessEvent where Name=@BiznessEventName),@SubeventId,@BiznessEventTypeId,@Particulars,@AccountsId,@Debit,@Credit,@DateOfEntry,@ProjectId,@AccountsAnalysis,@FilePath,@VoucherDetailOrderBy,@EmployeeId,@LocationId,@BuyerId,@SupplierId,@DepartmentId, @AccountsAnalysis1, @AccountsAnalysis2)";
                return AppRead_WriteDbConn.Execute(sql, Entty!);

            }
            catch (Exception)
            {
                throw;
            }

        }


        public int? VoucherDetail_Update<T>(T? Entty)
        {
            try
            {
                // DateOfEntry non-nullable DateTime — FE na pathale deserialize e 0001-01-01 ashe.
                // SQL datetime min ~1753; Year>=1753 holei DateOfEntry UPDATE e set (JV grid sequence).
                // Na hole column skip — DV/CV etc je DateOfEntry pathay na, tader purono value spoil/overflow hobe na.
                DateTime dateOfEntry = default;
                if (Entty is VoucherDetail vd)
                {
                    dateOfEntry = vd.DateOfEntry;
                }
                else
                {
                    var prop = Entty?.GetType().GetProperty("DateOfEntry");
                    if (prop?.GetValue(Entty) is DateTime dt)
                    {
                        dateOfEntry = dt;
                    }
                }

                if (dateOfEntry.Year >= 1753)
                {
                    sql = @"UPDATE VoucherDetail SET Particulars = @Particulars, AccountsId=@AccountsId, Debit=@Debit, Credit=@Credit, ProjectId=@ProjectId, BiznessEventTypeId=@BiznessEventTypeId, EmployeeId=@EmployeeId,LocationId=@LocationId,BuyerId=@BuyerId,SupplierId=@SupplierId,DepartmentId=@DepartmentId , AccountsAnalysis1=@AccountsAnalysis1, AccountsAnalysis2=@AccountsAnalysis2, DateOfEntry=@DateOfEntry WHERE (VoucherDetailId = @VoucherDetailId )";
                }
                else
                {
                    // DateOfEntry chara — caller valid value dey nai
                    sql = @"UPDATE VoucherDetail SET Particulars = @Particulars, AccountsId=@AccountsId, Debit=@Debit, Credit=@Credit, ProjectId=@ProjectId, BiznessEventTypeId=@BiznessEventTypeId, EmployeeId=@EmployeeId,LocationId=@LocationId,BuyerId=@BuyerId,SupplierId=@SupplierId,DepartmentId=@DepartmentId , AccountsAnalysis1=@AccountsAnalysis1, AccountsAnalysis2=@AccountsAnalysis2 WHERE (VoucherDetailId = @VoucherDetailId )";
                }
                return AppRead_WriteDbConn.Execute(sql, Entty!);
            }
            catch (Exception)
            {
                throw;
            }

        }

        public int? VoucherDetail_UpdateDebitCredit<T>(T? Entty)
        {
            try
            {

                sql = @"UPDATE VoucherDetail SET Debit=@Debit, Credit=@Credit WHERE (VoucherDetailId = @VoucherDetailId )";
                return AppRead_WriteDbConn.Execute(sql, Entty!);
            }
            catch (Exception)
            {
                throw;
            }

        }

        public int? VoucherDetail_Delete<T>(T? Entty)
        {
            try
            {

                sql = @"Delete From VoucherDetail WHERE  (VoucherDetailId = @VoucherDetailId)";
                return AppRead_WriteDbConn.Execute(sql, Entty!);
            }
            catch (Exception)
            {
                throw;
            }

        }

        public int? VoucherDetail_DeleteByVoucherIds<T>(T? Entty)
        {
            try
            {

                sql = @"DELETE FROM VoucherDetail WHERE VoucherId IN @VoucherIds";
                return AppRead_WriteDbConn.Execute(sql, Entty!);
            }
            catch (Exception)
            {
                throw;
            }

        }

    }
}
