using System;
using System.Diagnostics;
using System.Threading;

namespace Polly.Fallback
{
	public class FallbackPolicy : Policy, IFallbackPolicy, IsPolicy
	{
		private Action<Exception, Context> _onFallback;

		private Action<Exception, Context, CancellationToken> _fallbackAction;

		internal FallbackPolicy(PolicyBuilder policyBuilder, Action<Exception, Context> onFallback, Action<Exception, Context, CancellationToken> fallbackAction)
			: base((ExceptionPredicates)null)
		{
		}

		[DebuggerStepThrough]
		protected override void Implementation(Action<Context, CancellationToken> action, Context context, CancellationToken cancellationToken)
		{
		}

		protected override TResult Implementation<TResult>(Func<Context, CancellationToken, TResult> action, Context context, CancellationToken cancellationToken)
		{
			return default(TResult);
		}
	}
	public class FallbackPolicy<TResult> : Policy<TResult>, IFallbackPolicy<TResult>, IFallbackPolicy, IsPolicy
	{
		private Action<DelegateResult<TResult>, Context> _onFallback;

		private Func<DelegateResult<TResult>, Context, CancellationToken, TResult> _fallbackAction;

		internal FallbackPolicy(PolicyBuilder<TResult> policyBuilder, Action<DelegateResult<TResult>, Context> onFallback, Func<DelegateResult<TResult>, Context, CancellationToken, TResult> fallbackAction)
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
