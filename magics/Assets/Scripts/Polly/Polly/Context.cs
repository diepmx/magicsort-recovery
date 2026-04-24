using System;
using System.Collections;
using System.Collections.Generic;

namespace Polly
{
	public class Context : IDictionary<string, object>, ICollection<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable, IDictionary, ICollection, IReadOnlyDictionary<string, object>, IReadOnlyCollection<KeyValuePair<string, object>>
	{
		private Guid? _correlationId;

		private Dictionary<string, object> wrappedDictionary;

		public string PolicyWrapKey { get; internal set; }

		public string PolicyKey { get; internal set; }

		public string OperationKey { get; }

		public Guid CorrelationId => default(Guid);

		private Dictionary<string, object> WrappedDictionary => null;

		public ICollection<string> Keys => null;

		public ICollection<object> Values => null;

		public int Count => 0;

		bool ICollection<KeyValuePair<string, object>>.IsReadOnly => false;

		public object this[string key]
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		IEnumerable<string> IReadOnlyDictionary<string, object>.Keys => null;

		IEnumerable<object> IReadOnlyDictionary<string, object>.Values => null;

		bool IDictionary.IsFixedSize => false;

		bool IDictionary.IsReadOnly => false;

		ICollection IDictionary.Keys => null;

		ICollection IDictionary.Values => null;

		bool ICollection.IsSynchronized => false;

		object ICollection.SyncRoot => null;

		object IDictionary.this[object key]
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		internal static Context None()
		{
			return null;
		}

		public Context(string operationKey)
		{
		}

		public Context()
		{
		}

		public Context(string operationKey, IDictionary<string, object> contextData)
		{
		}

		internal Context(IDictionary<string, object> contextData)
		{
		}

		public void Add(string key, object value)
		{
		}

		public bool ContainsKey(string key)
		{
			return false;
		}

		public bool Remove(string key)
		{
			return false;
		}

		public bool TryGetValue(string key, out object value)
		{
			value = null;
			return false;
		}

		void ICollection<KeyValuePair<string, object>>.Add(KeyValuePair<string, object> item)
		{
		}

		public void Clear()
		{
		}

		bool ICollection<KeyValuePair<string, object>>.Contains(KeyValuePair<string, object> item)
		{
			return false;
		}

		void ICollection<KeyValuePair<string, object>>.CopyTo(KeyValuePair<string, object>[] array, int arrayIndex)
		{
		}

		bool ICollection<KeyValuePair<string, object>>.Remove(KeyValuePair<string, object> item)
		{
			return false;
		}

		public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		public void Add(object key, object value)
		{
		}

		public bool Contains(object key)
		{
			return false;
		}

		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			return null;
		}

		public void Remove(object key)
		{
		}

		public void CopyTo(Array array, int index)
		{
		}
	}
}
