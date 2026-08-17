using DAL.Models;
using DAL.VMModel;
using System.Collections.Generic;

namespace Service.IServices
{
    public interface INameAgtAccSetup_Svr
    {
        public IList<BuyerGroup?> GetAllBuyerGroup(BuyerGroup? Entity);
        public IList<SupplierGroup?> GetAllSupplierGroup(SupplierGroup? Entity);
        public IList<Department?> GetAllDepartment(Department? Entity);
        public IEnumerable<T?> GetLocation<T>(T? Entty);
        public IList<AccountsAnalysisGroup?> GetAllAnalysisGroup(AccountsAnalysisGroup? Entity);


        public IEnumerable<T?> GetAccountHead<T>(T? Entty);

        public IList<NameAgtAccSetupSend_VM?> GetAccNamePermitsByAccId(NameAgtAccSetupSend_VM? Entity);
        public int? HandlePermissions(NameAgtAccPermitPost_VM? obj);

    }
}
