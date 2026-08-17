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
    public class SupplierGroup_Repo : GenericRepository<SupplierGroup>, ISupplierGroup_Repo
    {


        private new readonly DB_Context _context;
        private readonly IAppRead_WriteDbConn<SupplierGroup> AppRead_WriteDbConn;
        //private readonly IAppRead_WriteDbConn<InputOptions_VM> AppRead_WriteDbConnInpOpt;


        public SupplierGroup_Repo(DB_Context context) : base(context)
        {
            _context = context;
            AppRead_WriteDbConn = new AppRead_WriteDbConn<SupplierGroup>(context);
            //AppRead_WriteDbConnInpOpt = new AppRead_WriteDbConn<InputOptions_VM>(_context);
        }

        public IList<SupplierGroup?> AllSupplierGroup(SupplierGroup? Entty)
        {
            string query = @"SELECT Name,SupplierGroupId FROM SupplierGroup where CompanyId=@CompanyId and Name <> '' and SupplierGroupId is not null ORDER BY Name";
            return (IList<SupplierGroup?>)AppRead_WriteDbConn.Query(query, Entty!);
        }

    }
}
