using SchoolApi.Common;
using SchoolApi.Dtos;
using SchoolApi.Mappers;
using SchoolApi.Repositories.Interfaces;
using SchoolApi.Services.Interfaces;

namespace SchoolApi.Services;

public sealed class DepartmentService : IDepartmentService
{
    private readonly IDepartmentRepository _departmentRepository;

    public DepartmentService(IDepartmentRepository departmentRepository)
    {
        _departmentRepository = departmentRepository;
    }

    public async Task<IReadOnlyList<DepartmentDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var departments = await _departmentRepository.GetAllAsync(cancellationToken);
        return departments.Select(DepartmentMapper.ToDto).ToList();
    }

    public async Task<ServiceResult<DepartmentDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var department = await _departmentRepository.GetByIdAsync(id, trackChanges: false, cancellationToken);

        return department is null
            ? ServiceResult<DepartmentDto>.NotFound($"Department with id {id} was not found.")
            : ServiceResult<DepartmentDto>.Success(DepartmentMapper.ToDto(department));
    }

    public async Task<ServiceResult<DepartmentDto>> CreateAsync(CreateDepartmentRequest request, CancellationToken cancellationToken = default)
    {
        var exists = await _departmentRepository.ExistsAsync(request.DepartmentId, cancellationToken);
        if (exists)
        {
            return ServiceResult<DepartmentDto>.Conflict("A department with this id already exists.");
        }

        var department = DepartmentMapper.ToEntity(request);

        _departmentRepository.Add(department);
        await _departmentRepository.SaveChangesAsync(cancellationToken);

        return ServiceResult<DepartmentDto>.Success(DepartmentMapper.ToDto(department));
    }

    public async Task<ServiceResult> UpdateAsync(int id, UpdateDepartmentRequest request, CancellationToken cancellationToken = default)
    {
        var department = await _departmentRepository.GetByIdAsync(id, trackChanges: true, cancellationToken);
        if (department is null)
        {
            return ServiceResult.NotFound($"Department with id {id} was not found.");
        }

        DepartmentMapper.ApplyUpdate(department, request);
        await _departmentRepository.SaveChangesAsync(cancellationToken);

        return ServiceResult.Success();
    }

    public async Task<ServiceResult> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var department = await _departmentRepository.GetByIdAsync(id, trackChanges: true, cancellationToken);
        if (department is null)
        {
            return ServiceResult.NotFound($"Department with id {id} was not found.");
        }

        var hasCourses = await _departmentRepository.HasCoursesAsync(id, cancellationToken);
        if (hasCourses)
        {
            return ServiceResult.Conflict("Cannot delete the department because it has courses assigned.");
        }

        _departmentRepository.Remove(department);
        await _departmentRepository.SaveChangesAsync(cancellationToken);

        return ServiceResult.Success();
    }
}
