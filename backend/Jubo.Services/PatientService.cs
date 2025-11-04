using Jubo.Models;
using Jubo.Repositories;

namespace Jubo.Services
{
    public class PatientService(IPatientRepository patients, IOrderRepository orders) : IPatientService
    {
        public Task<IEnumerable<Patient>> GetAllAsync() => patients.GetAllAsync();

        public Task<Patient?> GetAsync(int id) => patients.GetAsync(id);

        public Task<IEnumerable<Order>> GetOrdersAsync(int patientId) => orders.GetByPatientAsync(patientId);
    }
}