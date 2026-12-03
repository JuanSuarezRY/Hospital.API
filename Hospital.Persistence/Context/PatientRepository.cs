using Hospital.Domain.Entities;
using Hospital.Domain.Repository;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Hospital.Persistence.Context
{
    public class PatientRepository : IPatientRepository
    {
        private readonly string _connectionString;

        public PatientRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<int> CreatePatientAsync(Patient patient)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            using var command = new SqlCommand("CreatePatient", connection);
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@DocumentType", SqlDbType.Int).Value = patient.DocumentType;
            command.Parameters.Add("@IdentificationNumber", SqlDbType.NVarChar, 20).Value = patient.IdentificationNumber;
            command.Parameters.Add("@PatientName", SqlDbType.NVarChar, 100).Value = patient.PatientName;
            command.Parameters.Add("@BirthDate", SqlDbType.DateTime).Value = patient.BirthDate;
            command.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = patient.Email;
            command.Parameters.Add("@Gender", SqlDbType.Int).Value = patient.Gender;
            command.Parameters.Add("@Addres", SqlDbType.NVarChar, 100).Value = patient.Addres;
            command.Parameters.Add("@Phone", SqlDbType.Int).Value = patient.Phone;
            command.Parameters.Add("@Active", SqlDbType.Bit).Value = patient.Active;

            var outputIdParam = new SqlParameter("@Id", SqlDbType.BigInt)
            {
                Direction = ParameterDirection.Output
            };
            command.Parameters.Add(outputIdParam);

            await command.ExecuteNonQueryAsync();

            return (int)outputIdParam.Value;
        }

        public async Task<List<Patient>> GetPatientsAsync()
        {
            var patients = new List<Patient>();

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            using var command = new SqlCommand("GetPatient", connection);
            command.CommandType = CommandType.StoredProcedure;

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                patients.Add(MapearPaciente(reader));
            }

            return patients;
        }

        public async Task<bool?> UpdatePatientAsync(int id, Patient patient)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            using var command = new SqlCommand("UpdatePatient", connection);
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            command.Parameters.Add("@DocumentType", SqlDbType.Int).Value = patient.DocumentType;
            command.Parameters.Add("@IdentificationNumber", SqlDbType.NVarChar, 20).Value = patient.IdentificationNumber;
            command.Parameters.Add("@PatientName", SqlDbType.NVarChar, 100).Value = patient.PatientName;
            command.Parameters.Add("@BirthDate", SqlDbType.DateTime).Value = patient.BirthDate;
            command.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = (object?)patient.Email ?? DBNull.Value;
            command.Parameters.Add("@Gender", SqlDbType.Int).Value = patient.Gender;
            command.Parameters.Add("@Addres", SqlDbType.NVarChar, 100).Value = (object?)patient.Addres ?? DBNull.Value;
            command.Parameters.Add("@Phone", SqlDbType.Int).Value = patient.Phone;
            command.Parameters.Add("@Active", SqlDbType.Bit).Value = patient.Active;

            int rowsAffected = await command.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }

        private static Patient MapearPaciente(SqlDataReader reader)
        {
            int emailOrdinal = reader.GetOrdinal("Email");
            int addresOrdinal = reader.GetOrdinal("Addres");

            return new Patient
            {
                
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                DocumentType = reader.GetInt32(reader.GetOrdinal("DocumentType")),
                IdentificationNumber = reader.GetString(reader.GetOrdinal("IdentificationNumber")),
                PatientName = reader.GetString(reader.GetOrdinal("PatientName")),
                BirthDate = reader.GetDateTime(reader.GetOrdinal("BirthDate")),
                Email = reader.IsDBNull(emailOrdinal) ? null : reader.GetString(emailOrdinal),
                Gender = reader.GetInt32(reader.GetOrdinal("Gender")),
                Addres = reader.IsDBNull(addresOrdinal) ? null : reader.GetString(addresOrdinal),
                Phone = reader.GetInt32(reader.GetOrdinal("Phone")),
                Active = reader.GetBoolean(reader.GetOrdinal("Active"))
            };
        }
    }

}
