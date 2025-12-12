using System.Text;
using System.Text.Json;

namespace Ignyte.MOTB.RazorComponents.SharedClasses;

/// <summary>
/// Helper class for encoding/decoding PaymentSessionData to/from URL-safe Base64 tokens.
/// Used for clean URL navigation to payment pages.
/// </summary>
public static class PaymentTokenHelper
{
    /// <summary>
    /// Encodes PaymentSessionData to a URL-safe Base64 string.
    /// </summary>
    /// <param name="data">The payment session data to encode</param>
    /// <returns>URL-safe Base64 encoded string</returns>
    public static string Encode(PaymentSessionData data)
    {
        var json = JsonSerializer.Serialize(data);
        return Base64UrlEncode(Encoding.UTF8.GetBytes(json));
    }

    /// <summary>
    /// Decodes a URL-safe Base64 string back to PaymentSessionData.
    /// </summary>
    /// <param name="token">The URL-safe Base64 encoded token</param>
    /// <returns>PaymentSessionData if successful, null if token is invalid</returns>
    public static PaymentSessionData? Decode(string token)
    {
        try
        {
            var bytes = Base64UrlDecode(token);
            var json = Encoding.UTF8.GetString(bytes);
            return JsonSerializer.Deserialize<PaymentSessionData>(json);
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Converts bytes to URL-safe Base64 (replaces + with -, / with _, removes padding =)
    /// </summary>
    private static string Base64UrlEncode(byte[] input) =>
        Convert.ToBase64String(input)
            .Replace('+', '-')
            .Replace('/', '_')
            .TrimEnd('=');

    /// <summary>
    /// Converts URL-safe Base64 back to bytes
    /// </summary>
    private static byte[] Base64UrlDecode(string input)
    {
        var base64 = input.Replace('-', '+').Replace('_', '/');
        switch (base64.Length % 4)
        {
            case 2: base64 += "=="; break;
            case 3: base64 += "="; break;
        }
        return Convert.FromBase64String(base64);
    }
}
