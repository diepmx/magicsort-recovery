using System;

namespace Polly.CircuitBreaker
{
	internal class AdvancedCircuitController<TResult> : CircuitStateController<TResult>
	{
		private const short NumberOfWindows = 10;

		internal static readonly long ResolutionOfCircuitTimer;

		private readonly IHealthMetrics _metrics;

		private readonly double _failureThreshold;

		private readonly int _minimumThroughput;

		public AdvancedCircuitController(double failureThreshold, TimeSpan samplingDuration, int minimumThroughput, TimeSpan durationOfBreak, Action<DelegateResult<TResult>, CircuitState, TimeSpan, Context> onBreak, Action<Context> onReset, Action onHalfOpen)
			: base(default(TimeSpan), (Action<DelegateResult<TResult>, CircuitState, TimeSpan, Context>)null, (Action<Context>)null, (Action)null)
		{
		}

		public override void OnCircuitReset(Context context)
		{
		}

		public override void OnActionSuccess(Context context)
		{
		}

		public override void OnActionFailure(DelegateResult<TResult> outcome, Context context)
		{
		}
	}
}
