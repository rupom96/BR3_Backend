using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    public interface ICardEMIDeduction_Repo
    {
        public IList<CardEMIDeduction> GetCardEMIDeductionByBankId(CardEMIDeduction? Entty);

        public int? Insert_CardEMIDeduction(CardEMIDeduction? obj);
        public int? Update_CardEMIDeductionById(CardEMIDeduction? obj);
        public int? Delete_CardEMIDeductionById(CardEMIDeduction? obj);


    }
}
