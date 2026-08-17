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
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Repository.VM_Repositories
{
    public class Case2TablesAnalysis_VMRepo : GenericRepository<AccAnalysisMod_VM>, ICase2TablesAnalysis_VMRepo
    {
        private new readonly DB_Context _context;
        private readonly IAppRead_WriteDbConn<AccAnalysisMod_VM> AppRead_WriteDbConn;
        //private readonly IAppRead_WriteDbConn<NameAgtAccSetupSend_VM> AppRead_WriteDbConnMoreInfo;

        public Case2TablesAnalysis_VMRepo(DB_Context context) : base(context)
        {
            _context = context;
            AppRead_WriteDbConn = new AppRead_WriteDbConn<AccAnalysisMod_VM>(_context);
            //AppRead_WriteDbConnMoreInfo = new AppRead_WriteDbConn<NameAgtAccSetupSend_VM>(_context);
        }



        public IList<AccAnalysisMod_VM>? GetRowsByAccId(AccAnalysisMod_VM? obj)
        {

            string sql = @"SELECT DISTINCT 
                                          dbo.Accounts_AnalysisHeadAssign.AccountsId, dbo.Accounts_AnalysisGroup.AnalysisGroupId, dbo.Accounts_AnalysisHead.CompanyId, 
                                          dbo.Accounts_AnalysisHead.LocationId
                        FROM     dbo.Accounts_AnalysisGroup RIGHT OUTER JOIN
                                          dbo.Accounts_AnalysisHead ON dbo.Accounts_AnalysisGroup.CompanyId = dbo.Accounts_AnalysisHead.CompanyId AND dbo.Accounts_AnalysisGroup.LocationId = dbo.Accounts_AnalysisHead.LocationId AND 
                                          dbo.Accounts_AnalysisGroup.AnalysisGroupId = dbo.Accounts_AnalysisHead.AnalysisGroupId RIGHT OUTER JOIN
                                          dbo.Accounts_AnalysisHeadAssign ON dbo.Accounts_AnalysisHead.AnalysisHeadId = dbo.Accounts_AnalysisHeadAssign.AnalysisHeadId
                        WHERE  (dbo.Accounts_AnalysisHeadAssign.AccountsId = @AccountsId)";
            return (IList<AccAnalysisMod_VM>?)AppRead_WriteDbConn.Query(sql, obj!);

        }




        public int? DeleteMatchedAllRows(AccAnalysisMod_VM? obj)
        {
            string sql = @"DELETE	dbo.Accounts_AnalysisHeadAssign
                        FROM     dbo.Accounts_AnalysisGroup RIGHT OUTER JOIN
                                          dbo.Accounts_AnalysisHead ON dbo.Accounts_AnalysisGroup.CompanyId = dbo.Accounts_AnalysisHead.CompanyId AND dbo.Accounts_AnalysisGroup.LocationId = dbo.Accounts_AnalysisHead.LocationId AND 
                                          dbo.Accounts_AnalysisGroup.AnalysisGroupId = dbo.Accounts_AnalysisHead.AnalysisGroupId RIGHT OUTER JOIN
                                          dbo.Accounts_AnalysisHeadAssign ON dbo.Accounts_AnalysisHead.AnalysisHeadId = dbo.Accounts_AnalysisHeadAssign.AnalysisHeadId
                        WHERE  (dbo.Accounts_AnalysisHeadAssign.AccountsId = @AccountsId and Accounts_AnalysisHead.CompanyId=@CompanyId and Accounts_AnalysisHead.LocationId=@LocationId)";
            return AppRead_WriteDbConn.Execute(sql, obj!);

        }
        public int? DeleteRowsByAnalysisGroupIdAndAccId(AccAnalysisMod_VM? obj)
        {
            string sql = @"DELETE	dbo.Accounts_AnalysisHeadAssign
                        FROM     dbo.Accounts_AnalysisGroup RIGHT OUTER JOIN
                                          dbo.Accounts_AnalysisHead ON dbo.Accounts_AnalysisGroup.CompanyId = dbo.Accounts_AnalysisHead.CompanyId AND dbo.Accounts_AnalysisGroup.LocationId = dbo.Accounts_AnalysisHead.LocationId AND 
                                          dbo.Accounts_AnalysisGroup.AnalysisGroupId = dbo.Accounts_AnalysisHead.AnalysisGroupId RIGHT OUTER JOIN
                                          dbo.Accounts_AnalysisHeadAssign ON dbo.Accounts_AnalysisHead.AnalysisHeadId = dbo.Accounts_AnalysisHeadAssign.AnalysisHeadId
                        WHERE  (dbo.Accounts_AnalysisHeadAssign.AccountsId = @AccountsId and dbo.Accounts_AnalysisGroup.AnalysisGroupId=@AnalysisGroupId  and Accounts_AnalysisHead.CompanyId=@CompanyId and Accounts_AnalysisHead.LocationId=@LocationId)";
            return AppRead_WriteDbConn.Execute(sql, obj!);
        }

        public int? InsertRow(AccAnalysisMod_VM? obj)
        {
            string sql = @"insert into Accounts_AnalysisHeadAssign
                            (AnalysisHeadId, AccountsId, AnalysisLayer, EntryBy, DateOfEntry)
                            VALUES
                            ((select top 1 AnalysisHeadId from Accounts_AnalysisHead where AnalysisGroupId=@AnalysisGroupId and CompanyId=@CompanyId and LocationId=@LocationId),@AccountsId,'Layer-1',@EntryBy, @DateOfEntry)";
            return AppRead_WriteDbConn.Execute(sql, obj!);

        }
    }
}
