namespace Polly.Caching
{
	public class SerializingCacheProvider<TSerialized> : ISyncCacheProvider
	{
		private readonly ISyncCacheProvider<TSerialized> _wrappedCacheProvider;

		private readonly ICacheItemSerializer<object, TSerialized> _serializer;

		public SerializingCacheProvider(ISyncCacheProvider<TSerialized> wrappedCacheProvider, ICacheItemSerializer<object, TSerialized> serializer)
		{
		}

		public (bool, object) TryGet(string key)
		{
			return default((bool, object));
		}

		public void Put(string key, object value, Ttl ttl)
		{
		}
	}
	public class SerializingCacheProvider<TResult, TSerialized> : ISyncCacheProvider<TResult>
	{
		private readonly ISyncCacheProvider<TSerialized> _wrappedCacheProvider;

		private readonly ICacheItemSerializer<TResult, TSerialized> _serializer;

		public SerializingCacheProvider(ISyncCacheProvider<TSerialized> wrappedCacheProvider, ICacheItemSerializer<TResult, TSerialized> serializer)
		{
		}

		public (bool, TResult) TryGet(string key)
		{
			return default((bool, TResult));
		}

		public void Put(string key, TResult value, Ttl ttl)
		{
		}
	}
}
