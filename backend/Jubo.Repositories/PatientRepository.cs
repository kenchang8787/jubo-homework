using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Jubo.Models;

namespace Jubo.Repositories
{
    public class PatientRepository(IDbConnection db) : IPatientRepository
    {
        private readonly IDbConnection _db = db;

        public Task<IEnumerable<Patient>> GetAllAsync()
            => _db.QueryAsync<Patient>("SELECT id, name FROM patients ORDER BY id");

        public Task<Patient?> GetAsync(int id)
            => _db.QueryFirstOrDefaultAsync<Patient>(
                "SELECT id, name FROM patients WHERE id=@id", new { id });
    }
}