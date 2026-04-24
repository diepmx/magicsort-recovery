namespace Polly.Caching
{
	public class DefaultCacheKeyStrategy : ICacheKeyStrategy
	{
		public static readonly ICacheKeyStrategy Instance;

		public string GetCacheKey(Context context)
		{
			return null;
		}
	}
}
