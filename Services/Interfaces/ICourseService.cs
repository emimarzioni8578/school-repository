using SchoolApi.Common;
using SchoolApi.Dtos;

namespace SchoolApi.Services.Interfaces;

public interface ICourseService
{
    Task<IReadOnlyList<CourseDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<ServiceResult<CourseDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<ServiceResult<CourseDto>> CreateAsync(CreateCourseRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult> UpdateAsync(int id, UpdateCourseRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
