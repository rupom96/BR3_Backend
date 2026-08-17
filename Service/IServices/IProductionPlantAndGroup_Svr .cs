using DAL.Models;
using DAL.VMModel;
using System.Collections.Generic;

namespace Service.IServices
{
    //IProductionPlantAndGroup_Svr
    public interface IProductionPlantAndGroup_Svr
    {
        public IList<ProductionPlantAndProductGroup_VM> GetAllFromProductionPlantAndGroupVM();
        public IList<ProductionPlant> GetAllProductionPlant();
        public IList<ProductionSubPlant> GetAllProductionSubPlant();
        public IList<ProductGroup> GetAllProductGroup(ProductGroup? obj);

        public IList<ProductionPlant> GetProductionPlantBySubPlant(ProductionSubPlant obj);
        public IList<ProductionSubPlant> GetProductionSubPlantsByPlant(ProductionSubPlant obj);



        public int? AddNewPlant(ProductionPlant? obj);
        public int? AddNewSubPlant(ProductionSubPlant? obj);

        public int? AddNewProdPlantAndGroup(ProductionPlantAndProductGroup? obj);
        public int? UpdateProdPlantAndGroup(ProductionPlantAndProductGroup? obj);
        public int? DeleteProdPlantAndGroup(ProductionPlantAndProductGroup? obj);
    }
}
