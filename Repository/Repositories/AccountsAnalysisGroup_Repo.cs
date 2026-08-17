using DAL.DBContext;
using DAL.Interfaces;
using DAL.Models;
using DAL.Repositories;
using NPOI.POIFS.FileSystem;
using Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories
{
    public class AccountsAnalysisGroup_Repo : GenericRepository<AccountsAnalysisGroup>, IAccountsAnalysisGroup_Repo
    {

        private new readonly DB_Context _context;
        private readonly IAppRead_WriteDbConn<AccountsAnalysisGroup> AppRead_WriteDbConn;
        //private readonly IAppRead_WriteDbConn<InputOptions_VM> AppRead_WriteDbConnInpOpt;



        public AccountsAnalysisGroup_Repo(DB_Context context) : base(context)
        {
            _context = context;
            AppRead_WriteDbConn = new AppRead_WriteDbConn<AccountsAnalysisGroup>(context);
            //AppRead_WriteDbConnInpOpt = new AppRead_WriteDbConn<InputOptions_VM>(_context);
        }



        public IList<AccountsAnalysisGroup?> GetAnalysisGroups(AccountsAnalysisGroup? Entity)
        {
            string query = @"SELECT Name,AnalysisGroupId FROM Accounts_AnalysisGroup where CompanyId=@CompanyId and LocationId=@LocationId and Name<>'' and AnalysisGroupId is not null ORDER BY Name";
            return (IList<AccountsAnalysisGroup?>)AppRead_WriteDbConn.Query(query, Entity!);
        }

        //POST
        public int? AddNewAnalysisGroup(AccountsAnalysisGroup? Entity)
        {
            string query = @"insert into Accounts_AnalysisGroup
                            (Code, Name, CompanyId, LocationId, EntryBy, DateOfEntry)
                            VALUES
                            (@Code, @Name, @CompanyId, @LocationId, @EntryBy, @DateOfEntry)";
            return AppRead_WriteDbConn.Execute(query, Entity!);
        }

        public int? DeleteAnalysisGroup(AccountsAnalysisGroup? Entity)
        {
            string query = @"delete from Accounts_AnalysisGroup
                            where AnalysisGroupId=@AnalysisGroupId";
            return AppRead_WriteDbConn.Execute(query, Entity!);
        }

    }
}
