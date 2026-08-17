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
    public class HeadIdExistsInVoucherDet_VMRepo : GenericRepository<HeadIdExistsInVoucherDet_VM>, IHeadIdExistsInVoucherDet_VMRepo
    {
        private new readonly DB_Context _context;
        private readonly IAppRead_WriteDbConn<HeadIdExistsInVoucherDet_VM> AppRead_WriteDbConn;
        //private readonly IAppRead_WriteDbConn<NameAgtAccSetupSend_VM> AppRead_WriteDbConnMoreInfo;

        public HeadIdExistsInVoucherDet_VMRepo(DB_Context context) : base(context)
        {
            _context = context;
            AppRead_WriteDbConn = new AppRead_WriteDbConn<HeadIdExistsInVoucherDet_VM>(_context);
            //AppRead_WriteDbConnMoreInfo = new AppRead_WriteDbConn<NameAgtAccSetupSend_VM>(_context);
        }



        public IList<HeadIdExistsInVoucherDet_VM>? GetRowsByGroupId(HeadIdExistsInVoucherDet_VM? obj)
        {
            var sql = @"SELECT dbo.Accounts_AnalysisGroup.AnalysisGroupId, dbo.Accounts_AnalysisGroup.Name, dbo.VoucherDetail.AccountsAnalysis1 AS AccountsAnalysis
                            FROM     dbo.Accounts_AnalysisGroup LEFT OUTER JOIN
                                              dbo.Accounts_AnalysisHead ON dbo.Accounts_AnalysisGroup.AnalysisGroupId = dbo.Accounts_AnalysisHead.AnalysisGroupId LEFT OUTER JOIN
                                              dbo.VoucherDetail ON dbo.Accounts_AnalysisHead.AnalysisHeadId = dbo.VoucherDetail.AccountsAnalysis1
                            WHERE  (NOT (dbo.VoucherDetail.AccountsAnalysis1 IS NULL)) and (dbo.Accounts_AnalysisGroup.AnalysisGroupId=@AnalysisGroupId)

                            UNION

                            SELECT dbo.Accounts_AnalysisGroup.AnalysisGroupId, dbo.Accounts_AnalysisGroup.Name, dbo.VoucherDetail.AccountsAnalysis2 AS AccountsAnalysis
                            FROM     dbo.Accounts_AnalysisGroup LEFT OUTER JOIN
                                              dbo.Accounts_AnalysisHead ON dbo.Accounts_AnalysisGroup.AnalysisGroupId = dbo.Accounts_AnalysisHead.AnalysisGroupId LEFT OUTER JOIN
                                              dbo.VoucherDetail ON dbo.Accounts_AnalysisHead.AnalysisHeadId = dbo.VoucherDetail.AccountsAnalysis2
                            WHERE  (NOT (dbo.VoucherDetail.AccountsAnalysis2 IS NULL)) and (dbo.Accounts_AnalysisGroup.AnalysisGroupId=@AnalysisGroupId)";

            return (IList<HeadIdExistsInVoucherDet_VM>?)AppRead_WriteDbConn.Query(sql, obj!);
        }
    }
}
