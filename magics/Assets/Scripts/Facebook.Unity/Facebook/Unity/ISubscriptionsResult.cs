using System.Collections.Generic;

namespace Facebook.Unity
{
	public interface ISubscriptionsResult : IResult
	{
		IList<Subscription> Subscriptions { get; }
	}
}
