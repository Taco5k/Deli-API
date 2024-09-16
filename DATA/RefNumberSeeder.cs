using Deli.Entities;

namespace Deli.DATA;

public class RefNumberSeeder
{
    private readonly DataContext _context;

    public RefNumberSeeder(DataContext context)
    {
        _context = context;
    }

    public void AddRefNumber()
    {
        var refNumber = _context.RefNumbers.FirstOrDefault();
        if (refNumber == null)
        {
            _context.RefNumbers.Add(new SequentialNumbers());
            _context.SaveChanges();
        }
    }
}