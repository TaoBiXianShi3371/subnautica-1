using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace AssetsTools.NET;

internal sealed class ConcurrentDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
{
	private readonly System.Collections.Concurrent.ConcurrentDictionary<TKey, TValue> _dict = new System.Collections.Concurrent.ConcurrentDictionary<TKey, TValue>();

	public ICollection<TKey> Keys => _dict.Keys;

	public ICollection<TValue> Values => _dict.Values;

	public int Count => _dict.Count;

	public bool IsReadOnly => false;

	public TValue this[TKey key]
	{
		get
		{
			return _dict[key];
		}
		set
		{
			_dict[key] = value;
		}
	}

	public bool ContainsKey(TKey key)
	{
		return _dict.ContainsKey(key);
	}

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		return _dict.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Add(TKey key, TValue value)
	{
		((IDictionary<TKey, TValue>)_dict).Add(key, value);
	}

	public bool Remove(TKey key)
	{
		TValue value;
		return _dict.TryRemove(key, out value);
	}

	public bool TryRemove(TKey key, out TValue value)
	{
		return _dict.TryRemove(key, out value);
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		return _dict.TryGetValue(key, out value);
	}

	public void Add(KeyValuePair<TKey, TValue> item)
	{
		Add(item.Key, item.Value);
	}

	public void Clear()
	{
		_dict.Clear();
	}

	public bool Contains(KeyValuePair<TKey, TValue> item)
	{
		return ((ICollection<KeyValuePair<TKey, TValue>>)_dict).Contains(item);
	}

	public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
	{
		((ICollection<KeyValuePair<TKey, TValue>>)_dict).CopyTo(array, arrayIndex);
	}

	public bool Remove(KeyValuePair<TKey, TValue> item)
	{
		return ((ICollection<KeyValuePair<TKey, TValue>>)_dict).Remove(item);
	}
}
