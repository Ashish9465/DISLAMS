using AttendanceAPI.Models;
using FluentValidation;
using MediatR;

namespace AttendanceAPI.Application.Commands;

public class CreateAttendanceCommand : IRequest<int>
{
    public int? Id { get; set; } // Optional: if provided, will update existing record
    public int ClassId { get; set; }
    public DateTime Date { get; set; }
    public int TeacherId { get; set; }
    public int CreatedBy { get; set; }
    public List<StudentAttendanceItem> StudentAttendance { get; set; } = new();
}
public class CreateAttendanceCommandValidator : AbstractValidator<CreateAttendanceCommand>
{
    public CreateAttendanceCommandValidator(StudentAttendanceItemValidator studentAttendanceValidator)
    {
        RuleFor(x => x.ClassId)
            .GreaterThan(0)
            .WithMessage("ClassId must be greater than 0.");

        RuleFor(x => x.Date)
            .NotEmpty()
            .WithMessage("Date is required.");

        RuleFor(x => x.TeacherId)
            .GreaterThan(0)
            .WithMessage("TeacherId must be greater than 0.");

        RuleFor(x => x.StudentAttendance)
            .NotEmpty()
            .WithMessage("StudentAttendance list cannot be empty.")
            .ForEach(rule => rule.SetValidator(studentAttendanceValidator));
    }
}

public class StudentAttendanceItemValidator : AbstractValidator<StudentAttendanceItem>
{
    public StudentAttendanceItemValidator()
    {
        RuleFor(x => x.StudentId)
            .GreaterThan(0)
            .WithMessage("StudentId must be greater than 0.");

        RuleFor(x => x.Status)
            .NotEmpty()
            .WithMessage("Status is required.")
            .Must(x => x == StudentAttendanceStatus.Present ||
                       x == StudentAttendanceStatus.Absent ||
                       x == StudentAttendanceStatus.Late ||
                       x == StudentAttendanceStatus.Excused)
            .WithMessage("Status must be a valid value: Present, Absent, Late, or Excused.");
    }
} 

