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
    public class Brfeature_Repo : GenericRepository<Brfeature>, IBrfeature_Repo
    {
        private new readonly DB_Context _context;
        private readonly IAppRead_WriteDbConn<Brfeature> AppRead_WriteDbConn;
        //private readonly IAppRead_WriteDbConn<AccountCustom_VM> AppRead_WriteDbConnForAccCustVM;



        public Brfeature_Repo(DB_Context context) : base(context)
        {
            _context = context;
            AppRead_WriteDbConn = new AppRead_WriteDbConn<Brfeature>(_context);
            //AppRead_WriteDbConnForAccCustVM = new AppRead_WriteDbConn<AccountCustom_VM>(_context);
        }

        public IList<Brfeature> GetBrFeatures(Brfeature? obj)
        {
            //string query = @"select * from BRFeature where CompanyId=1 and (Name='VariableAccountAnalysis' or Name='CashBankInJournalVoucher' or Name='VariableAccountAnalysisMandatoryInput')";
            string query = @"select * from BRFeature where CompanyId=@CompanyId";

            return (IList < Brfeature >)AppRead_WriteDbConn.Query(query, obj!)!;
        }

    }
}
