

using DAL.DBContext;
using DAL.Interfaces;
using DAL.Repositories;
using System.Data;
using DAL.VMModel;
using Repository.VM_Interface;

namespace Repository.VM_Repositories
{
    public class VoucherFilter_VMR<T> : GenericRepository<VoucherEdit_VM>, IVoucherFilter_VMR<T>
    {
        #region "Constructor"
        private new readonly DB_Context _context;
        private readonly IAppRead_WriteDbConn<VoucherEdit_VM> AppRead_WriteDbConn;
        //private readonly IAppRead_WriteDbConn<VoucherPosting_VM> AppRead_WriteDbConnVoucherPosting;


        public VoucherFilter_VMR(DB_Context context) : base(context)
        {
            _context = context;
            AppRead_WriteDbConn = new AppRead_WriteDbConn<VoucherEdit_VM>(_context);
            //AppRead_WriteDbConnVoucherPosting = new AppRead_WriteDbConn<VoucherPosting_VM>(_context);



        }
        #endregion

        private string sql = "";

        public IEnumerable<T?> GetVoucherNo<T>(T? Entty)
        {
            try
            {

                sql = @"SELECT  * from Voucher where Description=efsef";

                return (IEnumerable<T?>)AppRead_WriteDbConn.Query(sql, Entty!).AsEnumerable();
            }
            catch (Exception)
            {
                throw;
            }

        }

        //public IList<VoucherPosting_VM>? Get_Vouchers (VoucherEdit_VM? Entty)
        //{
        //    try
        //    {

        //        sql = @"select v.VoucherId, v.VoucherNo, l.Name as LocationName, v.Date as VoucherDate,CAST(v.Description  AS NVARCHAR(MAX)) Description, v.VoucherType
        //                ,SUM(vd.Credit) as Amount
        //                from Voucher v left join VoucherDetail vd on v.VoucherId= vd.VoucherId 
			     //                      left join Location as l on v.LocationId=l.LocationId
        //                where v.Approved=1 and v.Posted<>1 and (v.Cancelled<>1 or v.Cancelled IS NULL) and (Date between @DateFrom and @DateTo) and (@LocationId IS NULL OR (@LocationId is not null and l.LocationId=@LocationId)) and (@VoucherType IS NULL OR (@VoucherType is not null and v.VoucherType=@VoucherType))
        //                group by v.VoucherId, v.VoucherNo, v.LocationId, l.Name, v.Date, v.VoucherType , CAST(v.Description  AS NVARCHAR(MAX))";

        //        return (IList<VoucherPosting_VM>?)AppRead_WriteDbConnVoucherPosting.Query(sql, Entty!);
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }

        //}



    }
}

