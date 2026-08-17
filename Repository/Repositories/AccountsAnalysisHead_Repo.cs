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
    public class AccountsAnalysisHead_Repo : GenericRepository<AccountsAnalysisHead>, IAccountsAnalysisHead_Repo
    {
        private new readonly DB_Context _context;
        private readonly IAppRead_WriteDbConn<AccountsAnalysisHead> AppRead_WriteDbConn;
        private readonly IAppRead_WriteDbConn<InputOptions_VM> AppRead_WriteDbConnInpOpts;



        public AccountsAnalysisHead_Repo(DB_Context context) : base(context)
        {
            _context = context;
            AppRead_WriteDbConn = new AppRead_WriteDbConn<AccountsAnalysisHead>(_context);
            AppRead_WriteDbConnInpOpts = new AppRead_WriteDbConn<InputOptions_VM>(_context);
        }

        public IList<AccountsAnalysisHead?> GetRowsByGroupId(AccountsAnalysisHead? obj)
        {
            string query = @"Select * from Accounts_AnalysisHead where AnalysisGroupId=@AnalysisGroupId and CompanyId=@CompanyId and LocationId=@LocationId and AnalysisHeadId is not null and Name <> '' ORDER BY Name";

            return (IList<AccountsAnalysisHead?>)AppRead_WriteDbConn.Query(query, obj!);
        }

        public IList<InputOptions_VM?> GetRowsByIdCustModel(RequiredInputInfos_VM? obj, int count)
        {
            string query = @"SELECT CONCAT(Name, ' (Code: ', COALESCE(NULLIF(Code, ''), 'None'), ')') AS Name, '" + obj!.InputName +"' as InputName, 'AccountsAnalysis"+count+ "' as PropertyName,AnalysisHeadId as Id FROM Accounts_AnalysisHead where AnalysisGroupId=@QueryFieldVal and AnalysisHeadId is not null and Name <> '' and CompanyId=@CompanyId ORDER BY Name";

            return (IList<InputOptions_VM?>)AppRead_WriteDbConnInpOpts.Query(query, obj);
        }

        //POST
        public int? AddNewAnalysisHead(AccountsAnalysisHead? Entity)
        {
            string query = @"insert into Accounts_AnalysisHead
                            (AnalysisGroupId, Code, Name, Notes, CompanyId, LocationId, EntryBy, DateOfEntry)
                            VALUES
                            (@AnalysisGroupId, @Code, @Name, @Notes, @CompanyId, @LocationId, @EntryBy, @DateOfEntry)";
            return AppRead_WriteDbConn.Execute(query, Entity!);
        }
        //@"UPDATE VoucherDetail SET Particulars = @Particulars, AccountsId=@AccountsId, Debit=@Debit, Credit=@Credit, ProjectId=@ProjectId, EmployeeId=@EmployeeId,LocationId=@LocationId,BuyerId=@BuyerId,SupplierId=@SupplierId, AccountsAnalysis1=@AccountsAnalysis1, AccountsAnalysis2=@AccountsAnalysis2 WHERE (VoucherDetailId = @VoucherDetailId )";

        public int? UpdateAnalysisHead(AccountsAnalysisHead? Entity)
        {
            try {
                string query = @"Update Accounts_AnalysisHead Set Code=@Code, Name=@Name, Notes=@Notes where (AnalysisHeadId=@AnalysisHeadId)";
                return AppRead_WriteDbConn.Execute(query, Entity!);
            }
            catch(Exception ex)
            {
                return 1;
            }
            
        }

        public int? DeleteAnalysisHeadById(AccountsAnalysisHead? Entity)
        {
            string query = @"delete from Accounts_AnalysisHead
                            where AnalysisHeadId=@AnalysisHeadId";
            return AppRead_WriteDbConn.Execute(query, Entity!);
        }

        public int? DeleteAnalysisHeadsByGroupId(AccountsAnalysisHead? Entity)
        {
            string query = @"delete from Accounts_AnalysisHead
                            where AnalysisGroupId=@AnalysisGroupId";
            return AppRead_WriteDbConn.Execute(query, Entity!);
        }

    }
}
