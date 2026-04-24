using System;
using System.Collections.Generic;

namespace Polly.CircuitBreaker
{
	internal class RollingHealthMetrics : IHealthMetrics
	{
		private readonly long _samplingDuration;

		private readonly long _windowDuration;

		private readonly Queue<HealthCount> _windows;

		private HealthCount _currentWindow;

		public RollingHealthMetrics(TimeSpan samplingDuration, short numberOfWindows)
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
