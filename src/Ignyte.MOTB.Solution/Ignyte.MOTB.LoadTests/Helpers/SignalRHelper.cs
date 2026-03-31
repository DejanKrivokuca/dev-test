using System.Net;
using Microsoft.AspNetCore.SignalR.Client;

namespace Ignyte.MOTB.LoadTests.Helpers;

public static class SignalRHelper
{
    /// <summary>
    /// Creates a SignalR hub connection with auth cookies from a logged-in HttpClient.
    /// </summary>
    public static HubConnection CreateHubConnection(string baseUrl, string hubPath, CookieContainer cookies)
    {
        var hubUrl = baseUrl.TrimEnd('/') + hubPath;

        var connection = new HubConnectionBuilder()
            .WithUrl(hubUrl, options =>
            {
                options.Cookies = cookies;
                options.HttpMessageHandlerFactory = handler =>
                {
                    if (handler is HttpClientHandler clientHandler)
                        clientHandler.ServerCertificateCustomValidationCallback = (_, _, _, _) => true;
                    return handler;
                };
            })
            .WithAutomaticReconnect()
            .Build();

        return connection;
    }

    /// <summary>
    /// Extracts CookieContainer from an HttpClient created with HttpClientHandler.
    /// </summary>
    public static CookieContainer? GetCookies(HttpClient client)
    {
        // Access the handler via reflection — the HttpClient wraps it
        var field = typeof(HttpMessageInvoker)
            .GetField("_handler", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

        var handler = field?.GetValue(client);

        // Walk through DelegatingHandler chain if needed
        while (handler is DelegatingHandler delegating)
            handler = delegating.InnerHandler;

        return (handler as HttpClientHandler)?.CookieContainer;
    }
}
