using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jubo.Models
{
    public record OrderCreateDto(int PatientId, string Message);

    public record OrderUpdateDto(string Message);
}
