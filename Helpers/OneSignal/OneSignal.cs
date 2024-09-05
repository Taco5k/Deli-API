using Deli.Entities;
using RestSharp;

namespace Deli.Helpers.OneSignal;

public class OneSignal
{
    public static bool SendNoitications(Notification notification, string [] to ,bool SendToDashBoard=true)
    {
        var configuration = ConfigurationProvider.Configuration;

        var client = new RestClient(configuration["onesginel:Url"]!);
        var request = new RestRequest(configuration["onesginel:Url"], Method.POST);
        if (SendToDashBoard != true)
        {

            request.AddHeader("Authorization", configuration["onesginel:Authorization"]!);
        }
        else
        {
            request.AddHeader("Authorization", configuration["onesignalDashboard:Authorization"]!);
        }
        request.AddHeader("Content-Type", "application/json");

        request.AddHeader("Cookie", "__cfduid=d8a2aa2f8395ad68b8fd27b63127834571600976869");
        try
        {   
            
                var  body = new
                {
                    app_id = SendToDashBoard ? configuration["onesignalDashboard:app_id"] : configuration["onesginel:app_id"],
                    headings = new { en = notification.Title, ar = notification.Title },
                    contents = new { en = notification.Description, ar = notification.Description },
                    include_external_user_ids = to
                };
            
            

            request.AddJsonBody(body);
            client.Execute(request);


            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
}