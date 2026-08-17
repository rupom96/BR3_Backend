using DAL.DBContext;
using DAL.Interfaces;
using DAL.Models;
using DAL.Repositories;
using DAL.VMModel;
using NPOI.POIFS.FileSystem;
using NPOI.SS.Formula.Functions;
using Repository.Interfaces;
using Repository.Repositories;
using Repository.VM_Interface;
using Repository.VM_Repositories;
using Service.Common_Service.IServices;
using Service.Common_Service.Services;
using Service.IServices;
using System;
using System.Globalization;

using System.IO;
using System.Net;
using static Dapper.SqlMapper;
using static Service.Common_Service.Enum_TypeData;


namespace Service.Services
{
	public class ProductionPlantAndGroup_Svr : IProductionPlantAndGroup_Svr
    {
        #region "Constructor"

        private readonly DB_Context _context;
        private readonly IAppRead_WriteDbConn<ProductionPlantAndProductGroup_VM> AppRead_WriteDbConn;

        public IProductionPlantAndProductGroup_VMR _ProductionPlantAndProductGroup_VMR;
        public IProductionPlant_Repo _ProductionPlant_Repo;
        public IProductionSubPlant_Repo _ProductionSubPlant_Repo;
        public IProductGroup_Repo _ProductGroup_Repo;
        public IProductionPlantAndProductGroup_Repo _ProductionPlantAndProductGroup_Repo;







        public ProductionPlantAndGroup_Svr(DB_Context context)
        {
            _context = context;
			AppRead_WriteDbConn = new AppRead_WriteDbConn<ProductionPlantAndProductGroup_VM>(context);

            _ProductionPlantAndProductGroup_VMR = new ProductionPlantAndProductGroup_VMR(context);
            _ProductionPlant_Repo= new ProductionPlant_Repo(context);
            _ProductionSubPlant_Repo= new ProductionSubPlant_Repo(context);
            _ProductGroup_Repo = new ProductGroup_Repo(context);
            _ProductionPlantAndProductGroup_Repo = new ProductionPlantAndProductGroup_Repo(context);


        }

        #endregion


        public IList<ProductionPlantAndProductGroup_VM> GetAllFromProductionPlantAndGroupVM()
        {
            return _ProductionPlantAndProductGroup_VMR.AllProductionPlantAndProductGroup();
            //throw new NotImplementedException();
        }
        public IList<ProductionPlant> GetAllProductionPlant()
        {
            return _ProductionPlant_Repo.GetAllProductionPlants();
            //throw new NotImplementedException();
        }


        public IList<ProductionPlant> GetProductionPlantBySubPlant(ProductionSubPlant obj)
        {
            return _ProductionSubPlant_Repo.GetProductionPlantBySubPlant(obj);
        }



        public IList<ProductionSubPlant> GetAllProductionSubPlant()
        {
            //return (IList<ProductionPlantAndProductGroup_VM>)_ProductionPlantAndProductGroup_VMR.AllProductionPlantAndProductGroup();
            //throw new NotImplementedException();
            return _ProductionSubPlant_Repo.GetAllProductionSubPlants();
        }

        public IList<ProductionSubPlant> GetProductionSubPlantsByPlant(ProductionSubPlant obj)
        {
            return _ProductionSubPlant_Repo.GetProductionSubPlantsByPlant(obj);
        }

        public IList<ProductGroup> GetAllProductGroup(ProductGroup? obj)
        {
            //return (IList<ProductionPlantAndProductGroup_VM>)_ProductionPlantAndProductGroup_VMR.AllProductionPlantAndProductGroup();
            //throw new NotImplementedException();
            return _ProductGroup_Repo.GetAllProductGroups(obj!);
        }

        




        //POST

        public int? AddNewPlant(ProductionPlant? obj)
        {
            //return (IList<ProductionPlantAndProductGroup_VM>)_ProductionPlantAndProductGroup_VMR.AllProductionPlantAndProductGroup();
            //throw new NotImplementedException();
            var insertionAssurance= _ProductionPlant_Repo.InsertProdPlant(obj!);
            return insertionAssurance!;
        }

        public int? AddNewSubPlant(ProductionSubPlant? obj)
        {
            //return (IList<ProductionPlantAndProductGroup_VM>)_ProductionPlantAndProductGroup_VMR.AllProductionPlantAndProductGroup();
            //throw new NotImplementedException();
            var insertionAssurance = _ProductionSubPlant_Repo.InsertProdSubPlant(obj!);
            return insertionAssurance!;
        }

        public int? AddNewProdPlantAndGroup(ProductionPlantAndProductGroup? obj)
        {
            var insertionAssurance = _ProductionPlantAndProductGroup_Repo.InsertProdPlantAndGroup(obj!);
            return insertionAssurance!;
        }

        public int? UpdateProdPlantAndGroup(ProductionPlantAndProductGroup? obj)
        {
            var excecutionAssurance = _ProductionPlantAndProductGroup_Repo.UpdateProdPlantAndGroup(obj!);
            return excecutionAssurance!;
        }
        public int? DeleteProdPlantAndGroup(ProductionPlantAndProductGroup? obj)
        {
            var excecutionAssurance = _ProductionPlantAndProductGroup_Repo.DeleteProdPlantAndGroup(obj!);
            return excecutionAssurance!;
        }

    }
}
