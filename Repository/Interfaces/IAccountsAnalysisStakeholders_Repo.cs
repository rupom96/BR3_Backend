using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    public interface IAccountsAnalysisStakeholders_Repo
    {
        public IList<AccountsAnalysisStakeholders> GetRowsByAccId(AccountsAnalysisStakeholders obj);
        public IList<AccountsAnalysisStakeholders>? GetRowsByParams(AccountsAnalysisStakeholders obj);

        public int? UpdateRow(AccountsAnalysisStakeholders obj);
        public int? InsertRow(AccountsAnalysisStakeholders obj);
        public int? DeleteRowByParams(AccountsAnalysisStakeholders obj);

    }
}
