using DAL.Models;
using DAL.VMModel;



namespace Repository.Interfaces
{
    public interface ISupplier_Repo
    {
        public IEnumerable<Supplier?> GetAllSupplier<T>(T? Entty);
        public IList<InputOptions_VM?> AllSupplierCustModel(RequiredInputInfos_VM? Entty);
        public IList<InputOptions_VM?> SupplierByDynamicField(RequiredInputInfos_VM? Entty);


    }
}
