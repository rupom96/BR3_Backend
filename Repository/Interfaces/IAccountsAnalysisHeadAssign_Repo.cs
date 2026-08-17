using DAL.Models;
using DAL.VMModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    public interface IAccountsAnalysisHeadAssign_Repo
    {
        public int? DeleteRowByJoinedId(AccountsAnalysisHeadAssignMOD? Entity);
    }
}
