using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Newtonsoft.Json;

namespace Deli.DATA.DTOs;

public class CashierOrderForm
{
    [JsonIgnore]
    [BindNever]
    public Guid CashierId { get; set; }
    
    [JsonIgnore]
    [BindNever]
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    
    [Required]
    public string? FirstName { get; set; }
    [Required]
    public string? LastName { get; set; }

    [MinLength(1)]
    public List<Guid> ItemsIds { get; set; }

    public string? Note { get; set; }
    public string? Phone { get; set; }
}