using DAL.DBContext;
using DAL.Interfaces;
using DAL.Repositories;
using DAL.VMModel;
using Repository.VM_Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.VM_Repositories
{
    public class NameAgtAccSetupSend_VMRepo : GenericRepository<NameAgtAccSetupSend_VM>, INameAgtAccSetupSend_VMRepo
    {
        private new readonly DB_Context _context;
        private readonly IAppRead_WriteDbConn<NameAgtAccSetupSend_VM> AppRead_WriteDbConn;
        //private readonly IAppRead_WriteDbConn<NameAgtAccSetupSend_VM> AppRead_WriteDbConnMoreInfo;

        public NameAgtAccSetupSend_VMRepo(DB_Context context) : base(context)
        {
            _context = context;
            AppRead_WriteDbConn = new AppRead_WriteDbConn<NameAgtAccSetupSend_VM>(_context);
            //AppRead_WriteDbConnMoreInfo = new AppRead_WriteDbConn<NameAgtAccSetupSend_VM>(_context);
        }

        public IList<NameAgtAccSetupSend_VM?> GetAllRowsByAccId(NameAgtAccSetupSend_VM? obj)
        {
            //            string query = @"SELECT DISTINCT 
            //                         dbo.Accounts_AnalysisHeadAssign.AccountsId, dbo.Accounts.Name AS AccountsName, 'AccountsAnalysis' AS DefaultGroup, dbo.Accounts_AnalysisGroup.Name AS SubGroupName, 
            //                         dbo.Accounts_AnalysisGroup.AnalysisGroupId AS SubGroupId, dbo.Accounts_AnalysisHead.CompanyId, dbo.Accounts_AnalysisHead.LocationId
            //FROM         dbo.Accounts INNER JOIN
            //                         dbo.Accounts_AnalysisHeadAssign ON dbo.Accounts.AccountsId = dbo.Accounts_AnalysisHeadAssign.AccountsId LEFT OUTER JOIN
            //                         dbo.Accounts_AnalysisGroup RIGHT OUTER JOIN
            //                         dbo.Accounts_AnalysisHead ON dbo.Accounts_AnalysisGroup.CompanyId = dbo.Accounts_AnalysisHead.CompanyId AND 
            //                         dbo.Accounts_AnalysisGroup.LocationId = dbo.Accounts_AnalysisHead.LocationId AND 
            //                         dbo.Accounts_AnalysisGroup.AnalysisGroupId = dbo.Accounts_AnalysisHead.AnalysisGroupId ON 
            //                         dbo.Accounts_AnalysisHeadAssign.AnalysisHeadId = dbo.Accounts_AnalysisHead.AnalysisHeadId
            //WHERE     (dbo.Accounts_AnalysisHead.CompanyId = @CompanyId) AND (dbo.Accounts_AnalysisHead.LocationId = @LocationId) AND (dbo.Accounts_AnalysisHeadAssign.AccountsId=@AccountsId)

            //UNION

            //SELECT DISTINCT  dbo.Accounts_Analysis_StakeHolders.AccountsId, dbo.Accounts.Name AS AccountsName, dbo.Accounts_Analysis_StakeHolders.DefaultGroup, 
            //                         dbo.Accounts_Analysis_StakeHolders.SubGroupName, dbo.Accounts_Analysis_StakeHolders.SubGroupId, dbo.Accounts_Analysis_StakeHolders.CompanyId, 
            //                         dbo.Accounts_Analysis_StakeHolders.LocationId
            //FROM         dbo.Accounts_Analysis_StakeHolders LEFT OUTER JOIN
            //                         dbo.Accounts ON dbo.Accounts_Analysis_StakeHolders.AccountsId = dbo.Accounts.AccountsId
            //WHERE     (dbo.Accounts_Analysis_StakeHolders.LocationId = @LocationId) AND (dbo.Accounts_Analysis_StakeHolders.CompanyId = @CompanyId) AND (dbo.Accounts_Analysis_StakeHolders.AccountsId =@AccountsId)

            //ORDER BY AccountsId";




            //without location

            string query = @"SELECT DISTINCT 
                         dbo.Accounts_AnalysisHeadAssign.AccountsId, dbo.Accounts.Name AS AccountsName, 'AccountsAnalysis' AS DefaultGroup, dbo.Accounts_AnalysisGroup.Name AS SubGroupName, 
                         dbo.Accounts_AnalysisGroup.AnalysisGroupId AS SubGroupId, dbo.Accounts_AnalysisHead.CompanyId, dbo.Accounts_AnalysisHead.LocationId
FROM         dbo.Accounts INNER JOIN
                         dbo.Accounts_AnalysisHeadAssign ON dbo.Accounts.AccountsId = dbo.Accounts_AnalysisHeadAssign.AccountsId LEFT OUTER JOIN
                         dbo.Accounts_AnalysisGroup RIGHT OUTER JOIN
                         dbo.Accounts_AnalysisHead ON dbo.Accounts_AnalysisGroup.CompanyId = dbo.Accounts_AnalysisHead.CompanyId AND 
                         dbo.Accounts_AnalysisGroup.LocationId = dbo.Accounts_AnalysisHead.LocationId AND 
                         dbo.Accounts_AnalysisGroup.AnalysisGroupId = dbo.Accounts_AnalysisHead.AnalysisGroupId ON 
                         dbo.Accounts_AnalysisHeadAssign.AnalysisHeadId = dbo.Accounts_AnalysisHead.AnalysisHeadId
WHERE     (dbo.Accounts_AnalysisHead.CompanyId = @CompanyId) AND (dbo.Accounts_AnalysisHeadAssign.AccountsId=@AccountsId)

UNION

SELECT DISTINCT  dbo.Accounts_Analysis_StakeHolders.AccountsId, dbo.Accounts.Name AS AccountsName, dbo.Accounts_Analysis_StakeHolders.DefaultGroup, 
                         dbo.Accounts_Analysis_StakeHolders.SubGroupName, dbo.Accounts_Analysis_StakeHolders.SubGroupId, dbo.Accounts_Analysis_StakeHolders.CompanyId, 
                         dbo.Accounts_Analysis_StakeHolders.LocationId
FROM         dbo.Accounts_Analysis_StakeHolders LEFT OUTER JOIN
                         dbo.Accounts ON dbo.Accounts_Analysis_StakeHolders.AccountsId = dbo.Accounts.AccountsId
WHERE       (dbo.Accounts_Analysis_StakeHolders.CompanyId = @CompanyId) AND (dbo.Accounts_Analysis_StakeHolders.AccountsId =@AccountsId)

ORDER BY AccountsId";

            return (IList<NameAgtAccSetupSend_VM?>)AppRead_WriteDbConn.Query(query, obj!);
        }

    }
}
