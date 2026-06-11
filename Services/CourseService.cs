using SchoolApi.Common;
using SchoolApi.Dtos;
using SchoolApi.Mappers;
using SchoolApi.Repositories.Interfaces;
using SchoolApi.Services.Interfaces;

namespace SchoolApi.Services;

public sealed class CourseService : ICourseService
{
    private readonly ICourseRepository _courseRepository;
    private readonly IDepartmentRepository _departmentRepository;

    public CourseService(ICourseRepository courseRepository, IDepartmentRepository departmentRepository)
    {
        _courseRepository = courseRepository;
        _departmentRepository = departmentRepository;
    }

    public async Task<IReadOnlyList<CourseDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var courses = await _courseRepository.GetAllWithDepartmentAsync(cancellationToken);
        return courses.Select(CourseMapper.ToDto).ToList();
    }

    public async Task<ServiceResult<CourseDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var course = await _courseRepository.GetDetailsByIdAsync(id, cancellationToken);

        return course is null
            ? ServiceResult<CourseDto>.NotFound($"Course with id {id} was not found.")
            : ServiceResult<CourseDto>.Success(CourseMapper.ToDto(course));
    }

    public async Task<ServiceResult<CourseDto>> CreateAsync(CreateCourseRequest request, CancellationToken cancellationToken = default)
    {
        var departmentExists = await _departmentRepository.ExistsAsync(request.DepartmentId, cancellationToken);
        if (!departmentExists)
        {
            return ServiceResult<CourseDto>.Validation("Department does not exist.");
        }

        var exists = await _courseRepository.ExistsAsync(request.CourseId, cancellationToken);
        if (exists)
        {
            return ServiceResult<CourseDto>.Conflict("A course with this id already exists.");
        }

        var course = CourseMapper.ToEntity(request);

        _courseRepository.Add(course);
        await _courseRepository.SaveChangesAsync(cancellationToken);

        var createdCourse = await _courseRepository.GetDetailsByIdAsync(course.CourseId, cancellationToken);
        return ServiceResult<CourseDto>.Success(CourseMapper.ToDto(createdCourse!));
    }

    public async Task<ServiceResult> UpdateAsync(int id, UpdateCourseRequest request, CancellationToken cancellationToken = default)
    {
        var course = await _courseRepository.GetByIdAsync(id, trackChanges: true, cancellationToken);
        if (course is null)
        {
            return ServiceResult.NotFound($"Course with id {id} was not found.");
        }

        var departmentExists = await _departmentRepository.ExistsAsync(request.DepartmentId, cancellationToken);
        if (!departmentExists)
        {
            return ServiceResult.Validation("Department does not exist.");
        }

        CourseMapper.ApplyUpdate(course, request);
        await _courseRepository.SaveChangesAsync(cancellationToken);

        return ServiceResult.Success();
    }

    public async Task<ServiceResult> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var course = await _courseRepository.GetByIdAsync(id, trackChanges: true, cancellationToken);
        if (course is null)
        {
            return ServiceResult.NotFound($"Course with id {id} was not found.");
        }

        var hasGrades = await _courseRepository.HasGradesAsync(id, cancellationToken);
        if (hasGrades)
        {
            return ServiceResult.Conflict("Cannot delete the course because it has grades assigned.");
        }

        _courseRepository.Remove(course);
        await _courseRepository.SaveChangesAsync(cancellationToken);

        return ServiceResult.Success();
    }
}
