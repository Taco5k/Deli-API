using Deli.DATA;
using Deli.Entities;
using Deli.Helpers;
using Microsoft.AspNetCore.Authorization;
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
[Authorize]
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
        .Where(u => u.CreationDate >= now.AddMonths(-1) && u.UserType == UserType.USER &&u.OTPrequired==false &&u.Deleted==false)
        .CountAsync();

    dto.NumTodayOrders = await _dataContext.Orders
        .Where( o=>(filter.InventoryId==null|| filter.InventoryId==o.InventoryId)&&
            o.CreationDate >= startDate && o.CreationDate < endDate &&o.Deleted==false)
        .CountAsync();

    dto.NumOrderTypePending = await _dataContext.Orders
        .Where(o => (filter.InventoryId==null|| filter.InventoryId==o.InventoryId)&&
            o.OrderStatus == OrderStatus.Pending&&o.Deleted==false)
        .CountAsync();
    dto.NumOrderTypeAccepted = await _dataContext.Orders
        .Where(o => (filter.InventoryId==null|| filter.InventoryId==o.InventoryId)&&
            o.OrderStatus == OrderStatus.Accepted&&o.Deleted==false)
        .CountAsync();
    dto.NumOrderTypePickedUp = await _dataContext.Orders.Where(o =>(filter.InventoryId==null|| filter.InventoryId==o.InventoryId)&&
            o.OrderStatus == OrderStatus.PickedUp&&o.Deleted==false)
        .CountAsync();
    dto.NumOrderTypeDelivering = await _dataContext.Orders.Where(o => (filter.InventoryId==null|| filter.InventoryId==o.InventoryId)&&
            o.OrderStatus == OrderStatus.Delivering&&o.Deleted==false)
        .CountAsync();
    dto.NumOrderTypeDelivered = await _dataContext.Orders
        .Where(o =>(filter.InventoryId==null|| filter.InventoryId==o.InventoryId)&&
            o.OrderStatus == OrderStatus.Delivered&&o.Deleted==false)
        .CountAsync();
    dto.NumOrderTypeCanceled = await _dataContext.Orders
        .Where(o =>(filter.InventoryId==null|| filter.InventoryId==o.InventoryId)&&
            o.OrderStatus == OrderStatus.Canceled&&o.Deleted==false)
        .CountAsync();
    dto.NumOrderTypeRejected = await _dataContext.Orders
        .Where(o =>(filter.InventoryId==null|| filter.InventoryId==o.InventoryId)&&
            o.OrderStatus == OrderStatus.Rejected&&o.Deleted==false)
        .CountAsync();
    dto.NumOfInventories = await _dataContext.Inventorys
        .Where(i => i.Deleted == false)
        .CountAsync();
    dto.NumOfVehicles = await _dataContext.Vehicles.Where(v => v.Deleted == false).CountAsync();
    dto.NumOfOrderDelegators = await _dataContext.Users
        .Where(u => u.UserType == UserType.DELIVERY && u.Deleted == false)
        .CountAsync();
    dto.NumOfTransferDelegators = await _dataContext.DeliveryGuys
        .Where(d => d.Deleted == false)
        .CountAsync();
    dto.NumOfItems = await _dataContext.Items
        .Where(i => i.Deleted == false)
        .CountAsync();
    dto.NumOfActiveItems = await _dataContext.Items
        .Where(i => i.Deleted == false && i.IsActive)
        .CountAsync();
    dto.NumOfCategories = await _dataContext.Categorys
        .Where(c => c.Deleted == false)
        .CountAsync();
    
    

    dto.OrdersGraph = filter.GraphType switch
    {
        StatisticsGraphType.LastMonth => Enumerable.Range(1, DateTime.DaysInMonth(startDate.Year, startDate.Month))
            .Select(day => _dataContext.Orders
                .Count(o => o.CreationDate >= startDate.AddDays(day - 1) && o.CreationDate < startDate.AddDays(day)))
            .ToList(),
        StatisticsGraphType.LastWeek => Enumerable.Range(0, 7)
            .Select(dayOffset => _dataContext.Orders
                .Count(o => o.CreationDate >= startDate.AddDays(dayOffset) &&
                            o.CreationDate < startDate.AddDays(dayOffset + 1)))
            .ToList(),
        StatisticsGraphType.LastDay => Enumerable.Range(0, 24)
            .Select(hour => _dataContext.Orders
                .Count(o => o.CreationDate >= startDate.AddHours(hour) && o.CreationDate < startDate.AddHours(hour + 1)))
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
    public int NumOrderTypePickedUp { get; set; }
    public int NumOrderTypeDelivering{ get; set; }
    public int NumOrderTypeDelivered { get; set; }
    public int NumOrderTypeCanceled { get; set; }
    public int NumOrderTypeRejected { get; set; }
    public int NumOfInventories { get; set; }
    public int NumOfVehicles { get; set; }
    public int NumOfOrderDelegators { get; set; }
    public int NumOfTransferDelegators { get; set; }
    public int NumOfItems { get; set; }
    public int NumOfActiveItems { get; set; }
    public int NumOfCategories { get; set; }


    public List<int> OrdersGraph { get; set; }
}

public class StatisticsFilter
{
    public StatisticsGraphType? GraphType { get; set; }
    public Guid? InventoryId { get; set; }
    
    
}
public enum StatisticsGraphType
{
    LastMonth,
    LastWeek,
    LastDay
}