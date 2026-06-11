using SchoolApi.Common;
using SchoolApi.Dtos;
using SchoolApi.Mappers;
using SchoolApi.Repositories.Interfaces;
using SchoolApi.Services.Interfaces;

namespace SchoolApi.Services;

public sealed class StudentService : IStudentService
{
    private readonly IStudentRepository _studentRepository;

    public StudentService(IStudentRepository studentRepository)
    {
        _studentRepository = studentRepository;
    }

    public async Task<IReadOnlyList<StudentDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var students = await _studentRepository.GetAllAsync(cancellationToken);
        return students.Select(StudentMapper.ToDto).ToList();
    }

    public async Task<ServiceResult<StudentDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var student = await _studentRepository.GetByIdAsync(id, trackChanges: false, cancellationToken);

        return student is null
            ? ServiceResult<StudentDto>.NotFound($"Student with id {id} was not found.")
            : ServiceResult<StudentDto>.Success(StudentMapper.ToDto(student));
    }

    public async Task<ServiceResult<StudentDto>> CreateAsync(CreateStudentRequest request, CancellationToken cancellationToken = default)
    {
        var student = StudentMapper.ToEntity(request);

        _studentRepository.Add(student);
        await _studentRepository.SaveChangesAsync(cancellationToken);

        return ServiceResult<StudentDto>.Success(StudentMapper.ToDto(student));
    }

    public async Task<ServiceResult> UpdateAsync(int id, UpdateStudentRequest request, CancellationToken cancellationToken = default)
    {
        var student = await _studentRepository.GetByIdAsync(id, trackChanges: true, cancellationToken);
        if (student is null)
        {
            return ServiceResult.NotFound($"Student with id {id} was not found.");
        }

        StudentMapper.ApplyUpdate(student, request);
        await _studentRepository.SaveChangesAsync(cancellationToken);

        return ServiceResult.Success();
    }

    public async Task<ServiceResult> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var student = await _studentRepository.GetByIdAsync(id, trackChanges: true, cancellationToken);
        if (student is null)
        {
            return ServiceResult.NotFound($"Student with id {id} was not found.");
        }

        var hasGrades = await _studentRepository.HasGradesAsync(id, cancellationToken);
        if (hasGrades)
        {
            return ServiceResult.Conflict("Cannot delete the student because it has grades assigned.");
        }

        _studentRepository.Remove(student);
        await _studentRepository.SaveChangesAsync(cancellationToken);

        return ServiceResult.Success();
    }
}
