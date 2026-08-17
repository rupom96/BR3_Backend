using DAL.DBContext;
using DAL.Interfaces;
using DAL.Models;
using DAL.Repositories;
using DAL.VMModel;
using Repository.Interfaces;
using Repository.VM_Interface;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.VM_Repositories
{
    public class SP_GetPreferencesFromVoucherMatchingDetail_VMRepo : GenericRepository<SP_GetPreferencesFromVoucherMatchingDetail_VM>, ISP_GetPreferencesFromVoucherMatchingDetail_VMRepo
    {
        private new readonly DB_Context _context;
        private readonly IAppRead_WriteDbConn<SP_GetPreferencesFromVoucherMatchingDetail_VM> AppRead_WriteDbConn;

        public SP_GetPreferencesFromVoucherMatchingDetail_VMRepo(DB_Context context) : base(context)
        {
            _context = context;
            AppRead_WriteDbConn = new AppRead_WriteDbConn<SP_GetPreferencesFromVoucherMatchingDetail_VM>(_context);
        }
        //public IList<SP_GetPreferencesFromVoucherMatchingDetail_VM> GetPreferences(SP_GetPreferencesFromVoucherMatchingDetail_VM? obj)
        //{
            
        //    string query = @"EXEC SP_GetPreferencesFromVoucherMatchingDetail @VoucherMatchingId,@LCNo,@CompanyId,@LocationId";


        //    return (IList<SP_GetPreferencesFromVoucherMatchingDetail_VM>)AppRead_WriteDbConn.Query(query, obj!);
        //}
        public IList<SP_GetPreferencesFromVoucherMatchingDetail_VM> GetPreferences(SP_GetPreferencesFromVoucherMatchingDetail_VM? obj)
        {

            string query = @"EXEC SP_GetPreferencesFromVoucherMatchingDetail @VoucherMatchingId,@EventNo,@CompanyId,@LocationId";


            return (IList<SP_GetPreferencesFromVoucherMatchingDetail_VM>)AppRead_WriteDbConn.Query(query, obj!);
        }
    }
}
