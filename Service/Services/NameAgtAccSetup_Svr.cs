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
    public class NameAgtAccSetup_Svr : INameAgtAccSetup_Svr
    {


        private readonly DB_Context _context;
        //private readonly IAppRead_WriteDbConn<ProductionPlantAndProductGroup_VM> AppRead_WriteDbConn;

        public IBuyerGroup_Repo _BuyerGroup_Repo;
        public ISupplierGroup_Repo _SupplierGroup_Repo;
        public IDepartment_Repo _Department_Repo;
        public ILocation _Location_Repo;

        public IAccount_Repo _Account_Repo;

        public IAccountsAnalysisGroup_Repo _AccountsAnalysisGroup_Repo;
        public INameAgtAccSetupSend_VMRepo _NameAgtAccSetupSend_VMRepo;

        public IAccountsAnalysisStakeholders_Repo _AccountsAnalysisStakeholders_Repo;
        public ICase2TablesAnalysis_VMRepo _Case2TablesAnalysis_VMRepo;


        //public IProductionPlant_Repo _ProductionPlant_Repo;


        #region "Constructor"
        public NameAgtAccSetup_Svr(DB_Context context)
        {
            _context = context;
            //AppRead_WriteDbConn = new AppRead_WriteDbConn<ProductionPlantAndProductGroup_VM>(context);

            _BuyerGroup_Repo = new BuyerGroup_Repo(context);
            _SupplierGroup_Repo = new SupplierGroup_Repo(context);
            _Department_Repo = new Department_Repo(context);
            _Location_Repo= new Location_Repo(context);
            _AccountsAnalysisGroup_Repo = new AccountsAnalysisGroup_Repo(context);
            _Account_Repo = new Account_Repo(context);
            _NameAgtAccSetupSend_VMRepo = new NameAgtAccSetupSend_VMRepo(context);
            _AccountsAnalysisStakeholders_Repo= new AccountsAnalysisStakeholders_Repo(context);
            _Case2TablesAnalysis_VMRepo = new Case2TablesAnalysis_VMRepo(context);


        }
        #endregion

        public IList<BuyerGroup?> GetAllBuyerGroup(BuyerGroup? Entity)
        {
            return _BuyerGroup_Repo.AllBuyerGroup(Entity!);
            //throw new NotImplementedException();
        }
        public IList<SupplierGroup?> GetAllSupplierGroup(SupplierGroup? Entity)
        {
            return _SupplierGroup_Repo.AllSupplierGroup(Entity!);
            //throw new NotImplementedException();
        }
        public IList<Department?> GetAllDepartment(Department? Entity)
        {
            return _Department_Repo.AllDepartment(Entity!);
            //throw new NotImplementedException();
        }
        public IEnumerable<T?> GetLocation<T>(T? Entty)
        {
            return (IEnumerable<T?>)_Location_Repo.GetAllLocation<T?>(Entty).AsEnumerable();
        }

        public IList<AccountsAnalysisGroup?> GetAllAnalysisGroup(AccountsAnalysisGroup? Entity)
        {
            return _AccountsAnalysisGroup_Repo.GetAnalysisGroups(Entity!);
            //throw new NotImplementedException();
        }
     
        public IEnumerable<T?> GetAccountHead<T>(T? Entty)
        {
            return (IEnumerable<T?>)_Account_Repo.Account_Head<T?>(Entty).AsEnumerable();
        }

        public IList<NameAgtAccSetupSend_VM?> GetAccNamePermitsByAccId(NameAgtAccSetupSend_VM? Entity)
        {
            return _NameAgtAccSetupSend_VMRepo.GetAllRowsByAccId(Entity!);
            //throw new NotImplementedException();
        }


        //POST

        public int? HandlePermissions(NameAgtAccPermitPost_VM? obj)
        {
            //return (IList<ProductionPlantAndProductGroup_VM>)_ProductionPlantAndProductGroup_VMR.AllProductionPlantAndProductGroup();
            //throw new NotImplementedException();
            //var insertionAssurance = _ProductionPlant_Repo.InsertProdPlant(obj!);
            //return insertionAssurance!;



            //for StakeHolder table-------------------------------


            foreach(var row in obj!.StakeHolderTb!)
            {
                AccountsAnalysisStakeholders stakeObj = new()
                {
                    AccountsId = row.AccountsId,
                    DefaultGroup = row.DefaultGroup,
                    SubGroupName = row.SubGroupName,
                    SubGroupId = row.SubGroupId,
                    CompanyId = row.CompanyId,
                    LocationId = row.LocationId,
                };

                if (row.Checked == true)
                {
                    var asekina = _AccountsAnalysisStakeholders_Repo.GetRowsByParams(stakeObj);
                    if (asekina!.Count>0)
                    {
                        stakeObj.AccountsAnalysisStakeHoldersId = asekina[0].AccountsAnalysisStakeHoldersId;
                        //update hobe with asekina.AccountsAnalysisStakeHoldersId in Accounts_AnalysisStakeHolders Table
                        var assuranceUpdate = _AccountsAnalysisStakeholders_Repo.UpdateRow(stakeObj);
                    }
                    else
                    {
                        //insert hobe
                        var assuranceInsert = _AccountsAnalysisStakeholders_Repo.InsertRow(stakeObj);
                    }
                }
                else
                {
                    //delete kor where everything is row(thakle delete hobe, na thakle kisu hobena, so asekina na dekhleo chole)
                    var assuranceDelete = _AccountsAnalysisStakeholders_Repo.DeleteRowByParams(stakeObj);
                }

            }


            //for case2TB------------------------------------------

            var case2LoopCount = 1;
            foreach (var row in obj!.Case2Tb!)
            {
                if (row.Checked == true)
                {
                    /* IList<queryWise model> asekina =new List()*/
                    ; /*[1,2,3];*/ //ilist return korbe   ..... query chalabo with select er query ase notepad e dekh
                    var asekina = _Case2TablesAnalysis_VMRepo.GetRowsByAccId(row);
                    if (asekina!.Count > 0)
                    {
                        if (case2LoopCount == 1)
                        {
                            row.EntryBy = obj.SecurityUserId;
                            row.DateOfEntry= DateTime.Now;
                            //1st e accountsId, locationId, compnayid diye delete korbi shob from ofcourse analysisHeadAssign-Table
                            var assuranceDelete = _Case2TablesAnalysis_VMRepo.DeleteMatchedAllRows(row);
                            //then insert korbi current row in ofcourse analysisHeadAssign-Table
                            var assuranceInsert = _Case2TablesAnalysis_VMRepo.InsertRow(row);

                        }
                        else
                        {
                            //shudhu insert korbi current row in ofcourse analysisHeadAssign-Table
                            row.EntryBy = obj.SecurityUserId;
                            row.DateOfEntry = DateTime.Now;
                            var assuranceInsert = _Case2TablesAnalysis_VMRepo.InsertRow(row);
                        }
                    }
                    else //asekina jodi empty thake, tahole delete chalano lagbena
                    {
                        //shudhu insert korbi current row in ofcourse analysisHeadAssign-Table
                        row.EntryBy = obj.SecurityUserId;
                        row.DateOfEntry = DateTime.Now;
                        var assuranceInsert = _Case2TablesAnalysis_VMRepo.InsertRow(row);
                    }
                }
                else
                {

                    //call repo to delete from Accounts_AnalysisHeadAssign where accountsId=frontend, analysisGroupId=frontend
                   var assuranceDelete = _Case2TablesAnalysis_VMRepo.DeleteRowsByAnalysisGroupIdAndAccId(row);

                }
                case2LoopCount++;
            }
            return 1!;
        }

    }
}
