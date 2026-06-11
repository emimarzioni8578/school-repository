using FluentValidation;
using Microsoft.EntityFrameworkCore;
using SchoolApi.Data;
using SchoolApi.Filters;
using SchoolApi.Repositories;
using SchoolApi.Repositories.Interfaces;
using SchoolApi.Services;
using SchoolApi.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options => options.Filters.Add<FluentValidationFilter>());
builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("SchoolDb")
    ?? throw new InvalidOperationException("Connection string 'SchoolDb' was not found.");

builder.Services.AddDbContext<SchoolContext>(options =>
    options.UseSqlServer(connectionString));

// Repositories
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
builder.Services.AddScoped<ICourseRepository, CourseRepository>();
builder.Services.AddScoped<IStudentGradeRepository, StudentGradeRepository>();

// Services. Controllers depend on services only.
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<IDepartmentService, DepartmentService>();
builder.Services.AddScoped<ICourseService, CourseService>();
builder.Services.AddScoped<IStudentGradeService, StudentGradeService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();

app.MapGet("/", () => Results.Redirect("/openapi/v1.json"))
   .ExcludeFromDescription();

app.Run();
