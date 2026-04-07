using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using back_end.Data;
using back_end.Models;
using Microsoft.AspNetCore.Mvc;

namespace back_end.Controllers;

public static class SpotifyController
{
    private static readonly string ClientId = Environment.GetEnvironmentVariable("SPOTIFY_CLIENT_ID") ?? string.Empty;
    private static readonly string ClientSecret = Environment.GetEnvironmentVariable("SPOTIFY_CLIENT_SECRET") ?? string.Empty;
    
    public static async Task<string> RequestAccessToken(string code)
    {
        var form = new Dictionary<string, string>
        {
            { "grant_type", "authorization_code" },
            { "code", code },
            { "redirect_uri", "http://localhost:3000/callback" }
        };
        var url = new Uri("https://accounts.spotify.com/api/token");

        using var client = new HttpClient();
        using var requestMessage = new HttpRequestMessage(HttpMethod.Post, url);
        requestMessage.Headers.Authorization =
            new AuthenticationHeaderValue(
                "Basic",
                Base64Encode($"{ClientId}:{ClientSecret}")
            );
        requestMessage.Content = new FormUrlEncodedContent(form);
        //requestMessage.Content.Headers.Add("Content-Type","application/x-www-form-urlencoded");

        var response = await client.SendAsync(requestMessage);
        string responseData = await response.Content.ReadAsStringAsync();
        var token = JsonSerializer.Deserialize<SpotifyToken>(responseData);
        return token.access_token;
    }
    // https://stackoverflow.com/questions/11743160/how-do-i-encode-and-decode-a-base64-string
    private static string Base64Encode(string plainText) {
        var plainTextBytes = Encoding.UTF8.GetBytes(plainText);
        return Convert.ToBase64String(plainTextBytes);
    }

    public static async Task<Playlists> GetCurrentUserPlaylists(string token)
    {
        var url = new Uri("https://api.spotify.com/v1/me/playlists");
        using var client = new HttpClient();
        using var requestMessage = new HttpRequestMessage(HttpMethod.Get, url);
        requestMessage.Headers.Authorization =
            new AuthenticationHeaderValue(
                "Bearer", token
            );
        var response = await client.SendAsync(requestMessage);
        response.EnsureSuccessStatusCode();
        string responseData = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<Playlists>(responseData);
    }

    public static async Task<Tracks> GetPlaylistTracks(string playlistId, string token)
    {
        var url = new Uri($"https://api.spotify.com/v1/playlists/{playlistId}/tracks?fields=items(track(name,id,uri))");
        using var client = new HttpClient();
        using var requestMessage = new HttpRequestMessage(HttpMethod.Get, url);
        requestMessage.Headers.Authorization =
            new AuthenticationHeaderValue(
                "Bearer", token
            );
        var response = await client.SendAsync(requestMessage);
        response.EnsureSuccessStatusCode();
        string responseData = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<Tracks>(responseData);
    }


    public static async Task StartPlayback(string deviceId, string uri, string token)
    {
        var url = new Uri($"https://api.spotify.com/v1/me/player/play/?device_id={deviceId}");
        using var client = new HttpClient();
        using var requestMessage = new HttpRequestMessage(HttpMethod.Put, url);
        requestMessage.Headers.Authorization =
            new AuthenticationHeaderValue(
                "Bearer", token
            );
        requestMessage.Content = new StringContent("{\"uris\":[\"" + uri + "\"]}");

        var response = await client.SendAsync(requestMessage);
        response.EnsureSuccessStatusCode();
    }
    public static async Task PausePlayback(string deviceId, string token)
    {
        var url = new Uri($"https://api.spotify.com/v1/me/player/pause/?device_id={deviceId}");
        using var client = new HttpClient();
        using var requestMessage = new HttpRequestMessage(HttpMethod.Put, url);
        requestMessage.Headers.Authorization =
            new AuthenticationHeaderValue(
                "Bearer", token
            );
        //requestMessage.Content = new StringContent("{\"uris\":[\"" + uri + "\"]}");

        var response = await client.SendAsync(requestMessage);
        response.EnsureSuccessStatusCode();
    }
    public static async Task TransferPlayback(string deviceId, bool play, string token)
    {
        var url = new Uri("https://api.spotify.com/v1/me/player/");
        using var client = new HttpClient();
        using var requestMessage = new HttpRequestMessage(HttpMethod.Put, url);
        requestMessage.Headers.Authorization =
            new AuthenticationHeaderValue(
                "Bearer", token
            );
        requestMessage.Content = JsonContent.Create(new
        {
            device_ids = new[] { deviceId },
            play
        });
        var response = await client.SendAsync(requestMessage);
        response.EnsureSuccessStatusCode();
    }

}

