
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    public interface IBank_Repo
    {
        public IList<Bank?> Get_BanksFromBank(Bank? Entty);

    }
}
