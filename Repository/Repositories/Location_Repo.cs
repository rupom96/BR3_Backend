using DAL.DBContext;
using DAL.Interfaces;
using DAL.Models;
using DAL.VMModel;

using DAL.Repositories;
using Repository.Interfaces;
using static NPOI.HSSF.UserModel.HeaderFooter;

namespace Repository.Repositories
{
    public class Location_Repo : GenericRepository<Location>, ILocation
    {
        private new readonly DB_Context _context;
        private IAppRead_WriteDbConn<Location> AppRead_WriteDbConn;
        private readonly IAppRead_WriteDbConn<InputOptions_VM> AppRead_WriteDbConnInpOpt;

        public Location_Repo(DB_Context context) : base(context)
        {
            _context = context;
            AppRead_WriteDbConn = new AppRead_WriteDbConn<Location>(context);
            AppRead_WriteDbConnInpOpt = new AppRead_WriteDbConn<InputOptions_VM>(_context);

        }


        public IEnumerable<Location?> Location_List<T>(T? Entty)
        {
            
            string query = @"SELECT REPLACE(REPLACE(REPLACE(Name, CHAR(10), ''), CHAR(13), ''), CHAR(9), '') as Name ,LocationId FROM Location where CompanyId=@CompanyId and Name <> ''";

            return AppRead_WriteDbConn.Query(query, Entty!);
        }

        public IEnumerable<Location?> GetAllLoginLocation<T>(T? Entty)
        {
            string query = @"SELECT REPLACE(REPLACE(REPLACE(Name, CHAR(10), ''), CHAR(13), ''), CHAR(9), '') as Name ,LocationId, LoginLocation FROM Location  where CompanyId=@CompanyId and Name <> '' and LoginLocation=1";

            return AppRead_WriteDbConn.Query(query, Entty!);
        }
        public IEnumerable<Location?> GetAllLocation<T>(T? Entty)
        {
            string query = @"SELECT REPLACE(REPLACE(REPLACE(Name, CHAR(10), ''), CHAR(13), ''), CHAR(9), '') as Name ,LocationId FROM Location  where CompanyId=@CompanyId and Name <> ''";

            return AppRead_WriteDbConn.Query(query, Entty!);
        }
        public Location? GetLocationById(Location? Entty)
        {
            try {
                string query = @"SELECT REPLACE(REPLACE(REPLACE(Name, CHAR(10), ''), CHAR(13), ''), CHAR(9), '') as Name ,LocationId FROM Location where LocationId=@LocationId and Name <> ''";

                return AppRead_WriteDbConn.QuerySingle(query, Entty!)!;
            }
            catch(Exception ex)
            {
                throw ex;
            }
            
        }

        public IList<InputOptions_VM?> AllLocationCustModel(RequiredInputInfos_VM? Entty)
        {
            string query = @"SELECT CONCAT(Name, ' (Code: ', COALESCE(NULLIF(Code, ''), 'None'), ')') As Name, '" + Entty!.InputName + "' as InputName, 'LocationId' as PropertyName,LocationId as Id FROM Location where LocationId is not null and Name <> '' and CompanyId=@CompanyId ORDER BY Name";

            return (IList<InputOptions_VM?>)AppRead_WriteDbConnInpOpt.Query(query, Entty!);
        }
        public IList<InputOptions_VM?> LocationByDynamicField(RequiredInputInfos_VM? Entty)
        {
            string query = @"SELECT Name, '" + Entty!.InputName + "' as InputName, 'LocationId' as PropertyName,LocationId as Id FROM Location where " + Entty!.QueryField + "=@QueryFieldVal and LocationId is not null and Name <> '' and CompanyId=@CompanyId";

            return (IList<InputOptions_VM?>)AppRead_WriteDbConnInpOpt.Query(query, Entty);
        }


    }
}
