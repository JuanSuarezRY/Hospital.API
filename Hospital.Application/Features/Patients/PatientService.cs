using Hospital.Domain.Entities;
using Hospital.Domain.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Hospital.Application.Features.Patients
{
    public class PatientService
    {
        private readonly IPatientRepository _patientRepository;

        public PatientService(IPatientRepository PatientRepository)
        {
            _patientRepository = PatientRepository;
        }
        public async Task<int> RegisterPatientAsync(Patient patient)
        {
            return await _patientRepository.CreatePatientAsync(patient);
        }
        public async Task<List<Patient>> GetAllPatientsAsync()
        {
            return await _patientRepository.GetPatientsAsync();
        }
        public async Task<bool?> UpdatePatientAsync(int id, Patient patient)
        {
            if (id <= 0) throw new ArgumentException("El ID debe ser mayor a cero.");
            return await _patientRepository.UpdatePatientAsync(id, patient);
        }
    }
}
