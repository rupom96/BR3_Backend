using DAL.Models;

namespace Repository.Interfaces
{
    public interface IControlAccount_Repo
    {
       // public IEnumerable<ControlAccount?> ControlAccount<T>(ControlAccount Entty);
        public IEnumerable<T?> ControlAccount<T>(ControlAccount? Entty);
    }
}
