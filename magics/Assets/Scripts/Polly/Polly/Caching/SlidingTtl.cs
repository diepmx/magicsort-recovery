using System;

namespace Polly.Caching
{
	public class SlidingTtl : ITtlStrategy, ITtlStrategy<object>
	{
		private readonly Ttl ttl;

		public SlidingTtl(TimeSpan slidingTtl)
		{
		}

		public Ttl GetTtl(Context context, object result)
		{
			return default(Ttl);
		}
	}
}
