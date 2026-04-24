using System;
using System.Diagnostics;
using System.Threading;

namespace Polly.Caching
{
	public class CachePolicy : Policy, ICachePolicy, IsPolicy
	{
		private readonly ISyncCacheProvider _syncCacheProvider;

		private readonly ITtlStrategy _ttlStrategy;

		private readonly Func<Context, string> _cacheKeyStrategy;

		private readonly Action<Context, string> _onCacheGet;

		private readonly Action<Context, string> _onCacheMiss;

		private readonly Action<Context, string> _onCachePut;

		private readonly Action<Context, string, Exception> _onCacheGetError;

		private readonly Action<Context, string, Exception> _onCachePutError;

		internal CachePolicy(ISyncCacheProvider syncCacheProvider, ITtlStrategy ttlStrategy, Func<Context, string> cacheKeyStrategy, Action<Context, string> onCacheGet, Action<Context, string> onCacheMiss, Action<Context, string> onCachePut, Action<Context, string, Exception> onCacheGetError, Action<Context, string, Exception> onCachePutError)
			: base((ExceptionPredicates)null)
		{
		}

		protected override void Implementation(Action<Context, CancellationToken> action, Context context, CancellationToken cancellationToken)
		{
		}

		[DebuggerStepThrough]
		protected override TResult Implementation<TResult>(Func<Context, CancellationToken, TResult> action, Context context, CancellationToken cancellationToken)
		{
			return default(TResult);
		}
	}
	public class CachePolicy<TResult> : Policy<TResult>, ICachePolicy<TResult>, ICachePolicy, IsPolicy
	{
		private ISyncCacheProvider<TResult> _syncCacheProvider;

		private ITtlStrategy<TResult> _ttlStrategy;

		private Func<Context, string> _cacheKeyStrategy;

		private readonly Action<Context, string> _onCacheGet;

		private readonly Action<Context, string> _onCacheMiss;

		private readonly Action<Context, string> _onCachePut;

		private readonly Action<Context, string, Exception> _onCacheGetError;

		private readonly Action<Context, string, Exception> _onCachePutError;

		internal CachePolicy(ISyncCacheProvider<TResult> syncCacheProvider, ITtlStrategy<TResult> ttlStrategy, Func<Context, string> cacheKeyStrategy, Action<Context, string> onCacheGet, Action<Context, string> onCacheMiss, Action<Context, string> onCachePut, Action<Context, string, Exception> onCacheGetError, Action<Context, string, Exception> onCachePutError)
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
