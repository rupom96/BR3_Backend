

using DAL.DBContext;
using DAL.Interfaces;
using DAL.Models;
using DAL.Repositories;
using DAL.VMModel;
using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using NPOI.POIFS.FileSystem;
using Repository.Interfaces;
using Repository.Repositories;
using Service.Common_Service;
using Service.Common_Service.IServices;
using Service.Common_Service.Services;
using Service.IServices;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using static Service.Common_Service.Enum_TypeData;

namespace Service.Services
{
    public class Login_Svr : ILogin_Svr
	{
		#region "Constructor"

		private readonly DB_Context _context;

		private readonly ILocation _Location_Repo;
		private readonly ICompany _Company_Repo;
		private readonly IDbConnection Connection;
		public Login_Svr(DB_Context context)
		{
			_context = context;

			_Location_Repo = new Location_Repo(context);
			_Company_Repo = new Company_Repo(context);

			this.Connection = new SqlConnection(_context.Database.GetDbConnection().ConnectionString);

		}

		private readonly SecurityUser? SecurityUser_Obj = new();
		private Company? Company_Obj = new();
		private readonly DBZEncription? DBZEncriptionObj = new();
		private readonly List<SecurityUserDetailLocation_VM>? _SecurityUserDetailLocation = new();
		private SecurityUserData_VM? SecurityUserData_Obj = new();

		#endregion

		public IEnumerable<T?> GetLocation<T>(T? Entty)
		{
			return (IEnumerable<T?>)_Location_Repo.GetAllLoginLocation<T?>(Entty).AsEnumerable();
		}

		public IEnumerable<T?> GetCompany<T>(T? Entty)
		{
			return (IEnumerable<T?>)_Company_Repo.Company_List<T?>(Entty).AsEnumerable();
		}

		public async Task<SecurityUserData_VM?> GetUserPassMatchAsync(SecurityUser? Entty, HttpContext HttpContext)
		{
			HttpContext.Session.Remove("_LogInStatus");

			SecurityUserData_VM SecurityUserData_Obj = new();

			//var sql = @"SELECT  * FROM SecurityUser WHERE (UserName = @UserName) AND (CompanyId = @CompanyId) AND (LocationId =@LocationId) AND (Active = 'Y');
			//			SELECT * FROM Company WHERE (CompanyId =@CompanyId)  ";


			//using (var multi = await Connection.QueryMultipleAsync(sql, new { UserName = Entty!.UserName, CompanyId = Entty!.CompanyId, LocationId = Entty!.LocationId! }))
			//{
			//	SecurityUser_Obj!.SecurityUserList = multi.Read<SecurityUser>().ToList()!;
			//	Company_Obj = await multi!.ReadFirstAsync<Company>();
			//}

			//SecurityUser_Obj!.SecurityUserList = Connection.Query<VoucherNo>(sqlQuery, new { UserName = eventName, Year = DateTime.Now.ToString("yyyy"), BiznessEventTypeId = eventTypeId, LocationId = locationId, CompanyId = companyId }).FirstOrDefault()!;



			var sqlQuery = @" 
							 SELECT * FROM SecurityUser su
							 left outer join SecurityUserDetailLocation sudl on sudl.SecurityUserId=su.SecurityUserId
							WHERE (su.UserName = @UserName) 
							AND (sudl.CompanyId = @CompanyId)  
							AND (su.CompanyId = @CompanyId) 
							AND (sudl.LocationId =@LocationId) 
							AND (Active = 'Y') ; ";

			var sql = @" SELECT * FROM Company WHERE (CompanyId =@CompanyId);  ";

			SecurityUser? SecurityUser_Obj = new();

			SecurityUser_Obj = Connection.Query<SecurityUser>(sqlQuery, new{ UserName = Entty!.UserName, CompanyId = Entty!.CompanyId, LocationId = Entty!.LocationId! }).FirstOrDefault()!;

			SecurityUser_Obj.LocationId = Entty!.LocationId!;
            SecurityUser_Obj.CompanyId = Entty!.CompanyId!;

            Company_Obj = Connection.Query<Company>(sql, new{ UserName = Entty!.UserName, CompanyId = Entty!.CompanyId, LocationId = Entty!.LocationId! }).FirstOrDefault();



			if (SecurityUser_Obj!= null)
			{
				if (SecurityUser_Obj!.Password!.Trim().Equals(Entty.Password!.Trim()))
				{
					SecurityUserData_Obj= await GeneratLogingSessionAsync(SecurityUser_Obj, HttpContext);
				}
				else if (DBZEncriptionObj!.Decrypt(SecurityUser_Obj.Password!).Trim().Equals(Entty.Password!.Trim()))
				{
					SecurityUserData_Obj = await GeneratLogingSessionAsync(SecurityUser_Obj, HttpContext);
				}
				else
				{
					SecurityUserData_Obj.IsAllowed = false;
					SecurityUserData_Obj.Message = "The password you entered does not match. Please try again.";
				}
			}
			else
			{
				SecurityUserData_Obj.IsAllowed = false;
				SecurityUserData_Obj.Message = "The User name or the Password does not match";
			}




			return SecurityUserData_Obj!;
		}

		private async Task<SecurityUserData_VM> GeneratLogingSessionAsync(SecurityUser Model, HttpContext HttpContext)
		{
		var sql = @" SELECT * FROM SecurityUser su
					 left outer join SecurityUserDetailLocation sudl on sudl.SecurityUserId=su.SecurityUserId
					WHERE (su.UserName = @UserName) AND (sudl.CompanyId = @CompanyId) AND (sudl.LocationId = @LocationId) ";
			
		
			using (var multi = await Connection.QueryMultipleAsync(sql, new { UserName = Model.UserName, CompanyId = Model.CompanyId, LocationId = Model.LocationId }))
			{
				SecurityUser_Obj!.SecurityUserList = multi.Read<SecurityUser>().ToList()!;
				
			}


			if (_SecurityUserDetailLocation != null )
			{
				SecurityUserData_Obj!.SecurityUserId = (int)SecurityUser_Obj!.SecurityUserList[0].SecurityUserId;
				SecurityUserData_Obj.UserName = SecurityUser_Obj.SecurityUserList[0].UserName;
				SecurityUserData_Obj.EmailAddress = SecurityUser_Obj.SecurityUserList[0].EmailAddress;
				// Password intentionally not copied into the response (never send password hash/secret back to client)
				SecurityUserData_Obj.Name = SecurityUser_Obj.SecurityUserList[0].Name;
				SecurityUserData_Obj.Phone = SecurityUser_Obj.SecurityUserList[0].Phone;
				SecurityUserData_Obj.DepartmentId = SecurityUser_Obj.SecurityUserList[0].DepartmentId;
				SecurityUserData_Obj.DepartmentName = SecurityUser_Obj.SecurityUserList[0].Name;
				SecurityUserData_Obj.LevelId = SecurityUser_Obj.SecurityUserList[0].LevelId;
				SecurityUserData_Obj.LevelName = SecurityUser_Obj.SecurityUserList[0].Name;
				SecurityUserData_Obj.CompanyId = (int)Model.CompanyId;
				SecurityUserData_Obj.CompanyName = Company_Obj!.Name;
				SecurityUserData_Obj.LanguageId = Company_Obj.LanguageId;
				SecurityUserData_Obj.LocationId = (int)Model.LocationId;
				SecurityUserData_Obj.LocationName = Company_Obj.Name;
				SecurityUserData_Obj.FirstLogin = SecurityUser_Obj.SecurityUserList[0].FirstLogin;
				SecurityUserData_Obj.LastPasswordChangeDate = SecurityUser_Obj.SecurityUserList[0].LastPasswordChangeDate;
				SecurityUserData_Obj.PasswordResetDays = SecurityUser_Obj.SecurityUserList[0].PasswordResetDays;
				SecurityUserData_Obj.IsAllowed = true;
                //SecurityUserData_Obj.EmployeeId = (int)SecurityUser_Obj!.SecurityUserList[0].EmployeeId!; //sir told to not assign employee id while logging in
                SecurityUserData_Obj.EmployeeId =0; //sir told to not assign employee id while logging in, so assigning employee id as 0
                SecurityUserData_Obj.EntryBy = SecurityUser_Obj.SecurityUserList[0].EntryBy;
				SecurityUserData_Obj.DateOfEntry = DateTime.Now;

				try 
				{
					//HttpContext.Session.SetString("_LogInStatus", SecurityUserData_Obj); // Set Session  
					//var x = HttpContext.Session.GetString("_LogInStatus"); // Get Value of Session

					//SessionHelper.SetObjectAsJson(HttpContext.Session, "_LogInStatus", SecurityUserData_Obj);
				}
				catch (Exception)
				{
					throw;
				}


				


			}
			else
			{
				SecurityUserData_Obj!.IsAllowed = false;
				SecurityUserData_Obj.Message = "Location is not assigned for this user.";
			}

			return SecurityUserData_Obj;
		}


	}
}
