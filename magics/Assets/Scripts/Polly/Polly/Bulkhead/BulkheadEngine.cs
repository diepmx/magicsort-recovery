using System;
using System.Threading;

namespace Polly.Bulkhead
{
	internal static class BulkheadEngine
	{
		internal static TResult Implementation<TResult>(Func<Context, CancellationToken, TResult> action, Context context, Action<Context> onBulkheadRejected, SemaphoreSlim maxParallelizationSemaphore, SemaphoreSlim maxQueuedActionsSemaphore, CancellationToken cancellationToken)
		{
			return default(TResult);
		}
	}
}
