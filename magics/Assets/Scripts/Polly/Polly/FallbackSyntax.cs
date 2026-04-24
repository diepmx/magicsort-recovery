using System;
using System.Threading;
using Polly.Fallback;

namespace Polly
{
	public static class FallbackSyntax
	{
		public static FallbackPolicy Fallback(this PolicyBuilder policyBuilder, Action fallbackAction)
		{
			return null;
		}

		public static FallbackPolicy Fallback(this PolicyBuilder policyBuilder, Action<CancellationToken> fallbackAction)
		{
			return null;
		}

		public static FallbackPolicy Fallback(this PolicyBuilder policyBuilder, Action fallbackAction, Action<Exception> onFallback)
		{
			return null;
		}

		public static FallbackPolicy Fallback(this PolicyBuilder policyBuilder, Action<CancellationToken> fallbackAction, Action<Exception> onFallback)
		{
			return null;
		}

		public static FallbackPolicy Fallback(this PolicyBuilder policyBuilder, Action<Context> fallbackAction, Action<Exception, Context> onFallback)
		{
			return null;
		}

		public static FallbackPolicy Fallback(this PolicyBuilder policyBuilder, Action<Context, CancellationToken> fallbackAction, Action<Exception, Context> onFallback)
		{
			return null;
		}

		public static FallbackPolicy Fallback(this PolicyBuilder policyBuilder, Action<Exception, Context, CancellationToken> fallbackAction, Action<Exception, Context> onFallback)
		{
			return null;
		}
	}
}
