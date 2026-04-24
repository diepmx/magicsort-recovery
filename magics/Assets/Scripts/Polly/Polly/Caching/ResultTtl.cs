using System;

namespace Polly.Caching
{
	public class ResultTtl<TResult> : ITtlStrategy<TResult>
	{
		private readonly Func<Context, TResult, Ttl> _ttlFunc;

		public ResultTtl(Func<TResult, Ttl> ttlFunc)
		{
		}

		public ResultTtl(Func<Context, TResult, Ttl> ttlFunc)
		{
		}

		public Ttl GetTtl(Context context, TResult result)
		{
			return default(Ttl);
		}
	}
}
