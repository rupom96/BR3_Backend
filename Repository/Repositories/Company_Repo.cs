using DAL.DBContext;
using DAL.Interfaces;
using DAL.Models;
using DAL.Repositories;
using Repository.Interfaces;
using System.Data;

namespace Repository.Repositories
{
    public class Company_Repo : GenericRepository<Company>, ICompany
    {
        private new readonly DB_Context _context;
        private IAppRead_WriteDbConn<Company> AppRead_WriteDbConn;
        public Company_Repo(DB_Context context) : base(context)
        {
            _context = context;
            AppRead_WriteDbConn = new AppRead_WriteDbConn<Company>(context);
        }


        public IEnumerable<Company> Company_List1<T>(T? Entty)
        {

            //var RestQty = _context.Company
            //     .GroupJoin(_context.Company, so => so.SalesOrderId, sod => sod.SalesOrderId, (so, sod) => new { so, sod = sod.FirstOrDefault() })
            //     .GroupJoin(_context.ChallanOrderDetails, jsod => jsod.sod.SalesOrderDetailId, cod => cod.SalesOrderDetailId, (jsod, cod) => new { jsod, cod = cod.FirstOrDefault() })
            //     .GroupJoin(_context.ChallanOrders, jco => jco.cod.ChallanOrderId, co => co.ChallanOrderId, (jco, co) => new { jco, co = co.FirstOrDefault() })
            //     .Where(w => w.jco.jsod.so.Approved == "Y" && w.co.Approved == "Y" && w.jco.jsod.so.SalesOrderId == salesOrderIdGuid && w.jco.jsod.sod.ProductId == productId)
            //     .Select(s => new
            //     {
            //         DelQty = s.jco.jsod.sod.Quantity,
            //         RestQty = s.jco.jsod.sod.Quantity - (sumOfChallanQty == null ? 0 : sumOfChallanQty) - (s.jco.jsod.sod == null ? 0 : s.jco.jsod.sod.AdjustmentQty == null ? 0 : s.jco.jsod.sod.AdjustmentQty ?? 0)
            //     })
            //     .ToList();

            return _context.Set<Company>().AsEnumerable();

        }

        //public IEnumerable<Company> Company_List<T>(T? Entty)
        //{
        //    string query = @"SELECT * FROM Company";
        //    return _DapperGenericRepo.GetAll<Company>(query); 
        //}


        public IEnumerable<Company?> Company_List<T>(T? Entty)
        {
            string query = @"SELECT * FROM Company where CompanyId is not null and Name <> '' ORDER BY Name ";

            //   return _GenericRepository.Query(query).AsEnumerable();

            return AppRead_WriteDbConn.Query(query);
        }

        //public  async Task<IEnumerable<Company?>> Company_List<T>(T? Entty)
        //{
        //    string query = @"SELECT * FROM Company";

        //    return await AppRead_WriteDbConn.QueryAsync<Company?>(query); 
        //}


    }
}