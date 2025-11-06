using System;
using System.Collections.Generic;
using System.Linq;

namespace BloodBankSystem.DataCollection
{
    /// <summary>
    /// Generic Data Collection store for in-memory storage
    /// </summary>
    public class DataStore<T> where T : class
    {
        private List<T> _data;
        private readonly object _lock = new object();

        public DataStore()
        {
            _data = new List<T>();
        }

        /// <summary>
        /// Add new item to the collection
        /// </summary>
        public void Add(T item)
        {
            lock (_lock)
            {
                _data.Add(item);
            }
        }

        /// <summary>
        /// Add multiple items to the collection
        /// </summary>
        public void AddRange(IEnumerable<T> items)
        {
            lock (_lock)
            {
                _data.AddRange(items);
            }
        }

        /// <summary>
        /// Get all items from the collection
        /// </summary>
        public List<T> GetAll()
        {
            lock (_lock)
            {
                return new List<T>(_data);
            }
        }

        /// <summary>
        /// Find items based on predicate
        /// </summary>
        public List<T> Find(Func<T, bool> predicate)
        {
            lock (_lock)
            {
                return _data.Where(predicate).ToList();
            }
        }

        /// <summary>
        /// Find single item based on predicate
        /// </summary>
        public T FindOne(Func<T, bool> predicate)
        {
            lock (_lock)
            {
                return _data.FirstOrDefault(predicate);
            }
        }

        /// <summary>
        /// Update an item in the collection
        /// </summary>
        public bool Update(Func<T, bool> predicate, T newItem)
        {
            lock (_lock)
            {
                var index = _data.FindIndex(x => predicate(x));
                if (index >= 0)
                {
                    _data[index] = newItem;
                    return true;
                }
                return false;
            }
        }

        /// <summary>
        /// Delete items based on predicate
        /// </summary>
        public int Delete(Func<T, bool> predicate)
        {
            lock (_lock)
            {
                var itemsToRemove = _data.Where(predicate).ToList();
                foreach (var item in itemsToRemove)
                {
                    _data.Remove(item);
                }
                return itemsToRemove.Count;
            }
        }

        /// <summary>
        /// Delete single item based on predicate
        /// </summary>
        public bool DeleteOne(Func<T, bool> predicate)
        {
            lock (_lock)
            {
                var item = _data.FirstOrDefault(predicate);
                if (item != null)
                {
                    _data.Remove(item);
                    return true;
                }
                return false;
            }
        }

        /// <summary>
        /// Count items in the collection
        /// </summary>
        public int Count()
        {
            lock (_lock)
            {
                return _data.Count;
            }
        }

        /// <summary>
        /// Count items based on predicate
        /// </summary>
        public int Count(Func<T, bool> predicate)
        {
            lock (_lock)
            {
                return _data.Count(predicate);
            }
        }

        /// <summary>
        /// Check if any item exists based on predicate
        /// </summary>
        public bool Exists(Func<T, bool> predicate)
        {
            lock (_lock)
            {
                return _data.Any(predicate);
            }
        }

        /// <summary>
        /// Clear all data from the collection
        /// </summary>
        public void Clear()
        {
            lock (_lock)
            {
                _data.Clear();
            }
        }
    }
}
