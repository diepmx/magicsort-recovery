using System;

namespace Polly.Caching
{
	public struct Ttl
	{
		public TimeSpan Timespan;

		public bool SlidingExpiration;

		public Ttl(TimeSpan timeSpan)
		{
			Timespan = default(TimeSpan);
			SlidingExpiration = false;
		}

		public Ttl(TimeSpan timeSpan, bool slidingExpiration)
		{
			Timespan = default(TimeSpan);
			SlidingExpiration = false;
		}
	}
}
