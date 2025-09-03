namespace Fin.Cache;

public class CacheItem
{
    public string Key { get; set; }
    public object Value { get; set; }

    public CacheItem(string key, object value)
    {
        Key = key;
        Value = value;
    }
}