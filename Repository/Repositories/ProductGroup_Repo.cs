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
    public class ProductGroup_Repo : GenericRepository<ProductGroup>, IProductGroup_Repo
    {
        private new readonly DB_Context _context;
        private readonly IAppRead_WriteDbConn<ProductGroup> AppRead_WriteDbConn;


        public ProductGroup_Repo(DB_Context context) : base(context)
        {
            _context = context;
            AppRead_WriteDbConn = new AppRead_WriteDbConn<ProductGroup>(_context);
        }


        public IList<ProductGroup> GetAllProductGroups(ProductGroup obj)
        {
            string query = @"select * from ProductGroup where CompanyId=@CompanyId and Name <>'' ORDER BY Name";
            return (IList<ProductGroup>)AppRead_WriteDbConn.Query(query, obj!);
        }
    }
}
