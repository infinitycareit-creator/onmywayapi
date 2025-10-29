using Google.Apis.Auth.OAuth2;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

 
    public class FcmService
    {
        private readonly string _projectId;
        private readonly string _serviceAccountFile;

        public FcmService(string projectId, string serviceAccountFile)
        {
            _projectId = projectId;
            _serviceAccountFile = serviceAccountFile;
        }

    public async Task<string> SendPushAsync(string deviceToken, string title, string body, Dictionary<string, string> data = null)
    {
        var serviceAccountPath = System.Web.Hosting.HostingEnvironment.MapPath("~/App_Data/service-account.json");

        if (string.IsNullOrEmpty(serviceAccountPath) || !File.Exists(serviceAccountPath))
            throw new FileNotFoundException("Firebase service account JSON not found", serviceAccountPath);

        // Create Firebase credentials and get an access token
        var credential = GoogleCredential
            .FromFile(serviceAccountPath)
            .CreateScoped("https://www.googleapis.com/auth/firebase.messaging");

        var accessToken = await credential.UnderlyingCredential.GetAccessTokenForRequestAsync();

        // ✅ Correct JSON structure (only ONE "message" object)
        var message = new
        {
            message = new
            {
                token = deviceToken,
                notification = new
                {
                    title = title,
                    body = body
                },
                android = new
                {
                    priority = "high",
                    notification = new
                    {
                        sound = "default",
                        click_action = "FLUTTER_NOTIFICATION_CLICK"
                    }
                },
                apns = new
                {
                    payload = new
                    {
                        aps = new
                        {
                            alert = new { title = title, body = body },
                            sound = "default"
                        }
                    }
                },
                data = data ?? new Dictionary<string, string>()
            }
        };

        using (var client = new HttpClient())
        {
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

            var json = JsonConvert.SerializeObject(message);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var url = $"https://fcm.googleapis.com/v1/projects/{_projectId}/messages:send";
            var response = await client.PostAsync(url, content);
            var responseContent = await response.Content.ReadAsStringAsync();

            // Optional: log payload for debugging
            System.Diagnostics.Debug.WriteLine("Sent JSON: " + json);
            System.Diagnostics.Debug.WriteLine("Response: " + responseContent);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Firebase send failed ({response.StatusCode}): {responseContent}");
            }

            return responseContent;
        }
    }


}

