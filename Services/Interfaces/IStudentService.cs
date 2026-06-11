using SchoolApi.Common;
using SchoolApi.Dtos;

namespace SchoolApi.Services.Interfaces;

public interface IStudentService
{
    Task<IReadOnlyList<StudentDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<ServiceResult<StudentDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<ServiceResult<StudentDto>> CreateAsync(CreateStudentRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult> UpdateAsync(int id, UpdateStudentRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
