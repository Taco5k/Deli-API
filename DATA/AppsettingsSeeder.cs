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
   
    public async Task SeedAppsettings(bool ignoreExistingRecords = false)
    {
        if (!ignoreExistingRecords)
            if (await _dbContext.Appsettingss.AnyAsync())
                return;

        var appsettings = new Appsettings();
        await _dbContext.Appsettingss.AddAsync(appsettings);
        await _dbContext.SaveChangesAsync();
    }
}