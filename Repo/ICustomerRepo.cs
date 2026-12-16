using CinemaBooking2.Models;

namespace CinemaBooking2.Repo
{
    public interface ICustomerRepo:IGenericRepo<Customer>
    {
        Task<IEnumerable<Customer>> GetAll();
    }
}
