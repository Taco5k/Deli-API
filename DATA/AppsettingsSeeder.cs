using Deli.Entities;
using Microsoft.EntityFrameworkCore;

namespace Deli.DATA;

public class AppsettingsSeeder
{
    private readonly DataContext _dbContext;

    public AppsettingsSeeder(DataContext dbContext)
    {
        _dbContext = dbContext;
    }
   
    public void SeedAppsettings(bool ignoreExistingRecords = false)
    {
        if (!ignoreExistingRecords)
            if ( _dbContext.Appsettingss.Any())
                return;

        var appsettings = new Appsettings();
         _dbContext.Appsettingss.Add(appsettings);
         _dbContext.SaveChanges();
    }
}