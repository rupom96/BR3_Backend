using DAL.DBContext;
using DAL.Interfaces;
using DAL.Models;
using DAL.Repositories;
using DAL.VMModel;
using Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories
{
    public class BuyerGroup_Repo : GenericRepository<BuyerGroup>, IBuyerGroup_Repo
    {
        private new readonly DB_Context _context;
        private readonly IAppRead_WriteDbConn<BuyerGroup> AppRead_WriteDbConn;
        //private readonly IAppRead_WriteDbConn<InputOptions_VM> AppRead_WriteDbConnInpOpt;



        public BuyerGroup_Repo(DB_Context context) : base(context)
        {
            _context = context;
            AppRead_WriteDbConn = new AppRead_WriteDbConn<BuyerGroup>(context);
            //AppRead_WriteDbConnInpOpt = new AppRead_WriteDbConn<InputOptions_VM>(_context);
        }

        public IList<BuyerGroup?> AllBuyerGroup(BuyerGroup? Entty)
        {
            string query = @"SELECT Name,BuyerGroupId FROM BuyerGroup where CompanyId=@CompanyId and Name <> '' ORDER BY Name";
            return (IList<BuyerGroup?>)AppRead_WriteDbConn.Query(query, Entty!);
        }


    }
}
