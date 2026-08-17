namespace Service.IServices
{
    public interface ICompany_Svr
    {

        public IEnumerable<T> Company1_<T>(T? Entty);
        // public IEnumerable<T> Company_<T>(T? Entty);
        // Task<IEnumerable<T?>> Company_<T>(T? Entty);

        IEnumerable<T?> Company_<T>(T? Entty);
    }
}
