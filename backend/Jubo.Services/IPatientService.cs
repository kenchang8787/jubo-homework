using Jubo.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jubo.Services
{
    public interface IPatientService
    {
        Task<IEnumerable<Patient>> GetAllAsync();

        Task<Patient?> GetAsync(int id);

        Task<IEnumerable<Order>> GetOrdersAsync(int patientId);
    }
}