namespace CinemaBooking2.Repo
{
    public interface IGenericRepo<T>where T:class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);
        Task Add(T item);
        void Update(T item);
        void Delete(T item);
        Task Save();
    }
}
