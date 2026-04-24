using System;
using System.Diagnostics;
using System.Threading;

namespace Polly.RateLimit
{
	public class RateLimitPolicy : Policy, IRateLimitPolicy, IsPolicy
	{
		private readonly IRateLimiter _rateLimiter;

		internal RateLimitPolicy(IRateLimiter rateLimiter)
			: base((ExceptionPredicates)null)
		{
		}

		[DebuggerStepThrough]
		protected override TResult Implementation<TResult>(Func<Context, CancellationToken, TResult> action, Context context, CancellationToken cancellationToken)
		{
			return default(TResult);
		}
	}
	public class RateLimitPolicy<TResult> : Policy<TResult>, IRateLimitPolicy<TResult>, IRateLimitPolicy, IsPolicy
	{
		private readonly IRateLimiter _rateLimiter;

		private readonly Func<TimeSpan, Context, TResult> _retryAfterFactory;

		internal RateLimitPolicy(IRateLimiter rateLimiter, Func<TimeSpan, Context, TResult> retryAfterFactory)
			: base((ExceptionPredicates)null, (ResultPredicates<TResult>)null)
		{
		}

		[DebuggerStepThrough]
		protected override TResult Implementation(Func<Context, CancellationToken, TResult> action, Context context, CancellationToken cancellationToken)
		{
			return default(TResult);
		}
	}
}
