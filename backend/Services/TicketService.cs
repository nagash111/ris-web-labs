namespace backend.Services;

public class TicketService : ITicketService
{
    public string GetServiceStatus()
    {
        return "Сервис обработки заявок готов к работе";
    }
}
