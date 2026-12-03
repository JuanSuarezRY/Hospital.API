using Hospital.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Domain.Repository
{
    public interface IPatientRepository
    {
        Task<bool?> UpdatePatientAsync(int id, Patient patient);
        Task<int> CreatePatientAsync(Patient patient);
        Task<List<Patient>> GetPatientsAsync();
    }
}
