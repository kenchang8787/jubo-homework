using Jubo.Models;
using Jubo.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jubo.Services
{
    public class OrderService(IOrderRepository repo) : IOrderService
    {
        public async Task<Order> CreateAsync(int patientId, string message)
        {
            if (patientId <= 0 || string.IsNullOrWhiteSpace(message))
                throw new ArgumentException("Invalid order payload");

            var id = await repo.CreateAsync(patientId, message.Trim());
            return new Order { Id = id, PatientId = patientId, Message = message.Trim() };
        }

        public async Task<bool> UpdateAsync(int id, string message)
            => await repo.UpdateAsync(id, message.Trim()) > 0;

        public async Task<bool> DeleteAsync(int id)
            => await repo.DeleteAsync(id) > 0;
    }
}