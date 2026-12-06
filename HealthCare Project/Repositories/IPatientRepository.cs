using HealthCare_Project.Entites;
using HealthCare_Project.Results;
using Microsoft.EntityFrameworkCore;

namespace HealthCare_Project.Repositories
{
    public interface IPatientRepository
    {
        Task<IEnumerable<Patient>> GetAllAsync();

        Task<PaginatedList<Patient>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm = null);

        Task<Patient?> GetByIdAsync(int id);

        Task<Patient> CreateAsync(Patient patient);

        Task<bool> UpdateAsync(Patient patient);

        Task<bool> DeleteAsync(int id);

    }
}

  
