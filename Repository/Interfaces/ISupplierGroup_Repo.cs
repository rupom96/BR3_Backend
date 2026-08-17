using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    public interface ISupplierGroup_Repo
    {
        public IList<SupplierGroup?> AllSupplierGroup(SupplierGroup? Entty);


    }
}
