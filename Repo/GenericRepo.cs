
using CinemaBooking2.Data;
using Microsoft.EntityFrameworkCore;

namespace CinemaBooking2.Repo
{
    public class GenericRepo<T> : IGenericRepo<T> where T : class
    {
        readonly AppDb db;
        public GenericRepo(AppDb appDb)
        {
            db = appDb;
        }
        public async Task Add(T item)
        {
            await db.Set<T>().AddAsync(item);
        }

        public void Delete(T item)
        {
            db.Set<T>().Remove(item);
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await db.Set<T>().ToListAsync();
        }

        public async Task<T> GetByIdAsync(int id)
        {
            return await db.Set<T>().FindAsync(id);
        }

        public async Task Save()
        {
            await db.SaveChangesAsync();
        }

        public void Update(T item)
        {
            db.Set<T>().Update(item);
        }
    }
}
