using Deli.DATA;
using Deli.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Deli.Controllers;

public class StatisticsController : BaseController
{
    private readonly DataContext _dataContext;

    public StatisticsController(DataContext dataContext)
    {
        _dataContext = dataContext;
    }

    [ProducesResponseType(typeof(StatisticsDto), 200)]
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var dto = new StatisticsDto();
        
        var now = DateTime.UtcNow;
        var todayStart = now.Date;
        var weekStart = todayStart.AddDays(-(int)todayStart.DayOfWeek);
        var monthStart = new DateTime(todayStart.Year, todayStart.Month, 1);
        var monthEnd = monthStart.AddMonths(1).AddTicks(-1);
    
        dto.NumNewUsers = await _dataContext.Users
            .Where(u => u.CreationDate >= weekStart)
            .CountAsync();
    
        dto.NumTodayOrders = await _dataContext.Orders
            .Where(o => o.OrderDate >= todayStart)
            .CountAsync();
    
        dto.NumOrderTypePending = await _dataContext.Orders
            .Where(o => o.OrderDate >= todayStart && o.OrderStatus == OrderStatus.Pending)
            .CountAsync();
        dto.NumOrderTypeAccepted = await _dataContext.Orders
            .Where(o => o.OrderDate >= todayStart && o.OrderStatus == OrderStatus.Accepted)
            .CountAsync();
        dto.NumOrderTypeShipped = await _dataContext.Orders
            .Where(o => o.OrderDate >= todayStart && o.OrderStatus == OrderStatus.Shipped)
            .CountAsync();
        dto.NumOrderTypeDelivered = await _dataContext.Orders
            .Where(o => o.OrderDate >= todayStart && o.OrderStatus == OrderStatus.Delivered)
            .CountAsync();
        dto.NumOrderTypeCanceled = await _dataContext.Orders
            .Where(o => o.OrderDate >= todayStart && o.OrderStatus == OrderStatus.Canceled)
            .CountAsync();
        dto.NumOrderTypeRejected = await _dataContext.Orders
            .Where(o => o.OrderDate >= todayStart && o.OrderStatus == OrderStatus.Rejected)
            .CountAsync();
        
        dto.ThisDayOrdersGraph = Enumerable.Range(0, 24)
            .Select(hour => _dataContext.Orders
                .Count(o => o.OrderDate >= todayStart.AddHours(hour) && o.OrderDate < todayStart.AddHours(hour + 1)))
            .ToList();
        dto.ThisWeekOrdersGraph = Enumerable.Range(0, 7)
            .Select(dayOffset => _dataContext.Orders
                .Count(o => o.OrderDate >= weekStart.AddDays(dayOffset) && o.OrderDate < weekStart.AddDays(dayOffset + 1)))
            .ToList();
        dto.ThisMonthOrdersGraph = Enumerable.Range(1, DateTime.DaysInMonth(todayStart.Year, todayStart.Month))
            .Select(day => _dataContext.Orders
                .Count(o => o.OrderDate >= monthStart.AddDays(day - 1) && o.OrderDate < monthStart.AddDays(day)))
            .ToList();
    
        return Ok(dto);    
    }
}

public class StatisticsDto
{
    public int NumNewUsers { get; set; }
    
    public int NumTodayOrders { get; set; }
    
    public int NumOrderTypePending { get; set; }
    public int NumOrderTypeAccepted { get; set; }
    public int NumOrderTypeShipped { get; set; }
    public int NumOrderTypeDelivered { get; set; }
    public int NumOrderTypeCanceled { get; set; }
    public int NumOrderTypeRejected { get; set; }

    public List<int> ThisDayOrdersGraph { get; set; }
    public List<int> ThisWeekOrdersGraph { get; set; }
    public List<int> ThisMonthOrdersGraph { get; set; }
}