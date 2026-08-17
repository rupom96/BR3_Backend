using DAL.Models;

namespace Repository.Interfaces
{
    public interface ICompany
    {
        IEnumerable<Company> Company_List1<T>(T? Entty);
        //IEnumerable<Company> Company_List<T>(T? Entty);

        IEnumerable<Company?> Company_List<T>(T? Entty);

        // Task<IEnumerable<Company?>> Company_List<T>(T? Entty);

    }
}

