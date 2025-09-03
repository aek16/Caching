namespace Fin.Cache;

public interface IFinCache
{
    void Add(string key, object value);
    bool TryGetValue(string key, out object value);
}