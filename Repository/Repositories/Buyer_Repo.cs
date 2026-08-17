
using DAL.DBContext;
using DAL.Interfaces;
using DAL.Models;
using DAL.Repositories;
using DAL.VMModel;
using Repository.Interfaces;


namespace Repository.Repositories
{
    public class Buyer_Repo : GenericRepository<Buyer>, IBuyer_Repo
    {


        private new readonly DB_Context _context;
        private readonly IAppRead_WriteDbConn<Buyer> AppRead_WriteDbConn;
        private readonly IAppRead_WriteDbConn<InputOptions_VM> AppRead_WriteDbConnInpOpt;



        public Buyer_Repo(DB_Context context) : base(context)
        {
            _context = context;
            AppRead_WriteDbConn = new AppRead_WriteDbConn<Buyer>(_context);
            AppRead_WriteDbConnInpOpt = new AppRead_WriteDbConn<InputOptions_VM>(_context);

        }

        public IEnumerable<Buyer?> GetAllBuyer<T>(T? Entty)
        {
            string query = @"SELECT Name,BuyerId FROM Buyer";

            return AppRead_WriteDbConn.Query(query);
        }

        public IList<InputOptions_VM?> AllBuyerCustModel(RequiredInputInfos_VM? Entty)
        {
            string query = @"SELECT CONCAT(Name, ' (Code: ', COALESCE(NULLIF(Code, ''), 'None'), ')') AS Name, '" + Entty!.InputName+ "' as InputName, 'BuyerId' as PropertyName,BuyerId as Id FROM Buyer where BuyerId is not null and Name <> '' and CompanyId=@CompanyId ORDER BY Name;";

            return (IList<InputOptions_VM?>)AppRead_WriteDbConnInpOpt.Query(query, Entty!);
        }
        public IList<InputOptions_VM?> BuyerByDynamicField(RequiredInputInfos_VM? Entty)
        {
            string query = @"SELECT Name, '"+Entty!.InputName+"' as InputName, 'BuyerId' as PropertyName,BuyerId as Id FROM Buyer where "+Entty!.QueryField+ "=@QueryFieldVal and BuyerId is not null and Name <> '' and CompanyId=@CompanyId";

            return (IList<InputOptions_VM?>)AppRead_WriteDbConnInpOpt.Query(query, Entty);
        }


    }
}
