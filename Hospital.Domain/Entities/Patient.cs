using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Domain.Entities
{
    public class Patient
    {
        public long Id { get; set; }
        public int DocumentType { get; set; }
        public string IdentificationNumber { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public string Email { get; set; } = string.Empty;
        public int Gender { get; set; }
        public string Addres { get; set; } = string.Empty;
        public int Phone { get; set; }
        public bool Active { get; set; }
    }
}
