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
	public class PaymentSetup_Svr  : IPaymentSetup_Svr 
    {
        #region "Constructor"

        private readonly DB_Context _context;
        //private readonly IAppRead_WriteDbConn<ProductionPlantAndProductGroup_VM> AppRead_WriteDbConn;
        //public IProductionPlantAndProductGroup_Repo _ProductionPlantAndProductGroup_Repo;
        public IBank_Repo _Bank_Repo;
        public IBankExpense_Repo _BankExpense_Repo;
        public IPaymentMode_Repo _PaymentMode_Repo;
        public ICardEMIDeduction_Repo _CardEMIDeduction_Repo;
        public ILocation _Location_Repo;



        public PaymentSetup_Svr (DB_Context context)
        {
            _context = context;
            //AppRead_WriteDbConn = new AppRead_WriteDbConn<ProductionPlantAndProductGroup_VM>(context);

            //_ProductionPlantAndProductGroup_Repo= new ProductionPlantAndProductGroup_Repo(context);
            _Bank_Repo = new Bank_Repo(context);
            _BankExpense_Repo = new BankExpense_Repo(context);
            _PaymentMode_Repo = new PaymentMode_Repo(context);
            _CardEMIDeduction_Repo = new CardEMIDeduction_Repo(context);
            _Location_Repo= new Location_Repo(context);

        }

        #endregion


        //GET

        public PaymentModeSetup_VM? Get_BankExpenseInfoByBankId(BankExpense? Entity)
        {
            var bankExpenseObj = _BankExpense_Repo.Get_BankExpenseInfoByBankId(Entity);
            PaymentModeSetup_VM bankExpenseWithEmiDet = new();
            //BankExpenseId, BankId, CreditCardChargeP, POSMachineChargeP, CashBackAmount
            bankExpenseWithEmiDet.BankId = bankExpenseObj!.BankId;
            bankExpenseWithEmiDet.CreditCardChargeP = bankExpenseObj.CreditCardChargeP;
            bankExpenseWithEmiDet.POSMachineChargeP = bankExpenseObj.POSMachineChargeP;
            bankExpenseWithEmiDet.CashBackAmount= bankExpenseObj.CashBackAmount;
            bankExpenseWithEmiDet.CompanyId = bankExpenseObj.CompanyId;


            CardEMIDeduction emiObj = new();
            emiObj.EMIBankId = bankExpenseObj!.BankId;
            bankExpenseWithEmiDet.BankEMIDetails = _CardEMIDeduction_Repo.GetCardEMIDeductionByBankId(emiObj);


            return bankExpenseWithEmiDet;
            
        }

        public IList<CardEMIDeduction?> Get_CardEMIDeductionRowsByBankId(CardEMIDeduction? Entity)
        {
            try
            {
                var cardEmiDeductionRows = _CardEMIDeduction_Repo.GetCardEMIDeductionByBankId(Entity);
                
                return cardEmiDeductionRows!;
            }
            catch (Exception)
            {

                throw;
            }

        }

        public IList<PaymentModeSetup_VM?> Get_PaymentModeGridData(PaymentMode? Entity)
        {
            try
            {
                var paymentModeObjs = _PaymentMode_Repo.GetPaymentModeSetupGridDataAll(Entity);
                foreach (var item in paymentModeObjs)
                {
                    CardEMIDeduction emiObj = new();
                    emiObj.EMIBankId = item!.BankId;
                    item!.BankEMIDetails = _CardEMIDeduction_Repo.GetCardEMIDeductionByBankId(emiObj);
                }
                return paymentModeObjs;
            }
            catch (Exception)
            {

                throw;
            }
            
        }
        public IList<PaymentMode>? Get_PaymentModeOptsAllLocation(PaymentMode entity)
        {

            IList<PaymentMode>? paymentModeOpts = _PaymentMode_Repo.GetPaymentModeOptsAllLocation(entity!)!;

            return paymentModeOpts!;
        }

        public IList<PaymentModeSetup_VM>? Get_SubPaymentModeOptsAllLocation(PaymentMode entity)
        {

            IList<PaymentModeSetup_VM>? subPaymentModeOpts = _PaymentMode_Repo.GetSubPaymentModeOptsAllLocation(entity!)!;

            return subPaymentModeOpts!;
        }


        public IList<Bank?> Get_AllBanksFromBankExpense(BankExpense? Entity)
        {
            return _BankExpense_Repo.Get_AllBanksFromBankExpense(Entity);
        }

        public IList<Bank?> Get_BanksFromBank(Bank? Entity)
        {
            return _Bank_Repo.Get_BanksFromBank(Entity);
        }

        //POST


        public int? Update_PaymentModeBankIds(IList<PaymentModeSetup_VM>? Entity)
        {
            try
            {
                int? excecutionAssurance = 0;
                
                foreach (var item in Entity!)
                {
                    if (item!.SubPaymentModeName is null || item!.SubPaymentModeName == "")
                    {
                        excecutionAssurance = excecutionAssurance + _PaymentMode_Repo.Update_PaymentModeBankIdWithNoPID(item!);
                    }
                    else
                    {
                        excecutionAssurance = excecutionAssurance + _PaymentMode_Repo.Update_PaymentModeBankIdWithPID(item!);
                    }
                }
                return excecutionAssurance!;
            }
            catch (Exception ex)
            {

                throw ex;
            }
            
        }

        public int? Delete_PaymentSubPaymentMode(PaymentModeSetup_VM? Entity)
        {
            try
            {
                int? excecutionAssurance = 0;

                    if (Entity!.SubPaymentModeName is null || Entity!.SubPaymentModeName == "")
                    {
                        excecutionAssurance = excecutionAssurance + _PaymentMode_Repo.Delete_PaymentModeBankIdWithNoPID(Entity!);
                    }
                    else
                    {
                        excecutionAssurance = excecutionAssurance + _PaymentMode_Repo.Delete_PaymentModeBankIdWithPID(Entity!);
                    }
                
                return excecutionAssurance!;
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        public int? Update_BankExpenseRows(IList<BankExpense> BankExpenseObj)
        {
            try
            {
                int? excecutionAssurance = 0;

                foreach (var item in BankExpenseObj!)
                {

                    excecutionAssurance= excecutionAssurance + _BankExpense_Repo.Update_BankExpenseByBankId(item);

                }
                return excecutionAssurance!;
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        public int? Insert_PaymentModeName(PaymentModeSetup_VM obj)
        {
            try
            {
                int? excecutionAssurance = 0;

                //load all location of the company
                Location sendingObj = new Location();
                sendingObj.CompanyId = (long)obj.CompanyId!;
                var allLocationByCompany = _Location_Repo.GetAllLocation(sendingObj);
                foreach (var item in allLocationByCompany)
                {
                    PaymentMode paymentObj = new PaymentMode();
                    paymentObj.LocationId= item!.LocationId;
                    paymentObj.CompanyId = (long)obj!.CompanyId;
                    paymentObj.Name = obj!.PaymentModeName!;
                    paymentObj.EntryBy = obj!.userInfo!.SecurityUserId;
                    paymentObj.DateOfEntry = DateTime.Now;

                    excecutionAssurance = excecutionAssurance + _PaymentMode_Repo.Insert_PaymentMode(paymentObj);
                }
                return excecutionAssurance!;
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }
        public int? Insert_SubPaymentModeName(PaymentModeSetup_VM obj)
        {
            try
            {
                int? excecutionAssurance = 0;

                //load all location of the company
                PaymentMode sendingObj = new PaymentMode();
                sendingObj.CompanyId = (long)obj.CompanyId!;
                sendingObj.Name = obj.PaymentModeName!;

                var allLocationPaymentModeId = _PaymentMode_Repo.GetPaymentModesAll(sendingObj);
                foreach (var item in allLocationPaymentModeId)
                {
                    PaymentMode paymentObj = new PaymentMode();
                    paymentObj.LocationId = item!.LocationId;
                    paymentObj.CompanyId = (long)obj.CompanyId!;
                    paymentObj.Name = obj!.SubPaymentModeName!;
                    paymentObj.EntryBy = obj!.userInfo!.SecurityUserId;
                    paymentObj.DateOfEntry = DateTime.Now;
                    paymentObj.ParentId = item!.PaymentModeId;

                    excecutionAssurance = excecutionAssurance + _PaymentMode_Repo.Insert_SubPaymentMode(paymentObj);
                }
                return excecutionAssurance!;
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        public int? Update_PaymentModeName(PaymentMode_VM obj)
        {
            try
            {
                int? excecutionAssurance = 0;
                excecutionAssurance = _PaymentMode_Repo.Update_PaymentMode(obj);
                return excecutionAssurance!;
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        public int? Update_SubPaymentModeName(PaymentMode_VM obj)
        {
            try
            {
                int? excecutionAssurance = 0;

                //load all location of the company
                PaymentMode sendingObj = new PaymentMode();
                sendingObj.CompanyId = (long)obj.CompanyId!;
                sendingObj.Name = obj.ParentName!;

                var allPaymentModeLocationId = _PaymentMode_Repo.GetPaymentModesAll(sendingObj);
                foreach (var item in allPaymentModeLocationId)
                {
                    PaymentMode_VM paymentObj = new PaymentMode_VM();
                    paymentObj.LocationId = item!.LocationId;
                    paymentObj.CompanyId = obj!.CompanyId;

                    paymentObj.Name = obj.Name;
                    paymentObj.PrevName= obj.PrevName;
                    paymentObj.PrevParentName = obj.PrevParentName;
                    paymentObj.ParentId = item!.PaymentModeId;

                    excecutionAssurance = excecutionAssurance + _PaymentMode_Repo.Update_SubPaymentMode(paymentObj);
                }
                return excecutionAssurance!;
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }


        public int? Save_CardEMIDeductionRows(IList<CardEMIDeduction> Entity)
        {
            try
            {
                int? excecutionAssurance = 0;

                foreach (var item in Entity!)
                {

                    if((item.CardEMIDeductionId != null && item.CardEMIDeductionId != 0) && (item.NoOfInstallment!=null && item.NoOfInstallment != 0))
                    {
                        //update
                        excecutionAssurance = excecutionAssurance + _CardEMIDeduction_Repo.Update_CardEMIDeductionById(item);

                    }
                    else if((item.CardEMIDeductionId != null && item.CardEMIDeductionId != 0) && (item.NoOfInstallment == null || item.NoOfInstallment == 0))
                    {
                        //delete
                        excecutionAssurance = excecutionAssurance + _CardEMIDeduction_Repo.Delete_CardEMIDeductionById(item);

                    }
                    else if((item.CardEMIDeductionId == null || item.CardEMIDeductionId == 0) && (item.NoOfInstallment != null && item.NoOfInstallment != 0))
                    {
                        // insert
                        item.DateOfEntry= DateTime.Now;

                        excecutionAssurance = excecutionAssurance + _CardEMIDeduction_Repo.Insert_CardEMIDeduction(item);
                    }

                }
                return excecutionAssurance!;
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        //public int? DeleteProdPlantAndGroup(ProductionPlantAndProductGroup? obj)
        //{
        //    var excecutionAssurance = _ProductionPlantAndProductGroup_Repo.DeleteProdPlantAndGroup(obj!);
        //    return excecutionAssurance!;
        //}

    }
}
