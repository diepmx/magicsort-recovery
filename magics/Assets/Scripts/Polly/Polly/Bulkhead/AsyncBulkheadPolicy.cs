using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace Polly.Bulkhead
{
	public class AsyncBulkheadPolicy : AsyncPolicy, IBulkheadPolicy, IsPolicy, IDisposable
	{
		private readonly SemaphoreSlim _maxParallelizationSemaphore;

		private readonly SemaphoreSlim _maxQueuedActionsSemaphore;

		private readonly int _maxQueueingActions;

		private Func<Context, Task> _onBulkheadRejectedAsync;

		public int BulkheadAvailableCount => 0;

		public int QueueAvailableCount => 0;

		internal AsyncBulkheadPolicy(int maxParallelization, int maxQueueingActions, Func<Context, Task> onBulkheadRejectedAsync)
			: base((ExceptionPredicates)null)
		{
		}

		[DebuggerStepThrough]
		protected override Task<TResult> ImplementationAsync<TResult>(Func<Context, CancellationToken, Task<TResult>> action, Context context, CancellationToken cancellationToken, bool continueOnCapturedContext)
		{
			return null;
		}

		public void Dispose()
		{
		}
	}
	public class AsyncBulkheadPolicy<TResult> : AsyncPolicy<TResult>, IBulkheadPolicy<TResult>, IBulkheadPolicy, IsPolicy, IDisposable
	{
		private readonly SemaphoreSlim _maxParallelizationSemaphore;

		private readonly SemaphoreSlim _maxQueuedActionsSemaphore;

		private readonly int _maxQueueingActions;

		private Func<Context, Task> _onBulkheadRejectedAsync;

		public int BulkheadAvailableCount => 0;

		public int QueueAvailableCount => 0;

		internal AsyncBulkheadPolicy(int maxParallelization, int maxQueueingActions, Func<Context, Task> onBulkheadRejectedAsync)
			: base((ExceptionPredicates)null, (ResultPredicates<TResult>)null)
		{
		}

		[DebuggerStepThrough]
		protected override Task<TResult> ImplementationAsync(Func<Context, CancellationToken, Task<TResult>> action, Context context, CancellationToken cancellationToken, bool continueOnCapturedContext)
		{
			return null;
		}

		public void Dispose()
		{
		}
	}
}
