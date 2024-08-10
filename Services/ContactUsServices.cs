
using AutoMapper;
using Deli.Repository;
using Deli.Services;
using Deli.DATA.DTOs;
using Deli.Entities;
using Deli.Interface;

namespace Deli.Services;


public interface IContactUsServices
{
Task<(Questions? questions, string? error)> Create(QuestionsForm questionsForm, string language);
Task<(List<QuestionsDto> questionss, int? totalCount, string? error)> GetAll(QuestionsFilter filter, string language);
Task<(Questions? questions, string? error)> Update(Guid id , QuestionsUpdate questionsUpdate, string language);
Task<(Questions? questions, string? error)> Delete(Guid id, string language);
Task<(QuestionsDto? questions, string? error)> GetById(Guid id, string language);
}

public class ContactUsServices : IContactUsServices
{
private readonly IMapper _mapper;
private readonly IRepositoryWrapper _repositoryWrapper;

public ContactUsServices(
    IMapper mapper ,
    IRepositoryWrapper repositoryWrapper
    )
{
    _mapper = mapper;
    _repositoryWrapper = repositoryWrapper;
}
   
   
public async Task<(Questions? questions, string? error)> Create(QuestionsForm questionsForm , string language)
{
    var questions = _mapper.Map<Questions>(questionsForm);
    var result = await _repositoryWrapper.Questions.Add(questions);
    if (result == null) return (null, ErrorResponseException.GenerateLocalizedResponse
        ("Failed to create question","فشل في انشاء السؤال",language));
    return (result, null);
      
}

public async Task<(List<QuestionsDto> questionss, int? totalCount, string? error)> GetAll(QuestionsFilter filter, string language)
    {
        var (result,totalCount) = await _repositoryWrapper.Questions.GetAll<QuestionsDto>(
            
            filter.PageNumber,filter.PageSize);
        foreach (var question in result)
        {
            var originalQuestion = await _repositoryWrapper.Questions.GetById(question.Id);
            question.Question=ErrorResponseException.GenerateLocalizedResponse(originalQuestion.Question,originalQuestion.ArQuestion,language);
            question.Answer=ErrorResponseException.GenerateLocalizedResponse(originalQuestion.Answer,originalQuestion.ArAnswer,language);
        }
        return (result, totalCount, null);
    }

public async Task<(Questions? questions, string? error)> Update(Guid id ,QuestionsUpdate questionsUpdate,string language)
    {
        var questions = await _repositoryWrapper.Questions.GetById(id);
        if (questions == null) return (null, ErrorResponseException.GenerateLocalizedResponse
            ("Question not found","السؤال غير موجود",language));
        _mapper.Map(questionsUpdate, questions);
        var result = await _repositoryWrapper.Questions.Update(questions);
        if (result == null) return (null, ErrorResponseException.GenerateLocalizedResponse
            ("Failed to update question","فشل في تحديث السؤال",language));
        return (result, null);
        
      
    }

public async Task<(Questions? questions, string? error)> Delete(Guid id,string language)
    {
        var questions = await _repositoryWrapper.Questions.GetById(id);
        if (questions == null) return (null, ErrorResponseException.GenerateLocalizedResponse
            ("Question not found","السؤال غير موجود",language));
        var result = await _repositoryWrapper.Questions.SoftDelete(id);
        if (result == null) return (null, ErrorResponseException.GenerateLocalizedResponse
            ("Failed to delete question","فشل في حذف السؤال",language));
        return (result, null);
        
   
    }
public async Task<(QuestionsDto? questions, string? error)> GetById(Guid id,string lang)
    {
        var questions = await _repositoryWrapper.Questions.GetById(id);
        if (questions == null) return (null, ErrorResponseException.GenerateLocalizedResponse
            ("Question not found","السؤال غير موجود",lang));
        var result = _mapper.Map<QuestionsDto>(questions);
        result.Question=ErrorResponseException.GenerateLocalizedResponse(questions.Question,questions.ArQuestion,lang);
        result.Answer=ErrorResponseException.GenerateLocalizedResponse(questions.Answer,questions.ArAnswer,lang);
        return (result, null);
    }

}
