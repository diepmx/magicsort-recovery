using System.Collections.Generic;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing
{
	public class AmazonAppStoreStoreExtensions : IAmazonExtensions, IStoreExtension, IAmazonConfiguration, IStoreConfiguration
	{
		private readonly AndroidJavaObject android;

		public string amazonUserId => null;

		public AmazonAppStoreStoreExtensions(AndroidJavaObject a)
		{
		}

		public void WriteSandboxJSON(HashSet<ProductDefinition> products)
		{
		}

		public void NotifyUnableToFulfillUnavailableProduct(string transactionID)
		{
		}
	}
}
