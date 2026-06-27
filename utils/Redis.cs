using StackExchange.Redis;

namespace TManager.utils;

public class Redis
{
    private static IDatabase? _redis;

    private Redis() { }

    public static IDatabase Db {
        get
        {
            if(_redis != null)
            {
                return _redis;
            }
            var conn = ConnectionMultiplexer.Connect("localhost:6380");
            _redis = conn.GetDatabase();
            return _redis;
        }
    }
    
    public static void Set(string key, string value) => Db.StringSet(key, value);
        
    public static string Get(string key) => Db.StringGet(key).ToString() ?? string.Empty;

    public static void Remove(string key) => Db.KeyDelete(key);

}
