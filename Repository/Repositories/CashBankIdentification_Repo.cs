using DAL.DBContext;
using DAL.Interfaces;
using DAL.Models;
using DAL.Repositories;
using NPOI.SS.Formula.Functions;
using Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories
{
        public class CashBankIdentification_Repo : GenericRepository<CashAndBankIdentification>, ICashBankIdentification_Repo
        {
            private new readonly DB_Context _context;
            private readonly IAppRead_WriteDbConn<CashAndBankIdentification> AppRead_WriteDbConn;


            public CashBankIdentification_Repo(DB_Context context) : base(context)
            {
                _context = context;
                AppRead_WriteDbConn = new AppRead_WriteDbConn<CashAndBankIdentification>(context);
            }


        public IList<CashAndBankIdentification?> GetCashBankRows(CashAndBankIdentification? Entity)
        {
            string query = @"select * from CashAndBankIdentification where CompanyId=@CompanyId and (IdentificationType='Bank' or IdentificationType='Cash')";

            return (IList<CashAndBankIdentification?>)AppRead_WriteDbConn.Query(query, Entity!)!;
        }
        public CashAndBankIdentification? GetByIdentificationType<T>(T? Entty)
            {
                string query = @"select TOP 1 * from CashAndBankIdentification where IdentificationType=@IdentificationType and CompanyId=@CompanyId";

                return AppRead_WriteDbConn.QuerySingle(query, Entty!)!;
            }

        }
}
