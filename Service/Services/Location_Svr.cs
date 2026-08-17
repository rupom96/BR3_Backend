using DAL.DBContext;
using Repository.Interfaces;
using Repository.Repositories;
using Service.IServices;

namespace Service.Services
{
    public class Location_Svr : ILocation_Svr
    {
        private readonly DB_Context _context;
        public ILocation _Location_Repo { get; private set; }
        public Location_Svr(DB_Context context)
        {
            _context = context;
            _Location_Repo = new Location_Repo(context);
        }


        public IEnumerable<T?> Location_<T>(T? Entty)
        {
            return (IEnumerable<T?>)_Location_Repo.Location_List<T?>(Entty).AsEnumerable();

        }
    }
}
