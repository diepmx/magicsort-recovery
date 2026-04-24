using System;

namespace Polly.CircuitBreaker
{
	internal class SingleHealthMetrics : IHealthMetrics
	{
		private readonly long _samplingDuration;

		private HealthCount _current;

		public SingleHealthMetrics(TimeSpan samplingDuration)
		{
		}

		public void IncrementSuccess_NeedsLock()
		{
		}

		public void IncrementFailure_NeedsLock()
		{
		}

		public void Reset_NeedsLock()
		{
		}

		public HealthCount GetHealthCount_NeedsLock()
		{
			return null;
		}

		private void ActualiseCurrentMetric_NeedsLock()
		{
		}
	}
}
