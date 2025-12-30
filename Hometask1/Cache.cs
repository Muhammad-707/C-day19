using System;
using System.Collections.Generic;
public static class Cache<T>
{
    private static List<T> _items = new ();
    public static void AddItem(T item)
    {
        _items.Add(item);
    }
    public static List<T> GetItems()
    {
        return _items;
    }
    public static void RemoveItem(Predicate<T> match)
    {
        var item = _items.Find(match);
        if (item != null)
        {
            _items.Remove(item);
        }
    } 
}