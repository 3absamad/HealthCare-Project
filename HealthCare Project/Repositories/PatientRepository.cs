using HealthCare_Project.Data;
using HealthCare_Project.Dtos.Patient;
using HealthCare_Project.Entites;
using HealthCare_Project.Results;
using Microsoft.EntityFrameworkCore;

namespace HealthCare_Project.Repositories
{
    public class PatientRepository : IPatientRepository
    {
        private readonly ApplicationDbContext _dbContext;
        public PatientRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Patient>> GetAllAsync()
        => await _dbContext.Patients.ToListAsync();

        public async Task<PaginatedList<Patient>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm = null)
        {
            var totalCount = 0;
            List<Patient> patients = new List<Patient>();
            if (searchTerm is not null)
            {
                patients = await _dbContext.Patients
                   .Where(p => p.Name.Contains(searchTerm))
                   .Skip((pageNumber - 1) * pageSize)
                   .Take(pageSize)
                   .ToListAsync();

                totalCount = await _dbContext.Patients
                    .CountAsync(p => p.Name.Contains(searchTerm));
            }

            else
            {
                patients = await _dbContext.Patients
                                            .Skip((pageNumber - 1) * pageSize)
                                            .Take(pageSize)
                                            .ToListAsync();

                totalCount = await _dbContext.Patients
                                           .CountAsync();
            }

            var paginatedList = new PaginatedList<Patient>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalRecords = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                Data = patients
            };

            return paginatedList;
        }

        public async Task<Patient?> GetByIdAsync(int id)
            => await _dbContext.Patients.FindAsync(id);

        public async Task<Patient> CreateAsync(Patient patient)
        { await _dbContext.Set<Patient>().AddAsync(patient);
            await _dbContext.SaveChangesAsync();
            return patient;
        }

        public async Task<bool> UpdateAsync(Patient patient)
        {
            var entity = await GetByIdAsync(patient.Id);
            if (entity is null)
                return false;

            _dbContext.Patients.Update(patient);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            if (entity is null)
                return false;

            _dbContext.Patients.Remove(entity);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}
