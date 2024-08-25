using Deli.DATA.User;
using Newtonsoft.Json.Linq;

public class GoogleTokenInfo
{
    private static readonly HttpClient client = new HttpClient();

    public  async Task<(GoogleUserInfo,string? error)> GetUserInfoAsync(string accessToken)
    {
        if (string.IsNullOrEmpty(accessToken))
        {
            throw new ArgumentException("Access token is null or empty");
        }

        // Google's user info endpoint
        string userInfoUrl = "https://www.googleapis.com/oauth2/v3/userinfo";

        try
        {
            // Set the authorization header with the access token
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

            // Send a GET request to the userinfo endpoint
            HttpResponseMessage response = await client.GetAsync(userInfoUrl);

            if (response.IsSuccessStatusCode)
            {
                // Parse the response content to get user info
                string content = await response.Content.ReadAsStringAsync();
                JObject userInfo = JObject.Parse(content);

                string email = userInfo["email"]?.ToString();
                string fullName = userInfo["name"]?.ToString();
                string pictureUrl = userInfo["picture"]?.ToString();
                GoogleUserInfo googleUserInfo = new GoogleUserInfo
                {
                    Email = email,
                    FullName = fullName,
                  //  PictureUrl = pictureUrl
                };
                return (googleUserInfo, null);

            }
            else
            {
                return (null, $"An error occurred while retrieving user information: {response.ReasonPhrase}");
            }
        }
        catch (Exception ex)
        {
            return (null, $"An error occurred while retrieving user information: {ex.Message}");
        }

        return (null, "An error occurred while retrieving user information");
    }
}