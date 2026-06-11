using SchoolApi.Common;
using SchoolApi.Dtos;
using SchoolApi.Mappers;
using SchoolApi.Repositories.Interfaces;
using SchoolApi.Services.Interfaces;

namespace SchoolApi.Services;

public sealed class StudentGradeService : IStudentGradeService
{
    private readonly IStudentGradeRepository _studentGradeRepository;
    private readonly IStudentRepository _studentRepository;
    private readonly ICourseRepository _courseRepository;

    public StudentGradeService(
        IStudentGradeRepository studentGradeRepository,
        IStudentRepository studentRepository,
        ICourseRepository courseRepository)
    {
        _studentGradeRepository = studentGradeRepository;
        _studentRepository = studentRepository;
        _courseRepository = courseRepository;
    }

    public async Task<IReadOnlyList<StudentGradeDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var grades = await _studentGradeRepository.GetAllDetailsAsync(cancellationToken);
        return grades.Select(StudentGradeMapper.ToDto).ToList();
    }

    public async Task<ServiceResult<StudentGradeDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var grade = await _studentGradeRepository.GetDetailsByIdAsync(id, cancellationToken);

        return grade is null
            ? ServiceResult<StudentGradeDto>.NotFound($"Student grade with id {id} was not found.")
            : ServiceResult<StudentGradeDto>.Success(StudentGradeMapper.ToDto(grade));
    }

    public async Task<ServiceResult<StudentGradeDto>> CreateAsync(CreateStudentGradeRequest request, CancellationToken cancellationToken = default)
    {
        var studentExists = await _studentRepository.GetByIdAsync(request.StudentId, trackChanges: false, cancellationToken) is not null;
        if (!studentExists)
        {
            return ServiceResult<StudentGradeDto>.Validation("Student does not exist.");
        }

        var courseExists = await _courseRepository.ExistsAsync(request.CourseId, cancellationToken);
        if (!courseExists)
        {
            return ServiceResult<StudentGradeDto>.Validation("Course does not exist.");
        }

        var studentGrade = StudentGradeMapper.ToEntity(request);

        _studentGradeRepository.Add(studentGrade);
        await _studentGradeRepository.SaveChangesAsync(cancellationToken);

        var createdGrade = await _studentGradeRepository.GetDetailsByIdAsync(studentGrade.EnrollmentId, cancellationToken);
        return ServiceResult<StudentGradeDto>.Success(StudentGradeMapper.ToDto(createdGrade!));
    }

    public async Task<ServiceResult> UpdateAsync(int id, UpdateStudentGradeRequest request, CancellationToken cancellationToken = default)
    {
        var studentGrade = await _studentGradeRepository.GetByIdAsync(id, trackChanges: true, cancellationToken);
        if (studentGrade is null)
        {
            return ServiceResult.NotFound($"Student grade with id {id} was not found.");
        }

        StudentGradeMapper.ApplyUpdate(studentGrade, request);
        await _studentGradeRepository.SaveChangesAsync(cancellationToken);

        return ServiceResult.Success();
    }

    public async Task<ServiceResult> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var studentGrade = await _studentGradeRepository.GetByIdAsync(id, trackChanges: true, cancellationToken);
        if (studentGrade is null)
        {
            return ServiceResult.NotFound($"Student grade with id {id} was not found.");
        }

        _studentGradeRepository.Remove(studentGrade);
        await _studentGradeRepository.SaveChangesAsync(cancellationToken);

        return ServiceResult.Success();
    }
}
