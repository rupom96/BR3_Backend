using DAL.Models;
using DAL.VMModel;



namespace Repository.Interfaces
{
    public interface IBuyer_Repo
    {
        public IEnumerable<Buyer?> GetAllBuyer<T>(T? Entty);
        public IList<InputOptions_VM?> BuyerByDynamicField(RequiredInputInfos_VM? Entty);
        public IList<InputOptions_VM?> AllBuyerCustModel(RequiredInputInfos_VM? Entty);


    }
}

