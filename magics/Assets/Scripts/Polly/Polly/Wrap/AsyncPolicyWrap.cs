using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace Polly.Wrap
{
	public class AsyncPolicyWrap : AsyncPolicy, IPolicyWrap, IsPolicy
	{
		private IAsyncPolicy _outer;

		private IAsyncPolicy _inner;

		public IsPolicy Outer => null;

		public IsPolicy Inner => null;

		internal override void SetPolicyContext(Context executionContext, out string priorPolicyWrapKey, out string priorPolicyKey)
		{
			priorPolicyWrapKey = null;
			priorPolicyKey = null;
		}

		internal AsyncPolicyWrap(AsyncPolicy outer, IAsyncPolicy inner)
			: base((ExceptionPredicates)null)
		{
		}

		[DebuggerStepThrough]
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
	public class AsyncPolicyWrap<TResult> : AsyncPolicy<TResult>, IPolicyWrap<TResult>, IPolicyWrap, IsPolicy
	{
		private IAsyncPolicy _outerNonGeneric;

		private IAsyncPolicy _innerNonGeneric;

		private IAsyncPolicy<TResult> _outerGeneric;

		private IAsyncPolicy<TResult> _innerGeneric;

		public IsPolicy Outer => null;

		public IsPolicy Inner => null;

		internal override void SetPolicyContext(Context executionContext, out string priorPolicyWrapKey, out string priorPolicyKey)
		{
			priorPolicyWrapKey = null;
			priorPolicyKey = null;
		}

		internal AsyncPolicyWrap(AsyncPolicy outer, IAsyncPolicy<TResult> inner)
			: base((ExceptionPredicates)null, (ResultPredicates<TResult>)null)
		{
		}

		internal AsyncPolicyWrap(AsyncPolicy<TResult> outer, IAsyncPolicy inner)
			: base((ExceptionPredicates)null, (ResultPredicates<TResult>)null)
		{
		}

		internal AsyncPolicyWrap(AsyncPolicy<TResult> outer, IAsyncPolicy<TResult> inner)
			: base((ExceptionPredicates)null, (ResultPredicates<TResult>)null)
		{
		}

		protected override Task<TResult> ImplementationAsync(Func<Context, CancellationToken, Task<TResult>> action, Context context, CancellationToken cancellationToken, bool continueOnCapturedContext)
		{
			return null;
		}
	}
}
