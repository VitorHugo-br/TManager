using System.Net.Http;

namespace TManager.utils;

public class HttpSingleton
{
    private static readonly string _baseUrl = "https://localhost:7049";
    private static HttpClient? _instance;
    private HttpSingleton() { }

    public static HttpClient Instance
    {
        get
        {
            if (_instance != null)
            {
                return _instance;
            }
            _instance = new HttpClient
            {
                BaseAddress = new Uri(_baseUrl)
            };
            return _instance;
        }
    }
}
