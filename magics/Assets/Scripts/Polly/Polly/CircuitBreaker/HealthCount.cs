namespace Polly.CircuitBreaker
{
	internal class HealthCount
	{
		public int Successes { get; set; }

		public int Failures { get; set; }

		public int Total => 0;

		public long StartedAt { get; set; }
	}
}
