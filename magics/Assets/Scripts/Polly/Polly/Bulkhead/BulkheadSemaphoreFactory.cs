using System.Threading;

namespace Polly.Bulkhead
{
	internal static class BulkheadSemaphoreFactory
	{
		public static (SemaphoreSlim, SemaphoreSlim) CreateBulkheadSemaphores(int maxParallelization, int maxQueueingActions)
		{
			return default((SemaphoreSlim, SemaphoreSlim));
		}
	}
}
