using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using TManager.Api.Interfaces;
using TManager.utils;

namespace TManager.Api;

public class TManagerApiConnection : ITManagerApiConnection
{
    private readonly HttpClient _httpClient = HttpSingleton.Instance;

    public async Task<string> loginAsync(string email, string password)
    {
        var response = await _httpClient.PostAsJsonAsync("/Auth/login", new { email, password });
        if (!response.IsSuccessStatusCode)
        {
            throw new Exception("Login failed");
        }
        return await response.Content.ReadAsStringAsync();
    }
}

