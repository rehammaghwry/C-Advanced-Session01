using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_Session01
{
    public class Cache<TKey, TValue> where TKey : notnull
    {
      
        private class CacheItem
        {
            public TValue Value { get; set; }
            public DateTime ExpiresAt { get; set; }

            public CacheItem(TValue value, DateTime expiresAt)
            {
                Value = value;
                ExpiresAt = expiresAt;
            }

            public bool IsExpired => DateTime.Now >= ExpiresAt;
        }

        private Dictionary<TKey, CacheItem> items = new Dictionary<TKey, CacheItem>();

      
        public void Add(TKey key, TValue value, TimeSpan lifetime)
        {
            items[key] = new CacheItem(value, DateTime.Now.Add(lifetime));
        }

        public TValue Get(TKey key)
        {
            if (items.TryGetValue(key, out CacheItem item))
            {
                if (!item.IsExpired)
                    return item.Value;


                items.Remove(key);       
            }
            return default;
        }

     
        public bool Remove(TKey key)
        {
            return items.Remove(key);
        }

      
        public bool Contains(TKey key)
        {
            if (items.TryGetValue(key, out CacheItem item))
            {
                if (!item.IsExpired)
                    return true;

                items.Remove(key);
            }
            return false;
        }
    }
}