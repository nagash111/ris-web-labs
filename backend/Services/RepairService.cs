using backend.Data;
using backend.Dtos;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public class RepairService : IRepairService
{
    private readonly AppDbContext db;

    public RepairService(AppDbContext db)
    {
        this.db = db;
    }

    public List<Repair> GetAll()
    {
        return db.Repairs
            .AsNoTracking()
            .ToList();
    }

    public Repair? GetById(int id)
    {
        return db.Repairs
            .FirstOrDefault(r => r.Id == id);
    }

    public Repair Create(CreateRepairRequest request, int createdByUserId)
    {
        var repair = new Repair
        {
            Number = $"R-{DateTime.UtcNow:yyyyMMddHHmmssfff}",
            Title = request.Title,
            SiteId = request.SiteId,
            Description = request.Description,
            Status = "New",
            CreatedByUserId = createdByUserId,
            AssigneeUserId = null,
            CreatedAt = DateTime.UtcNow
        };

        db.Repairs.Add(repair);
        db.SaveChanges();

        return repair;
    }

    public Repair? Assign(int id, int assigneeUserId)
    {
        var repair = GetById(id);

        if (repair == null)
            return null;

        if (repair.Status != "New")
            throw new InvalidOperationException(
                "Нельзя назначить исполнителя для этой заявки");

        repair.AssigneeUserId = assigneeUserId;

        db.SaveChanges();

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
                throw new InvalidOperationException(
                    "Нельзя начать работу без исполнителя");

            if (repair.AssigneeUserId != currentUserId)
                throw new InvalidOperationException(
                    "В работу может перевести только назначенный исполнитель");

            if (repair.Status != "New")
                throw new InvalidOperationException(
                    "Недопустимый переход статуса");
        }
        else if (status == "Closed")
        {
            if (repair.Status != "InProgress" ||
                repair.AssigneeUserId != currentUserId)
                throw new InvalidOperationException(
                    "Закрыть заявку может только назначенный исполнитель");
        }
        else if (status == "Cancelled")
        {
            if (repair.Status != "New")
                throw new InvalidOperationException(
                    "Отменить можно только новую заявку");
        }
        else
        {
            throw new ArgumentException("Неизвестный статус");
        }

        repair.Status = status;

        db.SaveChanges();

        return repair;
    }
}
