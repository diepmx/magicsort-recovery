using System;
using System.Threading;

namespace Polly.CircuitBreaker
{
	internal class CircuitBreakerEngine
	{
		internal static TResult Implementation<TResult>(Func<Context, CancellationToken, TResult> action, Context context, CancellationToken cancellationToken, ExceptionPredicates shouldHandleExceptionPredicates, ResultPredicates<TResult> shouldHandleResultPredicates, ICircuitController<TResult> breakerController)
		{
			return default(TResult);
		}
	}
}
