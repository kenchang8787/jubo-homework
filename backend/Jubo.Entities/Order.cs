using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jubo.Entities
{
    public record Order
    {
        public int Id { get; init; }
        public int PatientId { get; init; }
        public string Message { get; init; } = string.Empty;
    }
}