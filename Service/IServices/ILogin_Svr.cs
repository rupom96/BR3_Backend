

using DAL.Models;
using DAL.VMModel;
using Microsoft.AspNetCore.Http;

namespace Service.IServices
{
    public interface ILogin_Svr
    {
        public IEnumerable<T?> GetLocation<T>(T? Entty);

        public IEnumerable<T?> GetCompany<T>(T? Entty);

		Task<SecurityUserData_VM?> GetUserPassMatchAsync(SecurityUser? Entty, HttpContext HttpContext);
		
	}
}

