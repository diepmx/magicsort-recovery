using System;
using System.Diagnostics;
using System.Threading;

namespace Polly.Wrap
{
	public class PolicyWrap : Policy, IPolicyWrap, IsPolicy
	{
		private ISyncPolicy _outer;

		private ISyncPolicy _inner;

		public IsPolicy Outer => null;

		public IsPolicy Inner => null;

		internal override void SetPolicyContext(Context executionContext, out string priorPolicyWrapKey, out string priorPolicyKey)
		{
			priorPolicyWrapKey = null;
			priorPolicyKey = null;
		}

		internal PolicyWrap(Policy outer, ISyncPolicy inner)
			: base((ExceptionPredicates)null)
		{
		}

		[DebuggerStepThrough]
		protected override void Implementation(Action<Context, CancellationToken> action, Context context, CancellationToken cancellationToken)
		{
		}

		[DebuggerStepThrough]
		protected override TResult Implementation<TResult>(Func<Context, CancellationToken, TResult> action, Context context, CancellationToken cancellationToken)
		{
			return default(TResult);
		}
	}
	public class PolicyWrap<TResult> : Policy<TResult>, IPolicyWrap<TResult>, IPolicyWrap, IsPolicy
	{
		private ISyncPolicy _outerNonGeneric;

		private ISyncPolicy _innerNonGeneric;

		private ISyncPolicy<TResult> _outerGeneric;

		private ISyncPolicy<TResult> _innerGeneric;

		public IsPolicy Outer => null;

		public IsPolicy Inner => null;

		internal override void SetPolicyContext(Context executionContext, out string priorPolicyWrapKey, out string priorPolicyKey)
		{
			priorPolicyWrapKey = null;
			priorPolicyKey = null;
		}

		internal PolicyWrap(Policy outer, ISyncPolicy<TResult> inner)
			: base((ExceptionPredicates)null, (ResultPredicates<TResult>)null)
		{
		}

		internal PolicyWrap(Policy<TResult> outer, ISyncPolicy inner)
			: base((ExceptionPredicates)null, (ResultPredicates<TResult>)null)
		{
		}

		internal PolicyWrap(Policy<TResult> outer, ISyncPolicy<TResult> inner)
			: base((ExceptionPredicates)null, (ResultPredicates<TResult>)null)
		{
		}

		protected override TResult Implementation(Func<Context, CancellationToken, TResult> action, Context context, CancellationToken cancellationToken)
		{
			return default(TResult);
		}
	}
}
