using DAL.DBContext;
using DAL.Interfaces;
using DAL.Models;
using DAL.Repositories;
using NPOI.POIFS.FileSystem;
using Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories
{
    public class AccountsAnalysisStakeholders_Repo : GenericRepository<AccountsAnalysisStakeholders>, IAccountsAnalysisStakeholders_Repo
    {
        private new readonly DB_Context _context;
        private readonly IAppRead_WriteDbConn<AccountsAnalysisStakeholders> AppRead_WriteDbConn;


        public AccountsAnalysisStakeholders_Repo(DB_Context context) : base(context)
        {
            _context = context;
            AppRead_WriteDbConn = new AppRead_WriteDbConn<AccountsAnalysisStakeholders>(_context);
        }


        public IList<AccountsAnalysisStakeholders> GetRowsByAccId(AccountsAnalysisStakeholders obj)
        {
            try
            {
                //string query = @"select distinct * from Accounts_Analysis_Stakeholders where AccountsId=@AccountsId and CompanyId=@CompanyId and LocationId=@LocationId";

                //removing location filter, thats why we are disticting without selecting location id
                string query = @"select distinct DefaultGroup, SubGroupId,SubGroupName, CompanyId, AccountsId from Accounts_Analysis_Stakeholders where AccountsId=@AccountsId and CompanyId=@CompanyId";

                return (IList<AccountsAnalysisStakeholders>)AppRead_WriteDbConn.Query(query, obj);
            }
            
            catch(Exception e){
                throw e;
            }
        }
        public IList<AccountsAnalysisStakeholders>? GetRowsByParams(AccountsAnalysisStakeholders obj)
        {
            try
            {
                //string query = @"select * from Accounts_Analysis_Stakeholders 
                //                  where AccountsId=@AccountsId and DefaultGroup=@DefaultGroup and CompanyId=@CompanyId and LocationId=@LocationId";

                //removing location filter
                string query = @"select * from Accounts_Analysis_Stakeholders 
                                  where AccountsId=@AccountsId and DefaultGroup=@DefaultGroup and CompanyId=@CompanyId";

                return (IList<AccountsAnalysisStakeholders>?)AppRead_WriteDbConn.Query(query, obj);
            }

            catch (Exception e)
            {
                throw e;
            }
        }

        //POST

        public int? InsertRow(AccountsAnalysisStakeholders obj)
        {
            try
            {
                string query = @"INSERT INTO Accounts_Analysis_Stakeholders
                              (AccountsId, DefaultGroup, SubGroupName, SubGroupId, CompanyId, LocationId)
                              VALUES              
                              (@AccountsId,@DefaultGroup,@SubGroupName,@SubGroupId,@CompanyId,@LocationId)";
                //return (IList<AccountsAnalysisStakeholders>)AppRead_WriteDbConn.Query(query, obj);
                return AppRead_WriteDbConn.Execute(query, obj!);
            }

            catch (Exception e)
            {
                throw e;
            }
        }

        public int? UpdateRow(AccountsAnalysisStakeholders obj)
        {
            try
            {
                string query = @"Update Accounts_Analysis_Stakeholders 
                                SET     SubGroupName=@SubGroupName, SubGroupId=@SubGroupId, CompanyId=@CompanyId, LocationId=@LocationId
                                WHERE   AccountsAnalysisStakeHoldersId=@AccountsAnalysisStakeHoldersId";
                //return (IList<AccountsAnalysisStakeholders>)AppRead_WriteDbConn.Query(query, obj);
                return AppRead_WriteDbConn.Execute(query, obj!);
            }

            catch (Exception e)
            {
                throw e;
            }
        }

        public int? DeleteRowByParams(AccountsAnalysisStakeholders obj)
        {
            try
            {
                //string query = @"Delete Accounts_Analysis_Stakeholders 
                //                WHERE   AccountsId=@AccountsId and DefaultGroup=@DefaultGroup and LocationId=@LocationId and CompanyId=@CompanyId";

                //after removing location filter
                string query = @"Delete Accounts_Analysis_Stakeholders 
                                WHERE   AccountsId=@AccountsId and DefaultGroup=@DefaultGroup and CompanyId=@CompanyId";

                //return (IList<AccountsAnalysisStakeholders>)AppRead_WriteDbConn.Query(query, obj);
                return AppRead_WriteDbConn.Execute(query, obj!);
            }

            catch (Exception e)
            {
                throw e;
            }
        }

    }
}
