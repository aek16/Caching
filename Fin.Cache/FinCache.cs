namespace Fin.Cache;

public class FinCache : IFinCache
{
    private readonly int _cacheCapacity;
    //Using a linked list and linked list nodes to keep track of what item was
    //accessed least recently so we know which one to get rid of
    private readonly Dictionary<string, LinkedListNode<CacheItem>> _cacheDictionary;
    private readonly LinkedList<CacheItem> _usageOrder;
    //Lock used to support multithreading
    private readonly Lock _lock = new Lock();
    
    public FinCache(int cacheCapacity)
    {
        if (cacheCapacity <= 0)
            throw new ArgumentOutOfRangeException(nameof(cacheCapacity));
        
        _cacheCapacity = cacheCapacity;
        _cacheDictionary = new Dictionary<string, LinkedListNode<CacheItem>>();
        _usageOrder = new LinkedList<CacheItem>();
    }

    public void Add(string key, object value)
    {
        lock (_lock)
        {
            //Does an update if the key exists
            if (_cacheDictionary.TryGetValue(key, out var node))
            {
                node.Value.Value = value;
                _usageOrder.Remove(node);
                _usageOrder.AddFirst(node);
            }
            else
            {
                //Add to Cache, and remove if capacity reached
                var newNode = new LinkedListNode<CacheItem>(new CacheItem(key, value));
                _usageOrder.AddFirst(newNode);
                _cacheDictionary[key] = newNode;

                if (_cacheDictionary.Count <= _cacheCapacity) return;
                var lastNode = _usageOrder.Last;
                _usageOrder.RemoveLast();
                _cacheDictionary.Remove(lastNode.Value.Key);
            }
                
        }
    }

    public bool TryGetValue(string key, out object value)
    {
        lock (_lock)
        {
            if (_cacheDictionary.TryGetValue(key, out var node))
            {
                // Move most recently access to fronmt of list
                _usageOrder.Remove(node);
                _usageOrder.AddFirst(node);

                value = node.Value.Value;
                return true;
            }

            value = null;
            return false;
        }    
    }
}