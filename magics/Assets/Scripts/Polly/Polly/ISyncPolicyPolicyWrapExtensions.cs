using Polly.Wrap;

namespace Polly
{
	public static class ISyncPolicyPolicyWrapExtensions
	{
		public static PolicyWrap Wrap(this ISyncPolicy outerPolicy, ISyncPolicy innerPolicy)
		{
			return null;
		}

		public static PolicyWrap<TResult> Wrap<TResult>(this ISyncPolicy outerPolicy, ISyncPolicy<TResult> innerPolicy)
		{
			return null;
		}

		public static PolicyWrap<TResult> Wrap<TResult>(this ISyncPolicy<TResult> outerPolicy, ISyncPolicy innerPolicy)
		{
			return null;
		}

		public static PolicyWrap<TResult> Wrap<TResult>(this ISyncPolicy<TResult> outerPolicy, ISyncPolicy<TResult> innerPolicy)
		{
			return null;
		}
	}
}
