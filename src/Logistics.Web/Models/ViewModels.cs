using System.ComponentModel.DataAnnotations;

namespace Logistics.Web.Models;

public class LoginViewModel
{
    [Required] [EmailAddress] public string Email { get; set; } = "";
    [Required] [DataType(DataType.Password)] public string Password { get; set; } = "";
}

public class DashboardViewModel
{
    public int Total { get; set; }
    public int Delivered { get; set; }
    public int Pending { get; set; }
    public int InReview { get; set; }
    public int Incidents { get; set; }
}

public class FinanceViewModel
{
    public decimal TotalRevenue { get; set; }
    public decimal PendingRevenue { get; set; }
    public int ShipmentCount { get; set; }
    public decimal AvgTicket { get; set; }
}
