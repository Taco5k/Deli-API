using Deli.Entities;

namespace Deli.Interface
{
    public interface IPackageRepository : IGenericRepository<Package , Guid>
    {
        Task<(bool isValid, string? err)> IsPackageValidForOrderCreation(Guid packageId, string language, int quantity);
    }
}
