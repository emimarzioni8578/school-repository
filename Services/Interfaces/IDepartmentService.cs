using SchoolApi.Common;
using SchoolApi.Dtos;

namespace SchoolApi.Services.Interfaces;

public interface IDepartmentService
{
    Task<IReadOnlyList<DepartmentDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<ServiceResult<DepartmentDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<ServiceResult<DepartmentDto>> CreateAsync(CreateDepartmentRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult> UpdateAsync(int id, UpdateDepartmentRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
