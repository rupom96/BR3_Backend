using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    public interface IProductionSubPlant_Repo
    {
        public IList<ProductionSubPlant> GetAllProductionSubPlants();
        public IList<ProductionSubPlant> GetProductionSubPlantsByPlant(ProductionSubPlant obj);
        public IList<ProductionPlant> GetProductionPlantBySubPlant(ProductionSubPlant obj);

        public int? InsertProdSubPlant(ProductionSubPlant obj);


    }
}
