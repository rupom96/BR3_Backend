using DAL.DBContext;
using DAL.Interfaces;
using DAL.Models;
using DAL.Repositories;
using Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories
{
    public class ChequeDetail_Repo : GenericRepository<ChequeDetail>, IChequeDetail_Repo
    {
        private new readonly DB_Context _context;
        private readonly IAppRead_WriteDbConn<ChequeDetail> AppRead_WriteDbConn;


        public ChequeDetail_Repo(DB_Context context) : base(context)
        {
            _context = context;
            AppRead_WriteDbConn = new AppRead_WriteDbConn<ChequeDetail>(_context);
        }

        public IList<ChequeDetail?> GetAllUniqueAuthorizationNo()
        {
            string query = @"SELECT DISTINCT AuthorizationNo FROM ChequeDetail where AuthorizationNo IS NOT NULL or AuthorizationNo <>'' ";
            return (IList<ChequeDetail?>)AppRead_WriteDbConn.Query(query);
        }

    }
}
