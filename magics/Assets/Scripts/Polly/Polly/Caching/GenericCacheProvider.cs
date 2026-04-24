namespace Polly.Caching
{
	internal class GenericCacheProvider<TCacheFormat> : ISyncCacheProvider<TCacheFormat>
	{
		private readonly ISyncCacheProvider _wrappedCacheProvider;

		internal GenericCacheProvider(ISyncCacheProvider nonGenericCacheProvider)
		{
		}

		(bool, TCacheFormat) ISyncCacheProvider<TCacheFormat>.TryGet(string key)
		{
			return default((bool, TCacheFormat));
		}

		void ISyncCacheProvider<TCacheFormat>.Put(string key, TCacheFormat value, Ttl ttl)
		{
		}
	}
}
