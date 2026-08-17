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
    public class AccountsAnalysisHeadAssign_Repo : GenericRepository<AccountsAnalysisHeadAssign>, IAccountsAnalysisHeadAssign_Repo
    {
        private new readonly DB_Context _context;
        private readonly IAppRead_WriteDbConn<AccountsAnalysisHeadAssign> AppRead_WriteDbConn;
        private readonly IAppRead_WriteDbConn<AccountsAnalysisHeadAssignMOD> AppRead_WriteDbConnMOD;



        public AccountsAnalysisHeadAssign_Repo(DB_Context context) : base(context)
        {
            _context = context;
            AppRead_WriteDbConn = new AppRead_WriteDbConn<AccountsAnalysisHeadAssign>(_context);
            AppRead_WriteDbConnMOD = new AppRead_WriteDbConn<AccountsAnalysisHeadAssignMOD>(_context);
        }

        public int? DeleteRowByJoinedId(AccountsAnalysisHeadAssignMOD? Entity)
        {
            string query = @"DELETE	dbo.Accounts_AnalysisHeadAssign
                            FROM     dbo.Accounts_AnalysisHeadAssign RIGHT OUTER JOIN
                                              dbo.Accounts_AnalysisHead ON dbo.Accounts_AnalysisHeadAssign.AnalysisHeadId = dbo.Accounts_AnalysisHead.AnalysisHeadId RIGHT OUTER JOIN
                                              dbo.Accounts_AnalysisGroup ON dbo.Accounts_AnalysisHead.AnalysisGroupId = dbo.Accounts_AnalysisGroup.AnalysisGroupId AND dbo.Accounts_AnalysisHead.CompanyId = dbo.Accounts_AnalysisGroup.CompanyId AND 
                                              dbo.Accounts_AnalysisHead.LocationId = dbo.Accounts_AnalysisGroup.LocationId
                            WHERE  (dbo.Accounts_AnalysisGroup.AnalysisGroupId = @AnalysisGroupId) AND (NOT (dbo.Accounts_AnalysisHeadAssign.AccountAnalysisAssignId IS NULL))";

            return AppRead_WriteDbConnMOD.Execute(query, Entity!);
        }
    }
}
