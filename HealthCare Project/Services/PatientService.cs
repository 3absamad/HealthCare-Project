using AutoMapper;
using HealthCare_Project.Dtos.Patient;
using HealthCare_Project.Entites;
using HealthCare_Project.Repositories;
using HealthCare_Project.Results;

namespace HealthCare_Project.Services
{
    public class PatientService(IPatientRepository repository, IMapper mapper) : IPatientService
    {
        public async Task<GenericResult<Patient>> CreateAsync(Patient entity)
        {
            var model = await repository.CreateAsync(entity);

            if (model is null)
                return GenericResult<Patient>.Failure("");

            return GenericResult<Patient>.Success(model);
        }

        public async Task<GenericResult<bool>> DeleteAsync(int id)
        {
            var isDeleted = await repository.DeleteAsync(id);

            return isDeleted ? GenericResult<bool>.Success(true) : GenericResult<bool>.Failure("Failed to delete patient.");
        }

        public Task<GenericResult<IEnumerable<Patient>>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<GenericResult<PatientReadDto>> GetByIdAsync(int id)
        {
            var entity = await repository.GetByIdAsync(id);

            if (entity is null)
                return GenericResult<PatientReadDto>.Failure($"Patient with Id = {id} is not found.");

            var response = mapper.Map<PatientReadDto>(entity);

            return GenericResult<PatientReadDto>.Success(response);
        }

        public Task<GenericResult<bool>> UpdateAsync(Patient entity)
        {
            throw new NotImplementedException();
        }
    }
}
