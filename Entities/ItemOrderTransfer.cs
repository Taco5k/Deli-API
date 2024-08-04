using System.ComponentModel.DataAnnotations;
using Deli.Entities;

namespace Deli.DATA.DTOs;

public class ItemOrderTransfer : BaseEntity<Guid>
{
    
    [Required] public Guid ItemId { get; set; }
    [Required] public int Quantity { get; set; }
}