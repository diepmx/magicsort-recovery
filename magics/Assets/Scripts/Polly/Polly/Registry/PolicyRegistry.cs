using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace Polly.Registry
{
	public class PolicyRegistry : IConcurrentPolicyRegistry<string>, IPolicyRegistry<string>, IReadOnlyPolicyRegistry<string>, IEnumerable<KeyValuePair<string, IsPolicy>>, IEnumerable
	{
		private readonly IDictionary<string, IsPolicy> _registry;

		public int Count => 0;

		public IsPolicy this[string key]
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public PolicyRegistry()
		{
		}

		internal PolicyRegistry(IDictionary<string, IsPolicy> registry)
		{
		}

		private ConcurrentDictionary<string, IsPolicy> ThrowIfNotConcurrentImplementation()
		{
			return null;
		}

		public void Add<TPolicy>(string key, TPolicy policy) where TPolicy : IsPolicy
		{
		}

		public bool TryAdd<TPolicy>(string key, TPolicy policy) where TPolicy : IsPolicy
		{
			return false;
		}

		public TPolicy Get<TPolicy>(string key) where TPolicy : IsPolicy
		{
			return default(TPolicy);
		}

		public bool TryGet<TPolicy>(string key, out TPolicy policy) where TPolicy : IsPolicy
		{
			policy = default(TPolicy);
			return false;
		}

		public void Clear()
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

		public bool TryRemove<TPolicy>(string key, out TPolicy policy) where TPolicy : IsPolicy
		{
			policy = default(TPolicy);
			return false;
		}

		public bool TryUpdate<TPolicy>(string key, TPolicy newPolicy, TPolicy comparisonPolicy) where TPolicy : IsPolicy
		{
			return false;
		}

		public TPolicy GetOrAdd<TPolicy>(string key, Func<string, TPolicy> policyFactory) where TPolicy : IsPolicy
		{
			return default(TPolicy);
		}

		public TPolicy GetOrAdd<TPolicy>(string key, TPolicy policy) where TPolicy : IsPolicy
		{
			return default(TPolicy);
		}

		public TPolicy AddOrUpdate<TPolicy>(string key, Func<string, TPolicy> addPolicyFactory, Func<string, TPolicy, TPolicy> updatePolicyFactory) where TPolicy : IsPolicy
		{
			return default(TPolicy);
		}

		public TPolicy AddOrUpdate<TPolicy>(string key, TPolicy addPolicy, Func<string, TPolicy, TPolicy> updatePolicyFactory) where TPolicy : IsPolicy
		{
			return default(TPolicy);
		}

		public IEnumerator<KeyValuePair<string, IsPolicy>> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
