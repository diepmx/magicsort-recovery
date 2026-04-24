using System;

namespace Polly
{
	public class DelegateResult<TResult>
	{
		public TResult Result { get; }

		public Exception Exception { get; }

		public DelegateResult(TResult result)
		{
		}

		public DelegateResult(Exception exception)
		{
		}
	}
}
