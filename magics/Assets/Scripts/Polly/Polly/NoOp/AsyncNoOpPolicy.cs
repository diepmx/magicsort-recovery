using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace Polly.NoOp
{
	public class AsyncNoOpPolicy : AsyncPolicy, INoOpPolicy, IsPolicy
	{
		internal AsyncNoOpPolicy()
			: base((ExceptionPredicates)null)
		{
		}

		[DebuggerStepThrough]
		protected override Task<TResult> ImplementationAsync<TResult>(Func<Context, CancellationToken, Task<TResult>> action, Context context, CancellationToken cancellationToken, bool continueOnCapturedContext)
		{
			return null;
		}
	}
	public class AsyncNoOpPolicy<TResult> : AsyncPolicy<TResult>, INoOpPolicy<TResult>, INoOpPolicy, IsPolicy
	{
		internal AsyncNoOpPolicy()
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
