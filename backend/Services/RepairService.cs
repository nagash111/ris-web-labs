using backend.Dtos;
using backend.Models;

namespace backend.Services;

public class RepairService : IRepairService
{
    private readonly List<Repair> repairs = new();

    private int nextId = 1;

    public List<Repair> GetAll()
    {
        return repairs;
    }

    public Repair? GetById(int id)
    {
        return repairs.FirstOrDefault(r => r.Id == id);
    }

    public Repair Create(CreateRepairRequest request, int createdByUserId)
    {
        var repair = new Repair
        {
            Id = nextId,
            Number = $"R-{100 + nextId}",
            Title = request.Title,
            SiteId = request.SiteId,
            Description = request.Description,
            Status = "New",
            CreatedByUserId = createdByUserId,
            AssigneeUserId = null,
            CreatedAt = DateTime.UtcNow
        };

        repairs.Add(repair);
        nextId++;

        return repair;
    }

    public Repair? Assign(int id, int assigneeUserId)
    {
        var repair = GetById(id);

        if (repair == null)
            return null;

        if (repair.Status != "New")
            throw new InvalidOperationException("Нельзя назначить исполнителя для этой заявки");

        repair.AssigneeUserId = assigneeUserId;

        return repair;
    }

    public Repair? ChangeStatus(int id, string status, int currentUserId)
    {
        var repair = GetById(id);

        if (repair == null)
            return null;

        if (status == "InProgress")
        {
            if (repair.AssigneeUserId == null)
                throw new InvalidOperationException("Нельзя начать работу без исполнителя");

            if (repair.AssigneeUserId != currentUserId)
                throw new InvalidOperationException("В работу может перевести только назначенный исполнитель");

            if (repair.Status != "New")
                throw new InvalidOperationException("Недопустимый переход статуса");
        }
        else if (status == "Closed")
        {
            if (repair.Status != "InProgress" || repair.AssigneeUserId != currentUserId)
                throw new InvalidOperationException("Закрыть заявку может только назначенный исполнитель");
        }
        else if (status == "Cancelled")
        {
            if (repair.Status != "New")
                throw new InvalidOperationException("Отменить можно только новую заявку");
        }
        else
        {
            throw new ArgumentException("Неизвестный статус");
        }

        repair.Status = status;

        return repair;
    }
}
