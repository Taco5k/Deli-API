
using AutoMapper;
using Deli.Repository;
using Deli.Services;
using Deli.DATA.DTOs;
using Deli.Entities;
using Deli.Interface;

namespace Deli.Services;


public interface ICouponServices
{
Task<(CouponDto? coupon, string? error)> Create(CouponForm couponForm,string language);
Task<(List<CouponDto> coupons, int? totalCount, string? error)> GetAll(CouponFilter filter,string language);
Task<(CouponDto? coupon, string? error)> GetById(Guid Id, string language);
Task<(CouponDto? coupon, string? error)> ActivateOrDeActivate (Guid Id, string language);
Task<(CouponDto? coupon, string? error)> Update(Guid id , CouponUpdate couponUpdate,string language);
Task<(CouponDto? coupon, string? error)> Delete(Guid id,string language);
Task<(CouponDto? coupon, string? error)> AddUsersToSpecialCoupon(Guid couponId, List<Guid>usersIds,string language);
Task<(CouponDto? coupon, string? error)> RemoveUsersFromSpecialCoupon(Guid couponId, List<Guid>usersIds,string language);

}

public class CouponServices : ICouponServices
{
    private readonly IMapper _mapper;
    private readonly IRepositoryWrapper _repositoryWrapper;

    public CouponServices(
        IMapper mapper,
        IRepositoryWrapper repositoryWrapper
    )
    {
        _mapper = mapper;
        _repositoryWrapper = repositoryWrapper;
    }


    public async Task<(CouponDto? coupon, string? error)> Create(CouponForm couponForm,string language)
    {
        var coupon = _mapper.Map<Coupon>(couponForm);
        if(await _repositoryWrapper.Coupon.Get(c=>c.Code==coupon.Code)!=null)
        {
            return (null, ErrorResponseException.GenerateLocalizedResponse("Coupon with this code already exists","يوجد كوبون بهذا الكود بالفعل",language));
        }
        if(coupon.ExpiryDate<DateTime.Now)
        {
            return (null, ErrorResponseException.GenerateLocalizedResponse("Expiry date should be in the future","يجب ان يكون تاريخ الانتهاء في المستقبل",language));
        }
        if(coupon.Discount<=0)
        {
            return (null, ErrorResponseException.GenerateLocalizedResponse("Discount should be greater than 0","يجب ان يكون الخصم اكبر من 0",language));
        }
        if(coupon.UsageLimit<=0)
        {
            return (null, ErrorResponseException.GenerateLocalizedResponse("Usage limit should be greater than 0","يجب ان يكون حد الاستخدام اكبر من 0",language));
        }
        var result = await _repositoryWrapper.Coupon.Add(coupon);
        if (result == null)
        {
            return (null, ErrorResponseException.GenerateLocalizedResponse("Failed to create coupon","فشل في انشاء الكوبون",language));
        }
        return (_mapper.Map<CouponDto>(result), null);

    }

    public async Task<(List<CouponDto> coupons, int? totalCount, string? error)> GetAll(CouponFilter filter, string language)
    {   var now = DateTime.Now;
        var (coupons,totalCount) = await _repositoryWrapper.Coupon.GetAll(c=>
                                  ( filter.Code==null||c.Code.Contains(filter.Code))&&
                                  (filter.Discount==null||c.Discount>=filter.Discount)&&
                                  (filter.IsAvailableForAllUsers==null||c.IsAvailableForAllUsers==filter.IsAvailableForAllUsers)&&
                                  (filter.IsActive==null||(c.ExpiryDate>now && c.UsageLimit>c.UsageCount&&c.IsActive)==filter.IsActive)
                                      ,filter.PageNumber,filter.PageSize);
        if (coupons == null)
        {
            return (null, null, ErrorResponseException.GenerateLocalizedResponse("Failed to get coupons","فشل في جلب الكوبونات",language));
        }
        return (_mapper.Map<List<CouponDto>>(coupons), totalCount, null);
    }
 

    public async Task<(CouponDto? coupon, string? error)> Update(Guid id, CouponUpdate couponUpdate,string language)
    {
        var coupon = await _repositoryWrapper.Coupon.Get(c => c.Id == id);
        if (coupon == null)
        {
            return (null, ErrorResponseException.GenerateLocalizedResponse("Coupon not found","الكوبون غير موجود",language));
        }
        if(couponUpdate.ExpiryDate!=null && couponUpdate.ExpiryDate<DateTime.Now)
        {
            return (null, ErrorResponseException.GenerateLocalizedResponse("Expiry date should be in the future","يجب ان يكون تاريخ الانتهاء في المستقبل",language));
        }
        if(couponUpdate.Discount!=null && couponUpdate.Discount<=0)
        {
            return (null, ErrorResponseException.GenerateLocalizedResponse("Discount should be greater than 0","يجب ان يكون الخصم اكبر من 0",language));
        }
        if(couponUpdate.UsageLimit!=null && couponUpdate.UsageLimit<=0)
        {
            return (null, ErrorResponseException.GenerateLocalizedResponse("Usage limit should be greater than 0","يجب ان يكون حد الاستخدام اكبر من 0",language));
        }
        _mapper.Map(couponUpdate, coupon);
        var result = await _repositoryWrapper.Coupon.Update(coupon);
        if (result == null)
        {
            return (null, ErrorResponseException.GenerateLocalizedResponse("Failed to update coupon","فشل في تحديث الكوبون",language));
        }
        return (_mapper.Map<CouponDto>(result), null);
    }
    public async Task<(CouponDto? coupon, string? error)> GetById(Guid id, string language)
    {
        var coupon = await _repositoryWrapper.Coupon.Get(c => c.Id == id);
        if (coupon == null)
        {
            return (null, ErrorResponseException.GenerateLocalizedResponse("Coupon not found","الكوبون غير موجود",language));
        }
        return (_mapper.Map<CouponDto>(coupon), null);
    }
    
    public async Task<(CouponDto? coupon, string? error)> ActivateOrDeActivate(Guid Id, string language)
    {
        var coupon = await _repositoryWrapper.Coupon.Get(c => c.Id == Id);
        if (coupon == null)
        {
            return (null, ErrorResponseException.GenerateLocalizedResponse("Coupon not found","الكوبون غير موجود",language));
        }
        if(coupon.IsActive)
        {
            coupon.IsActive = false;
        }
        else
        {
            coupon.IsActive = true;
        }
        var result = await _repositoryWrapper.Coupon.Update(coupon);
        if (result == null)
        {
            return (null, ErrorResponseException.GenerateLocalizedResponse("Failed to update coupon","فشل في تحديث الكوبون",language));
        }
        return (_mapper.Map<CouponDto>(result), null);
    }
    
   

    public async Task<(CouponDto? coupon, string? error)> Delete(Guid id,string language)
    {
        var coupon = await _repositoryWrapper.Coupon.Get(c => c.Id == id);
        if (coupon == null)
        {
            return (null, ErrorResponseException.GenerateLocalizedResponse("Coupon not found","الكوبون غير موجود",language));
        }
        var result = await _repositoryWrapper.Coupon.SoftDelete(id);
        if (result == null)
        {
            return (null, ErrorResponseException.GenerateLocalizedResponse("Failed to delete coupon","فشل في حذف الكوبون",language));
        }
        return (_mapper.Map<CouponDto>(result), null);

    }
    public async Task<(CouponDto? coupon, string? error)> AddUsersToSpecialCoupon(Guid couponId, List<Guid>usersIds,string language)
    {
        var coupon = await _repositoryWrapper.Coupon.Get(c => c.Id == couponId);
        if (coupon == null)
        {
            return (null, ErrorResponseException.GenerateLocalizedResponse("Coupon not found","الكوبون غير موجود",language));
        }
        if(coupon.IsAvailableForAllUsers)
        {
            return (null, ErrorResponseException.GenerateLocalizedResponse("This coupon is already available for all users","هذا الكوبون  متاح لجميع المستخدمين",language));
        }
        foreach (var userId in usersIds)
        {
            if(coupon.UserIds.Contains(userId))
            {
                return (null, ErrorResponseException.GenerateLocalizedResponse("User already added to the coupon","المستخدم مضاف بالفعل الى الكوبون",language));
            }
            coupon.UserIds.Add(userId);
        }
        var result = await _repositoryWrapper.Coupon.Update(coupon);
        if (result == null)
        {
            return (null, ErrorResponseException.GenerateLocalizedResponse("Failed to add users to the coupon","فشل في اضافة المستخدمين الى الكوبون",language));
        }
        return (_mapper.Map<CouponDto>(result), null);
    }
    public async Task<(CouponDto? coupon, string? error)> RemoveUsersFromSpecialCoupon(Guid couponId, List<Guid>usersIds,string language)
    {
        var coupon = await _repositoryWrapper.Coupon.Get(c => c.Id == couponId);
        if (coupon == null)
        {
            return (null, ErrorResponseException.GenerateLocalizedResponse("Coupon not found","الكوبون غير موجود",language));
        }
        if(coupon.IsAvailableForAllUsers)
        {
            return (null, ErrorResponseException.GenerateLocalizedResponse("This coupon is available for all users","هذا الكوبون متاح لجميع المستخدمين",language));
        }
        foreach (var userId in usersIds)
        {
            if(!coupon.UserIds.Contains(userId))
            {
                return (null, ErrorResponseException.GenerateLocalizedResponse("User not found in the coupon","المستخدم غير موجود في الكوبون",language));
            }
            coupon.UserIds.Remove(userId);
        }
        var result = await _repositoryWrapper.Coupon.Update(coupon);
        if (result == null)
        {
            return (null, ErrorResponseException.GenerateLocalizedResponse("Failed to remove users from the coupon","فشل في حذف المستخدمين من الكوبون",language));
        }
        return (_mapper.Map<CouponDto>(result), null);
    }
    
}