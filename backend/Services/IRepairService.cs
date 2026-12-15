using backend.Dtos;
using backend.Models;

namespace backend.Services;

public interface IRepairService
{
    List<Repair> GetAll();

    Repair? GetById(int id);

    Repair Create(CreateRepairRequest request, int createdByUserId);

    Repair? Assign(int id, int assigneeUserId);

    Repair? ChangeStatus(int id, string status, int currentUserId);
}
