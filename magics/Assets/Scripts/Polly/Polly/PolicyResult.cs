using System;

namespace Polly
{
	public class PolicyResult
	{
		public OutcomeType Outcome { get; }

		public Exception FinalException { get; }

		public ExceptionType? ExceptionType { get; }

		public Context Context { get; }

		internal PolicyResult(OutcomeType outcome, Exception finalException, ExceptionType? exceptionType, Context context)
		{
		}

		public static PolicyResult Successful(Context context)
		{
			return null;
		}

		public static PolicyResult Failure(Exception exception, ExceptionType exceptionType, Context context)
		{
			return null;
		}
	}
	public class PolicyResult<TResult>
	{
		public OutcomeType Outcome { get; }

		public Exception FinalException { get; }

		public ExceptionType? ExceptionType { get; }

		public TResult Result { get; }

		public TResult FinalHandledResult { get; }

		public FaultType? FaultType { get; }

		public Context Context { get; }

		internal PolicyResult(TResult result, OutcomeType outcome, Exception finalException, ExceptionType? exceptionType, Context context)
		{
		}

		internal PolicyResult(TResult result, OutcomeType outcome, Exception finalException, ExceptionType? exceptionType, TResult finalHandledResult, FaultType? faultType, Context context)
		{
		}

		public static PolicyResult<TResult> Successful(TResult result, Context context)
		{
			return null;
		}

		public static PolicyResult<TResult> Failure(Exception exception, ExceptionType exceptionType, Context context)
		{
			return null;
		}

		public static PolicyResult<TResult> Failure(TResult handledResult, Context context)
		{
			return null;
		}
	}
}
