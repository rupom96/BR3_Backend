using DAL.DBContext;
using DAL.Interfaces;
using DAL.Models;
using DAL.Repositories;
using Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories
{
    public class ProductionSubPlant_Repo : GenericRepository<ProductionSubPlant>, IProductionSubPlant_Repo
    {
        private new readonly DB_Context _context;
        private readonly IAppRead_WriteDbConn<ProductionSubPlant> AppRead_WriteDbConn;
        private readonly IAppRead_WriteDbConn<ProductionPlant> AppRead_WriteDbConnProdPlant;



        public ProductionSubPlant_Repo(DB_Context context) : base(context)
        {
            _context = context;
            AppRead_WriteDbConn = new AppRead_WriteDbConn<ProductionSubPlant>(_context);
            AppRead_WriteDbConnProdPlant = new AppRead_WriteDbConn<ProductionPlant>(_context);
        }
        public IList<ProductionSubPlant> GetAllProductionSubPlants()
        {
            string query = @"select * from ProductionSubPlant where SubPlantName <> '' ORDER BY SubPlantName";
            return (IList<ProductionSubPlant>)AppRead_WriteDbConn.Query(query);
        }


        public IList<ProductionSubPlant> GetProductionSubPlantsByPlant(ProductionSubPlant obj)
        {
            string query = @"select * from ProductionSubPlant where PlantId=@PlantId and SubPlantName <> '' ORDER BY SubPlantName";
            return (IList<ProductionSubPlant>)AppRead_WriteDbConn.Query(query, obj);
        }


        public IList<ProductionPlant> GetProductionPlantBySubPlant(ProductionSubPlant obj)
        {
            string query = @"SELECT TOP (1) dbo.ProductionPlant.PlantId, dbo.ProductionPlant.PlantName
                            FROM     dbo.ProductionPlant RIGHT OUTER JOIN
                                     dbo.ProductionSubPlant ON dbo.ProductionPlant.PlantId = dbo.ProductionSubPlant.PlantId
                            WHERE  (dbo.ProductionSubPlant.SubPlantId = @SubPlantId)";
            return (IList<ProductionPlant>)AppRead_WriteDbConnProdPlant.Query(query, obj!);
        }


        //POST
        public int? InsertProdSubPlant(ProductionSubPlant obj)
        {
            string query = @"insert into ProductionSubPlant
                            (SubPlantName, PlantId, DateOfEntry)
                            VALUES
                            (@SubPlantName,@PlantId, @DateOfEntry)";
            return AppRead_WriteDbConn.Execute(query, obj!);
        }
    }
}
