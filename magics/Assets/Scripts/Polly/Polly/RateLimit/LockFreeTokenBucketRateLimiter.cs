using System;
using System.Threading;

namespace Polly.RateLimit
{
	internal sealed class LockFreeTokenBucketRateLimiter : IRateLimiter
	{
		private readonly long addTokenTickInterval;

		private readonly long bucketCapacity;

		private long currentTokens;

		private long addNextTokenAtTicks;

		private SpinWait spinner;

		public LockFreeTokenBucketRateLimiter(TimeSpan onePer, long bucketCapacity)
		{
		}

		public (bool, TimeSpan) PermitExecution()
		{
			return default((bool, TimeSpan));
		}
	}
}
