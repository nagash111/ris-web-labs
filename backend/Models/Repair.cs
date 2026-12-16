namespace backend.Models;

public class Repair
{
    public int Id { get; set; }

    public string Number { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Status { get; set; } = "New";

    public int SiteId { get; set; }

    public int CreatedByUserId { get; set; }

    public int? AssigneeUserId { get; set; }

    public DateTime CreatedAt { get; set; }

    // Связь с площадкой
    public Site Site { get; set; } = null!;

    // Пользователь, создавший заявку
    public User CreatedByUser { get; set; } = null!;

    // Пользователь, которому назначена заявка
    public User? AssigneeUser { get; set; }
}