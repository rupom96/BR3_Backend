using DAL.Models;
using DAL.VMModel;


namespace Repository.Interfaces
{
    public interface ILocation
    {
        IEnumerable<Location?> Location_List<T>(T? Entty);
        public IEnumerable<Location?> GetAllLoginLocation<T>(T? Entty);
        public IEnumerable<Location?> GetAllLocation<T>(T? Entty);
        public Location? GetLocationById(Location? Entty);
        public IList<InputOptions_VM?> AllLocationCustModel(RequiredInputInfos_VM? Entty);
        public IList<InputOptions_VM?> LocationByDynamicField(RequiredInputInfos_VM? Entty);
    }
}
