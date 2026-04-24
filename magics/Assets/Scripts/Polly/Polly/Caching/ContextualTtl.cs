namespace Polly.Caching
{
	public class ContextualTtl : ITtlStrategy, ITtlStrategy<object>
	{
		public static readonly string TimeSpanKey;

		public static readonly string SlidingExpirationKey;

		private static readonly Ttl _noTtl;

		public Ttl GetTtl(Context context, object result)
		{
			return default(Ttl);
		}
	}
}
