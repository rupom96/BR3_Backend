using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    public interface IAccountsAnalysisGroup_Repo
    {
        public IList<AccountsAnalysisGroup?> GetAnalysisGroups(AccountsAnalysisGroup? Entity);
        public int? AddNewAnalysisGroup(AccountsAnalysisGroup? Entity);
        public int? DeleteAnalysisGroup(AccountsAnalysisGroup? Entity);
    }
}
