using System.ComponentModel.DataAnnotations;

namespace backend.Dtos;

public class CreateRepairRequest
{
    [Required]
    [StringLength(80, MinimumLength = 5, ErrorMessage = "Тема должна содержать от 5 до 80 символов")]
    public string Title { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Номер участка должен быть целым числом больше нуля")]
    public int SiteId { get; set; }

    [Required]
    [StringLength(500, MinimumLength = 10, ErrorMessage = "Описание должно содержать от 10 до 500 символов")]
    public string Description { get; set; } = string.Empty;
}
