using System.ComponentModel.DataAnnotations;

namespace backend.Dtos;

public class AssignRepairRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "ID исполнителя должен быть больше нуля")]
    public int AssigneeUserId { get; set; }
}
