using System;

namespace Polly.Caching
{
	public abstract class NonSlidingTtl : ITtlStrategy, ITtlStrategy<object>
	{
		protected readonly DateTimeOffset absoluteExpirationTime;

		protected NonSlidingTtl(DateTimeOffset absoluteExpirationTime)
		{
		}

		public Ttl GetTtl(Context context, object result)
		{
			return default(Ttl);
		}
	}
}
