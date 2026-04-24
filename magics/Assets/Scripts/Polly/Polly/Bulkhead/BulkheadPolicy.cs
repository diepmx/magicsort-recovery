using System;
using System.Diagnostics;
using System.Threading;

namespace Polly.Bulkhead
{
	public class BulkheadPolicy : Policy, IBulkheadPolicy, IsPolicy, IDisposable
	{
		private readonly SemaphoreSlim _maxParallelizationSemaphore;

		private readonly SemaphoreSlim _maxQueuedActionsSemaphore;

		private readonly int _maxQueueingActions;

		private readonly Action<Context> _onBulkheadRejected;

		public int BulkheadAvailableCount => 0;

		public int QueueAvailableCount => 0;

		internal BulkheadPolicy(int maxParallelization, int maxQueueingActions, Action<Context> onBulkheadRejected)
			: base((ExceptionPredicates)null)
		{
		}

		[DebuggerStepThrough]
		protected override TResult Implementation<TResult>(Func<Context, CancellationToken, TResult> action, Context context, CancellationToken cancellationToken)
		{
			return default(TResult);
		}

		public void Dispose()
		{
		}
	}
	public class BulkheadPolicy<TResult> : Policy<TResult>, IBulkheadPolicy<TResult>, IBulkheadPolicy, IsPolicy, IDisposable
	{
		private readonly SemaphoreSlim _maxParallelizationSemaphore;

		private readonly SemaphoreSlim _maxQueuedActionsSemaphore;

		private readonly int _maxQueueingActions;

		private readonly Action<Context> _onBulkheadRejected;

		public int BulkheadAvailableCount => 0;

		public int QueueAvailableCount => 0;

		internal BulkheadPolicy(int maxParallelization, int maxQueueingActions, Action<Context> onBulkheadRejected)
			: base((ExceptionPredicates)null, (ResultPredicates<TResult>)null)
		{
		}

		[DebuggerStepThrough]
		protected override TResult Implementation(Func<Context, CancellationToken, TResult> action, Context context, CancellationToken cancellationToken)
		{
			return default(TResult);
		}

		public void Dispose()
		{
		}
	}
}
