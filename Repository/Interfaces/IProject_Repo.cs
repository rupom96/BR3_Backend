using DAL.Models;

namespace Repository.Interfaces
{
    public interface IProject_Repo
    {
        public IEnumerable<Project?> Project<T>(T? Entty);
    }
}
