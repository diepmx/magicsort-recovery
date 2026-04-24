using System;

namespace Polly.CircuitBreaker
{
	public class BrokenCircuitException : ExecutionRejectedException
	{
		public BrokenCircuitException()
		{
		}

		public BrokenCircuitException(string message)
		{
		}

		public BrokenCircuitException(string message, Exception inner)
		{
		}
	}
	public class BrokenCircuitException<TResult> : BrokenCircuitException
	{
		private readonly TResult result;

		public TResult Result => default(TResult);

		public BrokenCircuitException(TResult result)
		{
		}

		public BrokenCircuitException(string message, TResult result)
		{
		}
	}
}
