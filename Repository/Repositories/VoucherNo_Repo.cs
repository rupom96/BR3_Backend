using DAL.DBContext;
using DAL.Interfaces;
using DAL.Models;
using DAL.Repositories;
using Repository.Interfaces;

namespace Repository.Repositories
{
	public class VoucherNo_Repo : GenericRepository<VoucherNo>, IVoucherNo_Repo
    {
        #region "Constructor"
        private new readonly DB_Context _context;
        private readonly IAppRead_WriteDbConn<VoucherNo> AppRead_WriteDbConn;
        public VoucherNo_Repo(DB_Context context) : base(context)
        {
            _context = context;
            AppRead_WriteDbConn = new AppRead_WriteDbConn<VoucherNo>(_context);
        }
        #endregion

        private string sql = "";



        public IEnumerable<T?> VoucherNo_List<T>(T? Entty)
        {
            try
            {
                sql = @"SELECT * FROM VoucherNo";
                return (IEnumerable<T?>)AppRead_WriteDbConn.Query(sql, Entty!);
            }
            catch (Exception)
            {
                throw;
            }

        }
        public int? VoucherNo_Insert<T>(T? Entty)
        {
            try
            {

                sql = @"INSERT  INTO        
                        VoucherNo ( VoucherNo, Year, Initial, LocationId, CompanyId)
                        VALUES 
                        (@VoucherNo1,@Year,@Initial,@LocationId,@CompanyId)";
                return AppRead_WriteDbConn.Execute(sql, Entty!);
            }
            catch (Exception)
            {
                throw;
            }

        }
        public int? VoucherNo_Update<T>(T? Entty)
        {
            try
            {
                sql = @"UPDATE  VoucherNo SET VoucherNo = @VoucherNo1 WHERE  (VoucherNoId = @VoucherNoId )";

                return AppRead_WriteDbConn.Execute(sql, Entty!);
            }
            catch (Exception)
            {
                throw;
            }

        }

        public int? VoucherNo_Delete<T>(T? Entty)
        {
            try
            {
                sql = @"DELETE FROM VoucherNo WHERE  (VoucherNoId = @VoucherNoId)";

                return AppRead_WriteDbConn.Execute(sql, Entty!);
            }
            catch (Exception)
            {
                throw;
            }

        }
    }
}
