using System;

namespace Polly.Bulkhead
{
	public class BulkheadRejectedException : ExecutionRejectedException
	{
		public BulkheadRejectedException()
		{
		}

		public BulkheadRejectedException(string message)
		{
		}

		public BulkheadRejectedException(string message, Exception innerException)
		{
		}
	}
}
