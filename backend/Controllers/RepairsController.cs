
using backend.Dtos;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/repairs")]
public class RepairsController : ControllerBase
{
    private readonly IRepairService repairService;
    private readonly ILogger<RepairsController> logger;

    public RepairsController(
        IRepairService repairService,
        ILogger<RepairsController> logger)
    {
        this.repairService = repairService;
        this.logger = logger;
    }

    [HttpGet]
    public ActionResult<List<RepairResponse>> GetAll()
    {
        var repairs = repairService.GetAll();
        return Ok(repairs.Select(ToResponse).ToList());
    }

    [HttpGet("{id}")]
    public ActionResult<RepairResponse> GetById(int id)
    {
        var repair = repairService.GetById(id);

        if (repair == null)
            return Problem(statusCode: 404, title: "Заявка не найдена");

        return Ok(ToResponse(repair));
    }

    [HttpPost]
    public ActionResult<RepairResponse> Create(
        [FromBody] CreateRepairRequest request,
        [FromHeader(Name = "X-User-Id")] int? userId)
    {
        try
        {
            var repair = repairService.Create(request, userId ?? 1);

            return CreatedAtAction(
                nameof(GetById),
                new { id = repair.Id },
                ToResponse(repair));
        }
        catch (Exception ex)
        {
            logger.LogError(
                "CreateRepair failed; siteId={SiteId}; error={Error}",
                request.SiteId,
                ex.GetType().Name);

            return Problem(
                statusCode: 500,
                title: "Не удалось создать заявку");
        }
    }

    [HttpPatch("{id}/assignee")]
    public ActionResult<RepairResponse> Assign(
        int id,
        [FromBody] AssignRepairRequest request)
    {
        try
        {
            var repair = repairService.Assign(id, request.AssigneeUserId);

            if (repair == null)
                return Problem(statusCode: 404, title: "Заявка не найдена");

            return Ok(ToResponse(repair));
        }
        catch (InvalidOperationException ex)
        {
            return Problem(statusCode: 409, title: ex.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(
                "AssignRepair failed; repairId={RepairId}; error={Error}",
                id,
                ex.GetType().Name);

            return Problem(
                statusCode: 500,
                title: "Не удалось назначить исполнителя");
        }
    }

    [HttpPatch("{id}/status")]
    public ActionResult<RepairResponse> ChangeStatus(
        int id,
        [FromBody] ChangeRepairStatusRequest request,
        [FromHeader(Name = "X-User-Id")] int? userId)
    {
        try
        {
            var repair = repairService.ChangeStatus(
                id,
                request.Status,
                userId ?? 1);

            if (repair == null)
                return Problem(statusCode: 404, title: "Заявка не найдена");

            return Ok(ToResponse(repair));
        }
        catch (ArgumentException ex)
        {
            return Problem(statusCode: 400, title: ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Problem(statusCode: 409, title: ex.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(
                "ChangeRepairStatus failed; repairId={RepairId}; error={Error}",
                id,
                ex.GetType().Name);

            return Problem(
                statusCode: 500,
                title: "Не удалось изменить статус заявки");
        }
    }

    private static RepairResponse ToResponse(Repair repair)
    {
        return new RepairResponse
        {
            Id = repair.Id,
            Number = repair.Number,
            Title = repair.Title,
            SiteId = repair.SiteId,
            Description = repair.Description,
            Status = repair.Status,
            AssigneeUserId = repair.AssigneeUserId,
            CreatedByUserId = repair.CreatedByUserId,
            CreatedAt = repair.CreatedAt
        };
    }
}
