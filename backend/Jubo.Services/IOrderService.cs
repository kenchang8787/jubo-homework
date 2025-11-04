using Jubo.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jubo.Services
{
    public interface IOrderService
    {
        Task<Order> CreateAsync(int patientId, string message);

        Task<bool> UpdateAsync(int id, string message);

        Task<bool> DeleteAsync(int id);
    }
}