using Deli.DATA;
using Deli.Entities;
using Deli.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Deli.Controllers;
[ServiceFilter(typeof(AuthorizeActionFilter))]
public class StatisticsController : BaseController
{
    private readonly DataContext _dataContext;

    public StatisticsController(DataContext dataContext)
    {
        _dataContext = dataContext;
    }

[ProducesResponseType(typeof(StatisticsDto), 200)]
[HttpGet]
public async Task<IActionResult> Get([FromQuery] StatisticsFilter filter)
{
    var dto = new StatisticsDto();

    var now = DateTime.Now;
    DateTime startDate;
    DateTime endDate;

    switch (filter.GraphType)
    {
        case StatisticsGraphType.LastMonth:
            startDate = now.AddMonths(-1).Date;
            endDate = now.Date;
            break;
        case StatisticsGraphType.LastWeek:
            startDate = now.AddDays(-7).Date;
            endDate = now.Date;
            break;
        case StatisticsGraphType.LastDay:
            startDate = now.Date.AddDays(-1);
            endDate = now.Date;
            break;
        default:
            // Handle default or unknown graph type
            return BadRequest("Invalid graph type.");
    }

    dto.NumNewUsers = await _dataContext.Users
        .Where(u => u.CreationDate >= startDate && u.CreationDate < endDate)
        .CountAsync();

    dto.NumTodayOrders = await _dataContext.Orders
        .Where(o => o.OrderDate >= startDate && o.OrderDate < endDate)
        .CountAsync();

    dto.NumOrderTypePending = await _dataContext.Orders
        .Where(o => o.OrderStatus == OrderStatus.Pending && o.OrderDate >= startDate)
        .CountAsync();
    dto.NumOrderTypeAccepted = await _dataContext.Orders
        .Where(o => o.OrderStatus == OrderStatus.Accepted)
        .CountAsync();
    dto.NumOrderTypeShipped = await _dataContext.Orders
        .Where(o => o.OrderStatus == OrderStatus.Shipped)
        .CountAsync();
    dto.NumOrderTypeDelivered = await _dataContext.Orders
        .Where(o => o.OrderStatus == OrderStatus.Delivered)
        .CountAsync();
    dto.NumOrderTypeCanceled = await _dataContext.Orders
        .Where(o => o.OrderStatus == OrderStatus.Canceled)
        .CountAsync();
    dto.NumOrderTypeRejected = await _dataContext.Orders
        .Where(o => o.OrderStatus == OrderStatus.Rejected)
        .CountAsync();

    dto.OrdersGraph = filter.GraphType switch
    {
        StatisticsGraphType.LastMonth => Enumerable.Range(1, DateTime.DaysInMonth(startDate.Year, startDate.Month))
            .Select(day => _dataContext.Orders
                .Count(o => o.OrderDate >= startDate.AddDays(day - 1) && o.OrderDate < startDate.AddDays(day)))
            .ToList(),
        StatisticsGraphType.LastWeek => Enumerable.Range(0, 7)
            .Select(dayOffset => _dataContext.Orders
                .Count(o => o.OrderDate >= startDate.AddDays(dayOffset) &&
                            o.OrderDate < startDate.AddDays(dayOffset + 1)))
            .ToList(),
        StatisticsGraphType.LastDay => Enumerable.Range(0, 24)
            .Select(hour => _dataContext.Orders
                .Count(o => o.OrderDate >= startDate.AddHours(hour) && o.OrderDate < startDate.AddHours(hour + 1)))
            .ToList(),
        _ => new List<int>()
    };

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

    public List<int> OrdersGraph { get; set; }
}

public class StatisticsFilter
{
    public StatisticsGraphType GraphType { get; set; }
}
public enum StatisticsGraphType
{
    LastMonth,
    LastWeek,
    LastDay
}