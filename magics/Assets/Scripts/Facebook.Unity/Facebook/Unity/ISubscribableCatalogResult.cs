using System.Collections.Generic;

namespace Facebook.Unity
{
	public interface ISubscribableCatalogResult : IResult
	{
		IList<SubscribableProduct> SubscribableProducts { get; }
	}
}
