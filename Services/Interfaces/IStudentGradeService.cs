using SchoolApi.Common;
using SchoolApi.Dtos;

namespace SchoolApi.Services.Interfaces;

public interface IStudentGradeService
{
    Task<IReadOnlyList<StudentGradeDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<ServiceResult<StudentGradeDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<ServiceResult<StudentGradeDto>> CreateAsync(CreateStudentGradeRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult> UpdateAsync(int id, UpdateStudentGradeRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
