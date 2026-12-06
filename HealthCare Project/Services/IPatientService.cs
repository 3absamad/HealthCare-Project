using HealthCare_Project.Dtos.Patient;
using HealthCare_Project.Entites;
using HealthCare_Project.Results;

namespace HealthCare_Project.Services
{
    public interface IPatientService
    {
        Task<GenericResult<IEnumerable<Patient>>> GetAllAsync();
        Task<GenericResult<PatientReadDto>> GetByIdAsync(int id);
        Task<GenericResult<Patient>> CreateAsync(Patient entity);
        Task<GenericResult<bool>> UpdateAsync(Patient entity);
        Task<GenericResult<bool>> DeleteAsync(int id);
    }
}
