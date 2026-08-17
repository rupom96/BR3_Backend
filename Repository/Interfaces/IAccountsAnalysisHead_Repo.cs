using DAL.Models;
using DAL.VMModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    public interface IAccountsAnalysisHead_Repo
    {

        public IList<AccountsAnalysisHead?> GetRowsByGroupId(AccountsAnalysisHead? obj);

        public IList<InputOptions_VM?> GetRowsByIdCustModel(RequiredInputInfos_VM? obj, int count);
        public int? AddNewAnalysisHead(AccountsAnalysisHead? Entity);
        public int? DeleteAnalysisHeadsByGroupId(AccountsAnalysisHead? Entity);
        public int? DeleteAnalysisHeadById(AccountsAnalysisHead? Entity);
        public int? UpdateAnalysisHead(AccountsAnalysisHead? Entity);



    }
}
