using DAL.Models;
using DAL.VMModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.IServices
{
    public interface IAnalysisHeadAndGroup_Svr
    {
        public IList<AccountsAnalysisGroup?> GetAllAnalysisGroups(AccountsAnalysisGroup? Entity);
        public IList<AccountsAnalysisHead?> GetAnalysisHeadByGroupId(AccountsAnalysisHead? Entity);
        public int? AddNewAnalysisGroup(AccountsAnalysisGroup? obj);
        public int? AddNewAnalysisHead(AccountsAnalysisHead? obj);
        public int? UpdateAnalysisHead(AccountsAnalysisHead? obj);
        public int? DeleteAnalysisGroup(AccountsAnalysisGroup? obj);
        public string? DeleteAnalysisHead(AccountsAnalysisHead? obj);

        public IList<HeadIdExistsInVoucherDet_VM> CheckIfHeadExistsByGroup(HeadIdExistsInVoucherDet_VM? obj);

    }
}
