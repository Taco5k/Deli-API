
using AutoMapper;
using Deli.Repository;
using Deli.Services;
using Deli.DATA.DTOs;
using Deli.Entities;
using Deli.Helpers.OneSignal;
using Deli.Interface;

namespace Deli.Services;


public interface INotificationServices
{
Task<(Notification? notification, string? error)> Create(NotificationForm notificationForm );
Task<(Notification? notification, string? error)> SendNotifcationForAspecficUser(NotificationForm notificationForm,Guid? userId);

Task<(List<NotificationDto> notifications, int? totalCount, string? error)> GetAll(NotificationFilter filter);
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


    public async Task<(Notification? notification, string? error)> Create(NotificationForm notificationForm)
    {
        var notification = _mapper.Map<Notification>(notificationForm);
        notification.NotifyFor = "All";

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
        OneSignal.SendNoitications(oneSignalNotification, ["All"], true);
        return (result, null);

    }


    public async Task<(List<NotificationDto> notifications, int? totalCount, string? error)> GetAll(
        NotificationFilter filter)
    {
        var notifications = await _repositoryWrapper.Notification.GetAll<NotificationDto>(n =>
                (n.NotifyFor == "All") || (n.UserId == filter.UserId)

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
        OneSignal.SendNoitications(oneSignalNotification, [userId.ToString()]);
        return (result, null);


    }
}
