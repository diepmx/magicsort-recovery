using System;

namespace Polly.Caching
{
	public class RelativeTtl : ITtlStrategy, ITtlStrategy<object>
	{
		private readonly TimeSpan ttl;

		public RelativeTtl(TimeSpan ttl)
		{
		}

		public Ttl GetTtl(Context context, object result)
		{
			return default(Ttl);
		}
	}
}
