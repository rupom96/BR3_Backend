using DAL.DBContext;
using DAL.Interfaces;
using DAL.Models;
using DAL.Repositories;
using DAL.VMModel;
using Repository.Interfaces;
using Repository.VM_Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.VM_Repositories
{
    public class V_AnalysisGroupByAccId_VMRepo : GenericRepository<V_AnalysisGroupByAccId_VM>, IV_AnalysisGroupByAccId_VMRepo
    {
        private new readonly DB_Context _context;
        private readonly IAppRead_WriteDbConn<V_AnalysisGroupByAccId_VM> AppRead_WriteDbConn;
        private readonly IAppRead_WriteDbConn<V_AnalysisGroupByAccIdMoreInfo_VM> AppRead_WriteDbConnMoreInfo;

        public V_AnalysisGroupByAccId_VMRepo(DB_Context context) : base(context)
        {
            _context = context;
            AppRead_WriteDbConn = new AppRead_WriteDbConn<V_AnalysisGroupByAccId_VM>(_context);
            AppRead_WriteDbConnMoreInfo = new AppRead_WriteDbConn<V_AnalysisGroupByAccIdMoreInfo_VM>(_context);
        }
        public IList<V_AnalysisGroupByAccId_VM> GetRowsByAccId(V_AnalysisGroupByAccId_VM? obj)
        {
            //string query = @"select * from V_AnalysisGroupByAccId where AccountsId=@AccountsId and LocationId=@LocationId and CompanyId=@CompanyId";

            //string query = @"SELECT DISTINCT dbo.Accounts_AnalysisHeadAssign.AccountsId, dbo.Accounts_AnalysisGroup.AnalysisGroupId, dbo.Accounts_AnalysisGroup.Name, dbo.Accounts_AnalysisGroup.CompanyId, dbo.Accounts_AnalysisGroup.LocationId
            //                FROM     dbo.Accounts_AnalysisGroup RIGHT OUTER JOIN
            //                                  dbo.Accounts_AnalysisHead ON dbo.Accounts_AnalysisGroup.AnalysisGroupId = dbo.Accounts_AnalysisHead.AnalysisGroupId RIGHT OUTER JOIN
            //                                  dbo.Accounts_AnalysisHeadAssign ON dbo.Accounts_AnalysisHead.AnalysisHeadId = dbo.Accounts_AnalysisHeadAssign.AnalysisHeadId
            //                WHERE(dbo.Accounts_AnalysisGroup.CompanyId = @CompanyId) AND(dbo.Accounts_AnalysisGroup.LocationId = @LocationId) AND(dbo.Accounts_AnalysisHeadAssign.AccountsId = @AccountsId)";

            
            
            //after removing location
            string query = @"SELECT DISTINCT dbo.Accounts_AnalysisHeadAssign.AccountsId, dbo.Accounts_AnalysisGroup.AnalysisGroupId, dbo.Accounts_AnalysisGroup.Name, dbo.Accounts_AnalysisGroup.CompanyId, dbo.Accounts_AnalysisGroup.LocationId
                            FROM     dbo.Accounts_AnalysisGroup RIGHT OUTER JOIN
                                              dbo.Accounts_AnalysisHead ON dbo.Accounts_AnalysisGroup.AnalysisGroupId = dbo.Accounts_AnalysisHead.AnalysisGroupId RIGHT OUTER JOIN
                                              dbo.Accounts_AnalysisHeadAssign ON dbo.Accounts_AnalysisHead.AnalysisHeadId = dbo.Accounts_AnalysisHeadAssign.AnalysisHeadId
                            WHERE(dbo.Accounts_AnalysisGroup.CompanyId = @CompanyId) AND(dbo.Accounts_AnalysisHeadAssign.AccountsId = @AccountsId)";


            return (IList<V_AnalysisGroupByAccId_VM>)AppRead_WriteDbConn.Query(query, obj!);
        }

        public IList<V_AnalysisGroupByAccIdMoreInfo_VM>? GetSingleRowByAccHeadId(V_AnalysisGroupByAccIdMoreInfo_VM? obj)
        {
            //string query = @"select * from V_AnalysisGroupByAccId where AccountsId=@AccountsId and LocationId=@LocationId and CompanyId=@CompanyId";
            try
            {
                //string query = @"select TOP 1 * from V_AnalysisGroupByAccId where AnalysisHeadId=@AnalysisHeadId and AccountsId=@AccountsId and CompanyId=@CompanyId and LocationId=@LocationId"; //rupom changed this at 3pm night
                string query = @"SELECT V_AnalysisGroupByAccId.AccountsId,V_AnalysisGroupByAccId.AnalysisGroupId,V_AnalysisGroupByAccId.InputName,V_AnalysisGroupByAccId.CompanyId,V_AnalysisGroupByAccId.LocationId, subquery.AnalysisHeadId, subquery.OptionName 
                                FROM V_AnalysisGroupByAccId
                                JOIN (
                                SELECT        dbo.Accounts_AnalysisHead.AnalysisHeadId, dbo.Accounts_AnalysisHead.AnalysisGroupId, dbo.Accounts_AnalysisHead.Name AS OptionName
                                FROM            dbo.Accounts_AnalysisHead INNER JOIN
				                                dbo.Accounts_AnalysisGroup ON dbo.Accounts_AnalysisHead.AnalysisGroupId = dbo.Accounts_AnalysisGroup.AnalysisGroupId
                                WHERE        (dbo.Accounts_AnalysisHead.AnalysisHeadId = @AnalysisHeadId) AND (dbo.Accounts_AnalysisHead.CompanyId = @CompanyId) AND (dbo.Accounts_AnalysisHead.LocationId = @LocationId)
                                ) subquery ON V_AnalysisGroupByAccId.AnalysisGroupId = subquery.AnalysisGroupId
                                WHERE V_AnalysisGroupByAccId.AccountsId=@AccountsId and V_AnalysisGroupByAccId.CompanyId=@CompanyId and V_AnalysisGroupByAccId.LocationId=@LocationId";
                return (IList<V_AnalysisGroupByAccIdMoreInfo_VM>?)AppRead_WriteDbConnMoreInfo.Query(query, obj!);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            
        }
    }
}
