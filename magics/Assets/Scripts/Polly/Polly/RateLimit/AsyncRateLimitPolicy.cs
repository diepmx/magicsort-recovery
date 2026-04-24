using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace Polly.RateLimit
{
	public class AsyncRateLimitPolicy : AsyncPolicy, IRateLimitPolicy, IsPolicy
	{
		private readonly IRateLimiter _rateLimiter;

		internal AsyncRateLimitPolicy(IRateLimiter rateLimiter)
			: base((ExceptionPredicates)null)
		{
		}

		[DebuggerStepThrough]
		protected override Task<TResult> ImplementationAsync<TResult>(Func<Context, CancellationToken, Task<TResult>> action, Context context, CancellationToken cancellationToken, bool continueOnCapturedContext)
		{
			return null;
		}
	}
	public class AsyncRateLimitPolicy<TResult> : AsyncPolicy<TResult>, IRateLimitPolicy<TResult>, IRateLimitPolicy, IsPolicy
	{
		private readonly IRateLimiter _rateLimiter;

		private readonly Func<TimeSpan, Context, TResult> _retryAfterFactory;

		internal AsyncRateLimitPolicy(IRateLimiter rateLimiter, Func<TimeSpan, Context, TResult> retryAfterFactory)
			: base((ExceptionPredicates)null, (ResultPredicates<TResult>)null)
		{
		}

		[DebuggerStepThrough]
		protected override Task<TResult> ImplementationAsync(Func<Context, CancellationToken, Task<TResult>> action, Context context, CancellationToken cancellationToken, bool continueOnCapturedContext)
		{
			return null;
		}
	}
}
