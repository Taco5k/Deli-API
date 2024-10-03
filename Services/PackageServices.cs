
using AutoMapper;
using Deli.Repository;
using Deli.Services;
using Deli.DATA.DTOs;
using Deli.Entities;
using Deli.Interface;
using Microsoft.EntityFrameworkCore;

namespace Deli.Services;


public interface IPackageServices
{
Task<(Package? package, string? error)> Create(PackageForm packageForm , string language );
Task<(List<PackageDto> packages, int? totalCount, string? error)> GetAll(PackageFilter filter, string language , Guid? userId);
//getbyid
Task<(PackageDto? package, string? error)> GetById(Guid id, string language, Guid? userId) ;
Task<(Package? package, string? error)> Update(Guid id , PackageUpdate packageUpdate, string language );
Task<(Package? package, string? error)> Delete(Guid id, string language );
Task<(Package? package, string? error)> DeActivate(Guid id, string language );
Task<(Package? package, string? error)> ReActivate(Guid id, string language,DateTime? startDate, DateTime? endDate);

}

public class PackageServices : IPackageServices
{
    private readonly IMapper _mapper;
    private readonly IRepositoryWrapper _repositoryWrapper;

    public PackageServices(IMapper mapper, IRepositoryWrapper repositoryWrapper)
    {
        _mapper = mapper;
        _repositoryWrapper = repositoryWrapper;
    }

    public async Task<(Package? package, string? error)> Create(PackageForm packageForm, string language)
    {
        var package = _mapper.Map<Package>(packageForm);
        package.Items = new List<Item>();

        foreach (var itemId in packageForm.ItemIds)
        {
            var item = await _repositoryWrapper.Item.GetById(itemId);
            if (item != null)
            {
                package.Items.Add(item);
            }
            else
            {
                return (null,
                    ErrorResponseException.GenerateLocalizedResponse("Item Not Found", "العنصر غير موجود", language));
            }
        }

        var createdPackage = await _repositoryWrapper.Package.Add(package);
        if (createdPackage == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Error in Creating the Package", "خطأ في اضافة الحزمة",
                    language));

        return (createdPackage, null);
    }

    public async Task<(List<PackageDto> packages, int? totalCount, string? error)> GetAll(PackageFilter filter,
        string language, Guid? userId)
    {
        var now = DateTime.Now;
       // filter.ShowActiveOnly = true; 
        var packages = await _repositoryWrapper.Package.GetAll<PackageDto>(src =>
                (filter.Name == null || src.Name.Contains(filter.Name)) &&
            filter.IsActive == null || 
            (filter.IsActive ==true && src.IsActive==true&&
             now >= src.StartDate && now <= src.EndDate && 
             !(src.Items.Any(item => item.AvailableQuantity <= 1)))
            ||(filter.IsActive==false && src.IsActive==false), // Adjusted condition to handle zero and negative quantities)
           
            filter.PageNumber, filter.PageSize);
        foreach (var package in packages.data)
        {       
            var Iswishlist = await _repositoryWrapper.Liked.Get(i => i.UserId == userId && i.PackagesIds.Contains(package.Id));
            if(userId==null) Iswishlist=null;
            else
            package.IsWishlist = Iswishlist != null;
            package.IsAddedToCart =
                await _repositoryWrapper.Cart.Get(c =>
                    c.UserId == userId && c.ItemOrders.Any(i => i.PackageId == package.Id)) != null;
            if (package.IsAddedToCart == true)
            {
                var cart = await _repositoryWrapper.Cart.Get(c => c.UserId == userId);

                var itemOrder = await _repositoryWrapper.ItemOrder.Get(i => i.CartId == cart.Id && i.PackageId == package.Id);
                package.QuantityAddedToCart = itemOrder.Quantity;
            }
           // package.DiscountPercentage=package.Price/package.Items.Sum(i=>i.Price)*100;
            var originalpackage = await _repositoryWrapper.Package.GetById(package.Id);

            package.Name =
                ErrorResponseException.GenerateLocalizedResponse(originalpackage.Name, originalpackage.ArName,
                    language);
            package.Description = ErrorResponseException.GenerateLocalizedResponse(originalpackage.Description,
                originalpackage.ArDescription, language);
            foreach (var itemdto in package.Items)
            {   
                if(itemdto==null) continue;
                var originalitem = await _repositoryWrapper.Item.GetById(itemdto.Id);
                if(originalitem==null) continue;
                
                itemdto.Name =
                    ErrorResponseException.GenerateLocalizedResponse(originalitem.Name, originalitem.ArName, language);
                itemdto.Description = ErrorResponseException.GenerateLocalizedResponse(originalitem.Description,
                    originalitem.ArDescription, language);
                itemdto.MainDetails = ErrorResponseException.GenerateLocalizedResponse(originalitem.MainDetails,
                    originalitem.ArMainDetails, language);

            }
            if(!(package.IsActive==true && now >= package.StartDate && now <= package.EndDate && 
             !(package.Items.Any(item => item.AvailableQuantity <= 1))))
                package.IsActive=false;



        }



        return (packages.data, packages.totalCount, null);  
    }

    public async Task<(PackageDto? package, string? error)> GetById(Guid id, string language, Guid? userId)
    {
        var now=DateTime.Now;
        var package = await _repositoryWrapper.Package.Get(i => i.Id == id, i => i.Include(x => x.Items));
        if (package == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Package Not Found", "الحزمة غير موجودة", language));
        
        var packageDto = _mapper.Map<PackageDto>(package);
        
  
        var Iswishlist = await _repositoryWrapper.Liked.Get(i => i.UserId == userId && i.PackagesIds.Contains(id));
        if(userId==null) Iswishlist=null;
        else
        packageDto.IsWishlist = Iswishlist != null;
        packageDto.IsAddedToCart =
            await _repositoryWrapper.Cart.Get(c =>
                c.UserId == userId && c.ItemOrders.Any(i => i.PackageId == packageDto.Id)) != null;
        if (packageDto.IsAddedToCart == true)
        {
            var cart = await _repositoryWrapper.Cart.Get(c => c.UserId == userId);

            var itemOrder = await _repositoryWrapper.ItemOrder.Get(i => i.CartId == cart.Id && i.PackageId == packageDto.Id);
            packageDto.QuantityAddedToCart = itemOrder.Quantity;
        }
       // packageDto.DiscountPercentage=packageDto.Price/packageDto.Items.Sum(i=>i.Price)*100;
        foreach (var itemdto in packageDto.Items)
        {
            var originalitem = await _repositoryWrapper.Item.GetById(itemdto.Id);
            itemdto.Name =
                ErrorResponseException.GenerateLocalizedResponse(originalitem.Name, originalitem.ArName, language);
            itemdto.Description =
                ErrorResponseException.GenerateLocalizedResponse(originalitem.Description, originalitem.ArDescription,
                    language);
            itemdto.MainDetails =
                ErrorResponseException.GenerateLocalizedResponse(originalitem.MainDetails, originalitem.ArMainDetails,
                    language);

        }

        packageDto.Name = ErrorResponseException.GenerateLocalizedResponse(package.Name, package.ArName, language);
        packageDto.Description =
            ErrorResponseException.GenerateLocalizedResponse(package.Description, package.ArDescription, language);
        
        if(!(package.IsActive==true && now >= package.StartDate && now <= package.EndDate && 
             !(package.Items.Any(item => item.AvailableQuantity <= 1))))
            package.IsActive=false;
        return (packageDto, null);
    }

    public async Task<(Package? package, string? error)> Update(Guid id, PackageUpdate packageUpdate, string language)
    {
        var package = await _repositoryWrapper.Package.GetById(id);
        if (package == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Package Not Found", "الحزمة غير موجودة", language));
        _mapper.Map(packageUpdate, package);
        var updatedPackage = await _repositoryWrapper.Package.Update(package);
        if (updatedPackage == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Error in Updating the Package", "خطأ في تحديث الحزمة",
                    language));
        return (updatedPackage, null);
    }

    public async Task<(Package? package, string? error)> Delete(Guid id, string language)
    {
        var package = await _repositoryWrapper.Package.GetById(id);
        if (package == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Package Not Found", "الحزمة غير موجودة", language));

        var deletedPackage = await _repositoryWrapper.Package.SoftDelete(id);
        if (deletedPackage == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Error in Deleting the Package", "خطأ في حذف الحزمة",
                    language));
        
        return (deletedPackage, null);
    }

    public async Task<(Package? package, string? error)> DeActivate(Guid id, string language)
    {
        var package = await _repositoryWrapper.Package.GetById(id);
        if (package == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Package Not Found", "الحزمة غير موجودة", language));
        package.IsActive = false;
        var updatedPackage = await _repositoryWrapper.Package.Update(package);
        if (updatedPackage == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Error in DeActivating the Package",
                    "خطأ في تعطيل الحزمة", language));
        return (updatedPackage, null);
    }

    public async Task<(Package? package, string? error)> ReActivate(Guid id, string language, DateTime? startDate, DateTime? endDate)
    {
        var package = await _repositoryWrapper.Package.Get(i => i.Id == id, i => i.Include(x => x.Items));
        foreach (var item in package.Items)
        {
            if(item.AvailableQuantity<1) return (null,ErrorResponseException.GenerateLocalizedResponse("Quantity of one of the items is not available", "الكمية غير متوفرة لاحدى العناصر", language));
        }
        if (package == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Package Not Found", "الحزمة غير موجودة", language));
        package.IsActive = true;
        package.StartDate = startDate ?? package.StartDate;
        package.EndDate = endDate ?? package.EndDate;
        var updatedPackage = await _repositoryWrapper.Package.Update(package);
        if (updatedPackage == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Error in ReActivating the Package",
                    "خطأ في تفعيل الحزمة", language));
        return (updatedPackage, null);
    }


}
