using Microsoft.AspNetCore.Mvc;
using SchoolApi.Dtos;
using SchoolApi.Services.Interfaces;

namespace SchoolApi.Controllers;

[ApiController]
[Route("api/student-grades")]
public sealed class StudentGradesController : ApiControllerBase
{
    private readonly IStudentGradeService _studentGradeService;

    public StudentGradesController(IStudentGradeService studentGradeService)
    {
        _studentGradeService = studentGradeService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<StudentGradeDto>>> GetAll(CancellationToken cancellationToken)
    {
        var studentGrades = await _studentGradeService.GetAllAsync(cancellationToken);
        return Ok(studentGrades);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<StudentGradeDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _studentGradeService.GetByIdAsync(id, cancellationToken);
        return ToActionResult(result);
    }

    [HttpPost]
    public async Task<ActionResult<StudentGradeDto>> Create(CreateStudentGradeRequest request, CancellationToken cancellationToken)
    {
        var result = await _studentGradeService.CreateAsync(request, cancellationToken);

        if (!result.IsSuccess)
        {
            return ToActionResult(result);
        }

        return CreatedAtAction(nameof(GetById), new { id = result.Value!.EnrollmentId }, result.Value);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateStudentGradeRequest request, CancellationToken cancellationToken)
    {
        var result = await _studentGradeService.UpdateAsync(id, request, cancellationToken);
        return ToActionResult(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _studentGradeService.DeleteAsync(id, cancellationToken);
        return ToActionResult(result);
    }
}
