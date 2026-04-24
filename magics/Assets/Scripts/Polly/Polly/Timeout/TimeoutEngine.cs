using System;
using System.Threading;
using System.Threading.Tasks;

namespace Polly.Timeout
{
	internal static class TimeoutEngine
	{
		internal static TResult Implementation<TResult>(Func<Context, CancellationToken, TResult> action, Context context, CancellationToken cancellationToken, Func<Context, TimeSpan> timeoutProvider, TimeoutStrategy timeoutStrategy, Action<Context, TimeSpan, Task, Exception> onTimeout)
		{
			return default(TResult);
		}
	}
}
