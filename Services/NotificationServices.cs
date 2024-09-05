
using AutoMapper;
using Deli.Repository;
using Deli.Services;
using Deli.DATA.DTOs;
using Deli.DATA.DTOs.User;
using Deli.Entities;
using Deli.Helpers.OneSignal;
using Deli.Interface;

namespace Deli.Services;


public interface INotificationServices
{
Task<(Notification? notification, string? error)> Create(NotificationForm notificationForm, UserType NotifyFor);
Task<(Notification? notification, string? error)> SendNotifcationForAspecficUser(NotificationForm notificationForm,Guid? userId);

Task<(List<NotificationDto> notifications, int? totalCount, string? error)> GetAll(NotificationFilter filter,Guid userId);
Task<(List<EmailDto>? emails, int? totalCount, string? error)> GetAllSentEmails(EmailFilter filter);
}

public class NotificationServices : INotificationServices
{
    private readonly IMapper _mapper;
    private readonly IRepositoryWrapper _repositoryWrapper;

    public NotificationServices(
        IMapper mapper,
        IRepositoryWrapper repositoryWrapper
    )
    {
        _mapper = mapper;
        _repositoryWrapper = repositoryWrapper;
    }


    public async Task<(Notification? notification, string? error)> Create(NotificationForm notificationForm, UserType NotifyFor)
    {
        var notification = _mapper.Map<Notification>(notificationForm);
        notification.NotifyFor = NotifyFor.ToString();

        var result = await _repositoryWrapper.Notification.Add(notification);

        if (result == null)
        {
            return (null, "Failed to create notification");
        }

        var oneSignalNotification = new Notification
        {
            Title = notificationForm.Title,
            Description = notificationForm.Description,
        };
        var users = await _repositoryWrapper.User.GetAll(u=>u.UserType == NotifyFor);
        var userIds = users.data.Select(u => u.Id.ToString()).ToArray();
       
        OneSignal.SendNoitications(oneSignalNotification, userIds, NotifyFor == UserType.ADMIN? true : false);
        return (result, null);

    }
    
    
    public async Task<(List<NotificationDto> notifications, int? totalCount, string? error)> GetAll(
        NotificationFilter filter,Guid userId)
    {
        
        
        var notifications = await _repositoryWrapper.Notification.GetAll<NotificationDto>(n =>
          
                ((n.UserId == filter.UserId) 
                ||(n.UserIds.Contains(filter.UserId.ToString())))&&
                
                   (filter.UserType == null || n.NotifyFor == filter.UserType.ToString())
                                                          
            

            , filter.PageNumber, filter.PageSize);
        return (notifications.data, notifications.totalCount, null);
    }



    public async Task<(List<EmailDto>? emails, int? totalCount, string? error)> GetAllSentEmails(EmailFilter filter)
    {

        var emails = await _repositoryWrapper.Email.GetAll<EmailDto>(e =>
                (filter.SenderId == null || e.SenderId == filter.SenderId),

            filter.PageNumber, filter.PageSize);

        return (emails.data, emails.totalCount, null);

    }

    public async Task<(Notification? notification, string? error)> SendNotifcationForAspecficUser(
        NotificationForm notificationForm, Guid? userId)
    {
        var notification = _mapper.Map<Notification>(notificationForm);
        notification.UserId = userId;
        notification.NotifyFor = userId.ToString();
        var user = await _repositoryWrapper.User.Get(u=>u.Id == userId);
        if (user == null)
        {
            return (null, "User not found");
        }
        var NotifyFor = user.UserType;

        var result = await _repositoryWrapper.Notification.Add(notification);

        if (result == null)
        {
            return (null, "Failed to create notification");
        }

        var oneSignalNotification = new Notification
        {
            Title = notificationForm.Title,
            Description = notificationForm.Description,
        };
        OneSignal.SendNoitications(oneSignalNotification, [userId.ToString()], NotifyFor == UserType.ADMIN? true : false);
        return (result, null);


    }
}
