using Hospital.Application.Features.Patients;
using Hospital.Domain.Repository;
using Hospital.Persistence.Context;

var builder = WebApplication.CreateBuilder(args);
// DIAGNÓSTICO SQLCLIENT
var sqlAssembly = typeof(Microsoft.Data.SqlClient.SqlConnection).Assembly;

Console.WriteLine($"SqlClient path: {sqlAssembly.Location}");
Console.WriteLine($"SqlClient version: {sqlAssembly.GetName().Version}");
Console.WriteLine($"Process architecture: {System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture}");
Console.WriteLine($"Runtime identifier: {System.Runtime.InteropServices.RuntimeInformation.RuntimeIdentifier}");


builder.Services.AddScoped<IPatientRepository, PatientRepository>();
builder.Services.AddScoped<PatientService>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Hospital API v1");

    });
}
//if (app.Environment.IsDevelopment())
//{
//    app.MapOpenApi();
//}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
