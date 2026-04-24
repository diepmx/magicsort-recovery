using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace Polly.Caching
{
	public class AsyncCachePolicy : AsyncPolicy
	{
		private readonly IAsyncCacheProvider _asyncCacheProvider;

		private readonly ITtlStrategy _ttlStrategy;

		private readonly Func<Context, string> _cacheKeyStrategy;

		private readonly Action<Context, string> _onCacheGet;

		private readonly Action<Context, string> _onCacheMiss;

		private readonly Action<Context, string> _onCachePut;

		private readonly Action<Context, string, Exception> _onCacheGetError;

		private readonly Action<Context, string, Exception> _onCachePutError;

		internal AsyncCachePolicy(IAsyncCacheProvider asyncCacheProvider, ITtlStrategy ttlStrategy, Func<Context, string> cacheKeyStrategy, Action<Context, string> onCacheGet, Action<Context, string> onCacheMiss, Action<Context, string> onCachePut, Action<Context, string, Exception> onCacheGetError, Action<Context, string, Exception> onCachePutError)
			: base((ExceptionPredicates)null)
		{
		}

		protected override Task ImplementationAsync(Func<Context, CancellationToken, Task> action, Context context, CancellationToken cancellationToken, bool continueOnCapturedContext)
		{
			return null;
		}

		[DebuggerStepThrough]
		protected override Task<TResult> ImplementationAsync<TResult>(Func<Context, CancellationToken, Task<TResult>> action, Context context, CancellationToken cancellationToken, bool continueOnCapturedContext)
		{
			return null;
		}
	}
	public class AsyncCachePolicy<TResult> : AsyncPolicy<TResult>
	{
		private IAsyncCacheProvider<TResult> _asyncCacheProvider;

		private readonly ITtlStrategy<TResult> _ttlStrategy;

		private readonly Func<Context, string> _cacheKeyStrategy;

		private readonly Action<Context, string> _onCacheGet;

		private readonly Action<Context, string> _onCacheMiss;

		private readonly Action<Context, string> _onCachePut;

		private readonly Action<Context, string, Exception> _onCacheGetError;

		private readonly Action<Context, string, Exception> _onCachePutError;

		internal AsyncCachePolicy(IAsyncCacheProvider<TResult> asyncCacheProvider, ITtlStrategy<TResult> ttlStrategy, Func<Context, string> cacheKeyStrategy, Action<Context, string> onCacheGet, Action<Context, string> onCacheMiss, Action<Context, string> onCachePut, Action<Context, string, Exception> onCacheGetError, Action<Context, string, Exception> onCachePutError)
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
