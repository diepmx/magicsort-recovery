using System;
using System.Diagnostics;
using System.Threading;
using Polly.Utilities;

namespace Polly.CircuitBreaker
{
	public class CircuitBreakerPolicy : Policy, ICircuitBreakerPolicy, IsPolicy
	{
		internal readonly ICircuitController<EmptyStruct> _breakerController;

		public CircuitState CircuitState => default(CircuitState);

		public Exception LastException => null;

		internal CircuitBreakerPolicy(PolicyBuilder policyBuilder, ICircuitController<EmptyStruct> breakerController)
			: base((ExceptionPredicates)null)
		{
		}

		public void Isolate()
		{
		}

		public void Reset()
		{
		}

		[DebuggerStepThrough]
		protected override TResult Implementation<TResult>(Func<Context, CancellationToken, TResult> action, Context context, CancellationToken cancellationToken)
		{
			return default(TResult);
		}
	}
	public class CircuitBreakerPolicy<TResult> : Policy<TResult>, ICircuitBreakerPolicy<TResult>, ICircuitBreakerPolicy, IsPolicy
	{
		internal readonly ICircuitController<TResult> _breakerController;

		public CircuitState CircuitState => default(CircuitState);

		public Exception LastException => null;

		public TResult LastHandledResult => default(TResult);

		internal CircuitBreakerPolicy(PolicyBuilder<TResult> policyBuilder, ICircuitController<TResult> breakerController)
			: base((ExceptionPredicates)null, (ResultPredicates<TResult>)null)
		{
		}

		public void Isolate()
		{
		}

		public void Reset()
		{
		}

		[DebuggerStepThrough]
		protected override TResult Implementation(Func<Context, CancellationToken, TResult> action, Context context, CancellationToken cancellationToken)
		{
			return default(TResult);
		}
	}
}
