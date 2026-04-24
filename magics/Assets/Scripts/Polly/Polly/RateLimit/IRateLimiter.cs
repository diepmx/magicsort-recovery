using System;

namespace Polly.RateLimit
{
	internal interface IRateLimiter
	{
		(bool, TimeSpan) PermitExecution();
	}
}
