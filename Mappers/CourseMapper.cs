using SchoolApi.Dtos;
using SchoolApi.Models;
using SchoolApi.Repositories.ReadModels;

namespace SchoolApi.Mappers;

public static class CourseMapper
{
    public static CourseDto ToDto(Course entity, string? departmentName = null)
    {
        return new CourseDto(
            entity.CourseId,
            entity.Title,
            entity.Credits,
            entity.DepartmentId,
            departmentName);
    }

    public static CourseDto ToDto(CourseDetails details)
    {
        return new CourseDto(
            details.CourseId,
            details.Title,
            details.Credits,
            details.DepartmentId,
            details.DepartmentName);
    }

    public static Course ToEntity(CreateCourseRequest request)
    {
        return new Course
        {
            CourseId = request.CourseId,
            Title = request.Title.Trim(),
            Credits = request.Credits,
            DepartmentId = request.DepartmentId
        };
    }

    public static void ApplyUpdate(Course entity, UpdateCourseRequest request)
    {
        entity.Title = request.Title.Trim();
        entity.Credits = request.Credits;
        entity.DepartmentId = request.DepartmentId;
    }
}
