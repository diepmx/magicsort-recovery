using System;
using System.Threading;

namespace Polly
{
	public abstract class PolicyBase
	{
		protected string policyKeyInternal;

		internal readonly CancellationToken DefaultCancellationToken;

		internal const bool DefaultContinueOnCapturedContext = false;

		public string PolicyKey => null;

		internal static ArgumentException PolicyKeyMustBeImmutableException => null;

		protected internal ExceptionPredicates ExceptionPredicates { get; }

		internal virtual void SetPolicyContext(Context executionContext, out string priorPolicyWrapKey, out string priorPolicyKey)
		{
			priorPolicyWrapKey = null;
			priorPolicyKey = null;
		}

		internal void RestorePolicyContext(Context executionContext, string priorPolicyWrapKey, string priorPolicyKey)
		{
		}

		internal static ExceptionType GetExceptionType(ExceptionPredicates exceptionPredicates, Exception exception)
		{
			return default(ExceptionType);
		}

		internal PolicyBase(ExceptionPredicates exceptionPredicates)
		{
		}

		protected PolicyBase(PolicyBuilder policyBuilder)
		{
		}
	}
	public abstract class PolicyBase<TResult> : PolicyBase
	{
		protected internal ResultPredicates<TResult> ResultPredicates { get; }

		internal PolicyBase(ExceptionPredicates exceptionPredicates, ResultPredicates<TResult> resultPredicates)
			: base((ExceptionPredicates)null)
		{
		}

		protected PolicyBase(PolicyBuilder<TResult> policyBuilder)
			: base((ExceptionPredicates)null)
		{
		}
	}
}
