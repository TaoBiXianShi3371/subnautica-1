using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;

namespace EasyMarkup;

[Serializable]
internal class Deque<T> : ICollection, IEnumerable, IEnumerable<T>
{
	[Serializable]
	public struct Enumerator : IEnumerator<T>, IDisposable, IEnumerator
	{
		private readonly Deque<T> _q;

		private int _index;

		private readonly int _version;

		private T _currentElement;

		public T Current
		{
			get
			{
				if (_index < 0)
				{
					if (_index == -1)
					{
						throw new InvalidOperationException("Enumerator is not initialized");
					}
					throw new InvalidOperationException("The enumerator is positioned before the first element of the collection or after the last element.");
				}
				return _currentElement;
			}
		}

		object IEnumerator.Current => Current;

		internal Enumerator(Deque<T> q)
		{
			_q = q;
			_version = _q._version;
			_index = -1;
			_currentElement = default(T);
		}

		public void Dispose()
		{
			_index = -2;
			_currentElement = default(T);
		}

		public bool MoveNext()
		{
			if (_version != _q._version)
			{
				throw new InvalidOperationException("The collection was modified after the enumerator was created.");
			}
			if (_index == -2)
			{
				return false;
			}
			_index++;
			if (_index == _q.Count)
			{
				_index = -2;
				_currentElement = default(T);
				return false;
			}
			_currentElement = _q[_index];
			return true;
		}

		public void Reset()
		{
			if (_version != _q._version)
			{
				throw new InvalidOperationException("Enumerator versioning failed");
			}
			_index = -1;
			_currentElement = default(T);
		}
	}

	private const int MinimumGrow = 4;

	private const long GrowFactor = 200L;

	private const int DefaultCapacity = 4;

	private readonly EqualityComparer<T> _equalityComparer = EqualityComparer<T>.Default;

	[NonSerialized]
	private object _syncRoot;

	private T[] _array;

	private int _head;

	private int _tail;

	private int _version;

	public T this[int index]
	{
		get
		{
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException("index", "Requested index falls outside the array");
			}
			int num = RelativeZeroBasedIndex(index);
			return _array[num];
		}
		set
		{
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException("index", "Requested index falls outside the array");
			}
			int num = RelativeZeroBasedIndex(index);
			_array[num] = value;
			_version++;
		}
	}

	public int Capacity => _array.Length;

	private int CountBeforeWrap
	{
		get
		{
			if (!IsWrapped)
			{
				return Count;
			}
			return _array.Length - _head;
		}
	}

	private int CountAfterWrap
	{
		get
		{
			if (!IsWrapped)
			{
				return Count;
			}
			return _tail + 1;
		}
	}

	private bool IsWrapped => _head > _tail;

	public int Count { get; private set; }

	public bool IsSynchronized => false;

	public object SyncRoot
	{
		get
		{
			if (_syncRoot == null)
			{
				Interlocked.CompareExchange<object>(ref _syncRoot, new object(), (object)null);
			}
			return _syncRoot;
		}
	}

	public Deque()
		: this(4)
	{
	}

	public Deque(int capacity)
	{
		if (capacity < 0)
		{
			throw new ArgumentOutOfRangeException("capacity", "Capacity is less than zero.");
		}
		_array = new T[capacity];
		_head = 0;
		_tail = 0;
		Count = 0;
	}

	public Deque(IEnumerable<T> collection)
		: this(4)
	{
		if (collection == null)
		{
			throw new ArgumentNullException("collection", "Provided collection is null");
		}
		foreach (T item in collection)
		{
			PushTail(item);
		}
	}

	private int NextIndexForwards(int currentIndex)
	{
		return (currentIndex + 1) % _array.Length;
	}

	private int NextIndexBackwards(int currentIndex)
	{
		return (currentIndex + _array.Length - 1) % _array.Length;
	}

	private int RelativeZeroBasedIndex(int zeroBasedIndex)
	{
		return (_head + zeroBasedIndex) % _array.Length;
	}

	public void CopyTo(Array array, int index)
	{
		ArrayCopy(array, index);
	}

	public IEnumerator<T> GetEnumerator()
	{
		return new Enumerator(this);
	}

	public void CopyTo(T[] array, int index)
	{
		ArrayCopy(array, index);
	}

	public void Clear()
	{
		if (IsWrapped)
		{
			Array.Clear(_array, _head, CountBeforeWrap);
			Array.Clear(_array, 0, _tail);
		}
		else
		{
			Array.Clear(_array, _head, Count);
		}
		_head = 0;
		_tail = 0;
		Count = 0;
		_version++;
	}

	public void PushHead(T item)
	{
		HandleArrayCapacity();
		_head = NextIndexBackwards(_head);
		if (Count == 0)
		{
			_tail = _head;
		}
		_array[_head] = item;
		int count = Count + 1;
		Count = count;
		_version++;
	}

	public void PushTail(T item)
	{
		HandleArrayCapacity();
		_tail = NextIndexForwards(_tail);
		if (Count == 0)
		{
			_head = _tail;
		}
		_array[_tail] = item;
		int count = Count + 1;
		Count = count;
		_version++;
	}

	public T PopHead()
	{
		if (Count == 0)
		{
			throw new InvalidOperationException("The DeQueue is empty");
		}
		T result = _array[_head];
		_array[_head] = default(T);
		_head = NextIndexForwards(_head);
		int count = Count - 1;
		Count = count;
		_version++;
		return result;
	}

	public T PopTail()
	{
		if (Count == 0)
		{
			throw new InvalidOperationException("The DeQueue is empty");
		}
		T result = _array[_tail];
		_array[_tail] = default(T);
		_tail = NextIndexBackwards(_tail);
		int count = Count - 1;
		Count = count;
		_version++;
		return result;
	}

	public T PeekHead()
	{
		if (Count == 0)
		{
			throw new InvalidOperationException("The DeQueue is empty");
		}
		return _array[_head];
	}

	public T PeekTail()
	{
		if (Count == 0)
		{
			throw new InvalidOperationException("The DeQueue is empty");
		}
		return _array[_tail];
	}

	public bool Contains(T item)
	{
		int num = _head;
		int count = Count;
		while (count-- > 0)
		{
			if (item == null)
			{
				if (_array[num] == null)
				{
					return true;
				}
			}
			else if (_array[num] != null && _equalityComparer.Equals(_array[num], item))
			{
				return true;
			}
			num = NextIndexForwards(num);
		}
		return false;
	}

	public T[] ToArray()
	{
		T[] array = new T[Count];
		if (Count == 0)
		{
			return array;
		}
		if (IsWrapped)
		{
			Array.Copy(_array, _head, array, 0, CountBeforeWrap);
			Array.Copy(_array, 0, array, CountBeforeWrap, CountAfterWrap);
		}
		else
		{
			Array.Copy(_array, _head, array, 0, Count);
		}
		return array;
	}

	public void TrimExcess()
	{
		if (Count < (int)((double)_array.Length * 0.9))
		{
			SetCapacity(Count);
		}
	}

	private void ArrayCopy(Array array, int targetArrayStartingIndex)
	{
		if (array == null)
		{
			throw new ArgumentNullException("array", "Target array is null");
		}
		if (array.Rank != 1)
		{
			throw new ArgumentException("Multi-Dimentional arrays not supported");
		}
		int length = array.Length;
		if (targetArrayStartingIndex < 0 || targetArrayStartingIndex > length)
		{
			throw new ArgumentOutOfRangeException("targetArrayStartingIndex", targetArrayStartingIndex, "Starting index is less than zero or greater than the target array size");
		}
		if (length - targetArrayStartingIndex < Count)
		{
			throw new ArgumentException("The number of elements in the source deque is greater than the available space from starting index to the end of the destination array.");
		}
		try
		{
			Array.Copy(_array, _head, array, targetArrayStartingIndex, CountBeforeWrap);
			if (IsWrapped)
			{
				Array.Copy(_array, 0, array, targetArrayStartingIndex + CountBeforeWrap, CountAfterWrap);
			}
		}
		catch (ArrayTypeMismatchException innerException)
		{
			throw new ArgumentException("Mismatched array types", innerException);
		}
	}

	private void HandleArrayCapacity()
	{
		if (Count >= Capacity)
		{
			int num = (int)((long)_array.Length * 200L / 100);
			if (num < _array.Length + 4)
			{
				num = _array.Length + 4;
			}
			SetCapacity(num);
		}
	}

	private void SetCapacity(int capacity)
	{
		T[] array = new T[capacity];
		if (Count > 0)
		{
			if (IsWrapped)
			{
				Array.Copy(_array, _head, array, 0, CountBeforeWrap);
				Array.Copy(_array, 0, array, CountBeforeWrap, CountAfterWrap);
			}
			else
			{
				Array.Copy(_array, _head, array, 0, Count);
			}
		}
		_array = array;
		_head = 0;
		_tail = Count - 1;
		_version++;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return new Enumerator(this);
	}
}
