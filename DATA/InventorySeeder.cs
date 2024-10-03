using Deli.Entities;

namespace Deli.DATA;

public class InventorySeeder
{
    private readonly DataContext _context;

    public InventorySeeder(DataContext context)
    {
        _context = context;
    }
    public void SeedDamagedGoodsInventory(bool ignoreExistingRecords = false)
    {
        if (!ignoreExistingRecords)
            if (_context.Inventorys.Any(i => i.Name=="Damaged Goods"||i.ArName=="مخزن التلفيات"))
                return;

        var inventory = new Inventory
        {
            Name = "Damaged Goods",
            ArName = "مخزن التلفيات",
            Id = new Guid("E6FEB870-641A-442F-8AC1-B9330290CE3D")
        };
        _context.Inventorys.Add(inventory);
        _context.SaveChanges();
    }
    
    
}