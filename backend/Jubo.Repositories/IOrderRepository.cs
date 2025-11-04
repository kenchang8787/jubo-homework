using Jubo.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jubo.Repositories
{
    public interface IOrderRepository
    {
        Task<IEnumerable<Order>> GetByPatientAsync(int patientId);

        Task<int> CreateAsync(int patientId, string message);

        Task<int> UpdateAsync(int id, string message);

        Task<int> DeleteAsync(int id);
    }
}