using Jubo.Models;

namespace Jubo.Repositories
{
    public interface IPatientRepository
    {
        Task<IEnumerable<Patient>> GetAllAsync();

        Task<Patient?> GetAsync(int id);
    }
}