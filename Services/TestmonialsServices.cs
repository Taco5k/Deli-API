
using AutoMapper;
using Deli.Repository;
using Deli.Services;
using Deli.DATA.DTOs;
using Deli.Entities;
using Deli.Interface;

namespace Deli.Services;


public interface ITestmonialsServices
{
Task<(Testmonials? testmonials, string? error)> Create(TestmonialsForm testmonialsForm ,string lang);
Task<(List<TestmonialsDto> testmonialss, int? totalCount, string? error)> GetAll(TestmonialsFilter filter, string lang);
Task<(Testmonials? testmonials, string? error)> Update(Guid id , TestmonialsUpdate testmonialsUpdate,string lang);
Task<(Testmonials? testmonials, string? error)> Delete(Guid id,string lang);
Task<(TestmonialsDto? testmonials, string? error)> GetById(Guid id,string lang);
}

public class TestmonialsServices : ITestmonialsServices
{
private readonly IMapper _mapper;
private readonly IRepositoryWrapper _repositoryWrapper;

public TestmonialsServices(
    IMapper mapper ,
    IRepositoryWrapper repositoryWrapper
    )
{
    _mapper = mapper;
    _repositoryWrapper = repositoryWrapper;
}
   
   
public async Task<(Testmonials? testmonials, string? error)> Create(TestmonialsForm testmonialsForm,string language)
{
   if(testmonialsForm.Rating < 0 || testmonialsForm.Rating > 5) return (null, ErrorResponseException.GenerateLocalizedResponse
       ("Rating must be between 0 and 5","التقييم يجب ان يكون بين 0 و 5",language));
    var testmonials = _mapper.Map<Testmonials>(testmonialsForm);
    var result = await _repositoryWrapper.Testmonials.Add(testmonials);
    if (result == null) return (null, ErrorResponseException.GenerateLocalizedResponse
        ("Failed to create testmonial","فشل في انشاء التوصية",language));
    return (result, null);
   
      
}

public async Task<(List<TestmonialsDto> testmonialss, int? totalCount, string? error)> GetAll(TestmonialsFilter filter, string language)
    {
        var (result,totalCount) = await _repositoryWrapper.Testmonials.GetAll<TestmonialsDto>(t=>
            filter.Rating == null || t.Rating>= filter.Rating
            
            ,filter.PageNumber,filter.PageSize);
        foreach (var testmonial in result)
        {
            var originalTestmonial = await _repositoryWrapper.Testmonials.GetById(testmonial.Id);
            testmonial.Name=ErrorResponseException.GenerateLocalizedResponse(originalTestmonial.Name,originalTestmonial.ArName,language);
            testmonial.Position=ErrorResponseException.GenerateLocalizedResponse(originalTestmonial.Position,originalTestmonial.ArPosition,language);
            testmonial.Comment=ErrorResponseException.GenerateLocalizedResponse(originalTestmonial.Comment,originalTestmonial.ArComment,language);
            
        }
        return (result, totalCount, null);
    }
public async Task<(TestmonialsDto? testmonials, string? error)> GetById(Guid id,string lang)
    {
        var testmonial = await _repositoryWrapper.Testmonials.GetById(id);
        if (testmonial == null) return (null, ErrorResponseException.GenerateLocalizedResponse
            ("Testmonial not found","التوصية غير موجودة",lang));
        var result = _mapper.Map<TestmonialsDto>(testmonial);
        result.Name=ErrorResponseException.GenerateLocalizedResponse(testmonial.Name,testmonial.ArName,lang);
        result.Position=ErrorResponseException.GenerateLocalizedResponse(testmonial.Position,testmonial.ArPosition,lang);
        result.Comment=ErrorResponseException.GenerateLocalizedResponse(testmonial.Comment,testmonial.ArComment,lang);
        
        return (result, null);
    }

public async Task<(Testmonials? testmonials, string? error)> Update(Guid id ,TestmonialsUpdate testmonialsUpdate,string lang)
    {
        if(testmonialsUpdate.Rating < 0 || testmonialsUpdate.Rating > 5) return (null, ErrorResponseException.GenerateLocalizedResponse
            ("Rating must be between 0 and 5","التقييم يجب ان يكون بين 0 و 5",lang));
        var testmonial = await _repositoryWrapper.Testmonials.GetById(id);
        if (testmonial == null) return (null, ErrorResponseException.GenerateLocalizedResponse
            ("Testmonial not found","التوصية غير موجودة",lang));
        _mapper.Map(testmonialsUpdate, testmonial);
        var result = await _repositoryWrapper.Testmonials.Update(testmonial);
        if (result == null) return (null, ErrorResponseException.GenerateLocalizedResponse
            ("Failed to update testmonial","فشل في تحديث التوصية",lang));
        return (result, null);
      
    }

public async Task<(Testmonials? testmonials, string? error)> Delete(Guid id,string lang)
    {
        var testmonial = await _repositoryWrapper.Testmonials.GetById(id);
        if (testmonial == null) return (null, ErrorResponseException.GenerateLocalizedResponse
            ("Testmonial not found","التوصية غير موجودة",lang));
        var result = await _repositoryWrapper.Testmonials.SoftDelete(id);
        if (result == null) return (null, ErrorResponseException.GenerateLocalizedResponse
            ("Failed to delete testmonial","فشل في حذف التوصية",lang));
        return (result, null);
    }
    

}
