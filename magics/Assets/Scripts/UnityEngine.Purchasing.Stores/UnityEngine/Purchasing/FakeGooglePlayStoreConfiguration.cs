using System;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing
{
	public class FakeGooglePlayStoreConfiguration : IGooglePlayConfiguration, IStoreConfiguration
	{
		public void SetServiceDisconnectAtInitializeListener(Action action)
		{
		}

		public void SetQueryProductDetailsFailedListener(Action<int> action)
		{
		}

		public void SetDeferredPurchaseListener(Action<Product> action)
		{
		}

		public void SetDeferredProrationUpgradeDowngradeSubscriptionListener(Action<Product> action)
		{
		}

		public void SetObfuscatedAccountId(string accountId)
		{
		}

		public void SetObfuscatedProfileId(string profileId)
		{
		}

		public void SetFetchPurchasesAtInitialize(bool enable)
		{
		}

		public void SetFetchPurchasesExcludeDeferred(bool exclude)
		{
		}

		public void SetMaxConnectionAttempts(int maxConnectionAttempts)
		{
		}
	}
}
