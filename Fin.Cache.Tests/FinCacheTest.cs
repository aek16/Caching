namespace Fin.Cache.Tests;

public class FinCacheTest
{
    [Fact]
    public void Add_New_Item_And_Retrieve()
    {
        var cache = new FinCache(5);
        cache.Add("a", "dishwasher");

        Assert.True(cache.TryGetValue("a", out var value));
        Assert.Equal("dishwasher", value);
    }
    
    [Fact]
    public void Add_ExistingKey_ShouldUpdateValue()
    {
        var cache = new FinCache(3);
        cache.Add("a", 1);
        cache.Add("a", 2); 

        Assert.True(cache.TryGetValue("a", out var value));
        Assert.Equal(2, value);
    }
    
    [Fact]
    public void Add_OverCapacity_ShouldDeleteLeastRecentlyUsed()
    {
        var cache = new FinCache(2);
        cache.Add("a", 1);
        cache.Add("b", 2);

        cache.TryGetValue("a", out _);

        cache.Add("c", 3);

        Assert.True(cache.TryGetValue("a", out var valueA));
        Assert.Equal(1, valueA);
        Assert.False(cache.TryGetValue("b", out var valueB)); 
        Assert.True(cache.TryGetValue("c", out var valueC));
        Assert.Equal(3, valueC);
    }
}