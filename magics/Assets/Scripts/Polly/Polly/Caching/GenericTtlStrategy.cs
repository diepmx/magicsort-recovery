namespace Polly.Caching
{
	internal class GenericTtlStrategy<TResult> : ITtlStrategy<TResult>
	{
		private readonly ITtlStrategy _wrappedTtlStrategy;

		internal GenericTtlStrategy(ITtlStrategy ttlStrategy)
		{
		}

		public Ttl GetTtl(Context context, TResult result)
		{
			return default(Ttl);
		}
	}
}
