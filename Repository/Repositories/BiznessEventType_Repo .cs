using DAL.DBContext;
using DAL.Interfaces;
using DAL.Models;
using DAL.Repositories;
using DAL.VMModel;
using Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories
{
    public class BiznessEventType_Repo : GenericRepository<BiznessEventType>, IBiznessEventType_Repo
    {

        private new readonly DB_Context _context;
        private readonly IAppRead_WriteDbConn<BiznessEventType> AppRead_WriteDbConn;
        private readonly IAppRead_WriteDbConn<InputOptions_VM> AppRead_WriteDbConnInpOpt;



        public BiznessEventType_Repo(DB_Context context) : base(context)
        {
            _context = context;
            AppRead_WriteDbConn = new AppRead_WriteDbConn<BiznessEventType>(context);
            AppRead_WriteDbConnInpOpt = new AppRead_WriteDbConn<InputOptions_VM>(_context);
        }

        public IList<BiznessEventType?> AllBiznessEventType(BiznessEventType? Entty)
        {
            string query = @"SELECT Name,BiznessEventTypeId FROM BiznessEventType where CompanyId=@CompanyId and Name <> '' and BiznessEventTypeId is not null ORDER BY Name";
            return (IList<BiznessEventType?>)AppRead_WriteDbConn.Query(query, Entty!);
        }

        public IList<InputOptions_VM?> AllBiznessEventTypeCustModel(RequiredInputInfos_VM? Entty)
        {
            //string query = @"SELECT DISTINCT CONCAT(BiznessEventType.Name, ' (Code: ', COALESCE(NULLIF(BiznessEventType.Code, ''), 'None'), ')') AS Name, '" + Entty!.InputName + "' as InputName, 'BiznessEventTypeId' as PropertyName,BiznessEventType.BiznessEventTypeId as Id FROM BiznessEventType inner join BiznessEventTypeDetail on BiznessEventType.BiznessEventTypeId= BiznessEventTypeDetail.BiznessEventTypeId inner join BiznessEvent on BiznessEventTypeDetail.BiznessEventId= BiznessEvent.BiznessEventId  where BiznessEventType.BiznessEventTypeId is not null and BiznessEvent.Name='Invoice' and BiznessEventTypeDetail.CompanyId=@CompanyId ORDER BY BiznessEventType.Name;";
            string query = @"SELECT DISTINCT BiznessEventType.Name AS Name, '" + Entty!.InputName + "' as InputName, 'BiznessEventTypeId' as PropertyName,BiznessEventType.BiznessEventTypeId as Id FROM BiznessEventType inner join BiznessEventTypeDetail on BiznessEventType.BiznessEventTypeId= BiznessEventTypeDetail.BiznessEventTypeId inner join BiznessEvent on BiznessEventTypeDetail.BiznessEventId= BiznessEvent.BiznessEventId  where BiznessEventType.BiznessEventTypeId is not null and BiznessEvent.Name='Invoice' and BiznessEventTypeDetail.CompanyId=@CompanyId ORDER BY BiznessEventType.Name;";

            return (IList<InputOptions_VM?>)AppRead_WriteDbConnInpOpt.Query(query, Entty!);
        }
        public IList<InputOptions_VM?> BiznessEventTypeByDynamicField(RequiredInputInfos_VM? Entty)
        {
            string query = @"SELECT BiznessEventType.Name, '" + Entty!.InputName + "' as InputName, 'BiznessEventTypeId' as PropertyName,BiznessEventType.BiznessEventTypeId as Id FROM BiznessEventType inner join BiznessEventTypeDetail on BiznessEventType.BiznessEventTypeId= BiznessEventTypeDetail.BiznessEventTypeId inner join BiznessEvent on BiznessEventTypeDetail.BiznessEventId= BiznessEvent.BiznessEventId  where " + Entty!.QueryField + "=@QueryFieldVal and BiznessEventType.BiznessEventTypeId is not null and BiznessEventType.Name <> '' and BiznessEventTypeDetail.CompanyId=@CompanyId";

            return (IList<InputOptions_VM?>)AppRead_WriteDbConnInpOpt.Query(query, Entty);
        }



    }
}
