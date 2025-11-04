using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using System.Data;
using Jubo.Models;

namespace Jubo.Repositories
{
    public class OrderRepository(IDbConnection db) : IOrderRepository
    {
        private readonly IDbConnection _db = db;

        public Task<IEnumerable<Order>> GetByPatientAsync(int patientId)
            => _db.QueryAsync<Order>(
                "SELECT id, patient_id AS PatientId, message FROM orders WHERE patient_id=@patientId ORDER BY id",
                new { patientId });

        public async Task<int> CreateAsync(int patientId, string message)
            => await _db.ExecuteScalarAsync<int>(
                "INSERT INTO orders (patient_id, message) VALUES (@patientId, @message) RETURNING id",
                new { patientId, message });

        public Task<int> UpdateAsync(int id, string message)
            => _db.ExecuteAsync("UPDATE orders SET message=@message WHERE id=@id", new { id, message });

        public Task<int> DeleteAsync(int id)
            => _db.ExecuteAsync("DELETE FROM orders WHERE id=@id", new { id });
    }
}