using System;

namespace Polly.RateLimit
{
	public class RateLimitRejectedException : ExecutionRejectedException
	{
		public TimeSpan RetryAfter { get; private set; }

		public RateLimitRejectedException(TimeSpan retryAfter)
		{
		}

		public RateLimitRejectedException(TimeSpan retryAfter, Exception innerException)
		{
		}

		public RateLimitRejectedException(TimeSpan retryAfter, string message)
		{
		}

		public RateLimitRejectedException(TimeSpan retryAfter, string message, Exception innerException)
		{
		}

		private void SetRetryAfter(TimeSpan retryAfter)
		{
		}

		private static string DefaultMessage(TimeSpan retryAfter)
		{
			return null;
		}
	}
}
