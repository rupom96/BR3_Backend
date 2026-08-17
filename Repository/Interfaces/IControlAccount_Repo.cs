using DAL.Models;

namespace Repository.Interfaces
{
    public interface IControlAccount_Repo<T>
    {
       // public IEnumerable<ControlAccount?> ControlAccount<T>(ControlAccount Entty);
        public IEnumerable<T?> ControlAccount(T? Entty);
    }
}
