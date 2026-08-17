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
    public class ProductionPlantAndProductGroup_Repo : GenericRepository<ProductionPlantAndProductGroup>, IProductionPlantAndProductGroup_Repo
    {
        private new readonly DB_Context _context;
        private readonly IAppRead_WriteDbConn<ProductionPlantAndProductGroup> AppRead_WriteDbConn;

        public ProductionPlantAndProductGroup_Repo(DB_Context context) : base(context)
        {
            _context = context;
            AppRead_WriteDbConn = new AppRead_WriteDbConn<ProductionPlantAndProductGroup>(_context);
        }


        //POST
        public int? InsertProdPlantAndGroup(ProductionPlantAndProductGroup obj)
        {
            string query = @"insert into ProductionPlantAndProductGroup
                            (PlantId, SubPlantId, ProductGroupId, DateOfEntry)
                            VALUES
                            (@PlantId,@SubPlantId,@ProductGroupId, @DateOfEntry)";
            return AppRead_WriteDbConn.Execute(query, obj!);
        }

        public int? UpdateProdPlantAndGroup(ProductionPlantAndProductGroup obj)
        {
            string query = @"Update ProductionPlantAndProductGroup set
                            PlantId=@PlantId, SubPlantId=@SubPlantId, ProductGroupId=@ProductGroupId
                            WHERE
                            (ProductionPlantAndProductGroupId=@ProductionPlantAndProductGroupId)";
            return AppRead_WriteDbConn.Execute(query, obj!);
        }
        public int? DeleteProdPlantAndGroup(ProductionPlantAndProductGroup obj)
        {
            string query = @"Delete from ProductionPlantAndProductGroup
                            WHERE
                            ProductionPlantAndProductGroupId=@ProductionPlantAndProductGroupId";
            return AppRead_WriteDbConn.Execute(query, obj!);
        }
    }
}
