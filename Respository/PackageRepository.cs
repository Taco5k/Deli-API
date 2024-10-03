using AutoMapper;
using Deli.DATA;
using Deli.Entities;
using Deli.Interface;
using Microsoft.CSharp.RuntimeBinder;
using Microsoft.EntityFrameworkCore;

namespace Deli.Repository
{

    public class PackageRepository : GenericRepository<Package , Guid> , IPackageRepository
    {
        public PackageRepository(DataContext context, IMapper mapper) : base(context, mapper)
        {
            
        }

        public async Task<(bool isValid, string? err)> IsPackageValidForOrderCreation(Guid packageId, string language, int quantity)
        {
            var package = await _dbContext.Packages
                .Where(e => e.Id == packageId)
                .Include(e => e.Items)
                .FirstOrDefaultAsync();
            if (package == null)
                return (false, ErrorResponseException.GenerateLocalizedResponse($"Package {packageId} not found", $"الحزمة {packageId} غير موجودة", language));
            
            if (!package.IsActive)
                return (false
                    , ErrorResponseException.GenerateLocalizedResponse($"Package {package.Name} is not active", $"الحزمة {package.Name} غير نشطة", language));

            foreach (var item in package.Items)
            {
                if(!item.IsActive) continue;
                if (item.AvailableQuantity < quantity)
                    return (false,
                        ErrorResponseException.GenerateLocalizedResponse(
                            $"The quantity for '{package.Name}' is not available ",
                            $"الكمية غير متوفرة ل{package.ArName}", language));
                    
            }
            
            throw new NotImplementedException();
        }
    }
}
