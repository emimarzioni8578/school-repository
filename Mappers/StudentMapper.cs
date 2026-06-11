using SchoolApi.Dtos;
using SchoolApi.Models;

namespace SchoolApi.Mappers;

public static class StudentMapper
{
    public static StudentDto ToDto(Person entity)
    {
        return new StudentDto(
            entity.PersonId,
            entity.FirstName,
            entity.LastName,
            entity.EnrollmentDate);
    }

    public static Person ToEntity(CreateStudentRequest request)
    {
        return new Person
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            EnrollmentDate = request.EnrollmentDate,
            HireDate = null,
            Discriminator = "Student"
        };
    }

    public static void ApplyUpdate(Person entity, UpdateStudentRequest request)
    {
        entity.FirstName = request.FirstName.Trim();
        entity.LastName = request.LastName.Trim();
        entity.EnrollmentDate = request.EnrollmentDate;
        entity.HireDate = null;
        entity.Discriminator = "Student";
    }
}
