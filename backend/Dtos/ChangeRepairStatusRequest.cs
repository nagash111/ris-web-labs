using System.ComponentModel.DataAnnotations;

namespace backend.Dtos;

public class ChangeRepairStatusRequest
{
    [Required]
    public string Status { get; set; } = string.Empty;
}
