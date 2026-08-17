using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    public interface IProductionPlantAndProductGroup_Repo
    {
        public int? InsertProdPlantAndGroup(ProductionPlantAndProductGroup obj);
        public int? UpdateProdPlantAndGroup(ProductionPlantAndProductGroup obj);
        public int? DeleteProdPlantAndGroup(ProductionPlantAndProductGroup obj);
    }
}
