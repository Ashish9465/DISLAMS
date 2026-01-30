using MediatR;
using System.ComponentModel.DataAnnotations;

namespace AttendanceAPI.Application.Commands;

public class RequestReopenCommand : IRequest<Unit>
{
    public int Id { get; set; }
    public int RequestedBy { get; set; }
    [Required]
    public string Reason { get; set; } = string.Empty;
}
