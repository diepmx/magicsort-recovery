using System;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing
{
	public interface IGooglePlayConfiguration : IStoreConfiguration
	{
		void SetServiceDisconnectAtInitializeListener(Action action);

		void SetQueryProductDetailsFailedListener(Action<int> action);

		void SetDeferredPurchaseListener(Action<Product> action);

		void SetDeferredProrationUpgradeDowngradeSubscriptionListener(Action<Product> action);

		void SetMaxConnectionAttempts(int maxConnectionAttempts);

		void SetObfuscatedAccountId(string accountId);

		void SetObfuscatedProfileId(string profileId);

		void SetFetchPurchasesAtInitialize(bool enable);

		void SetFetchPurchasesExcludeDeferred(bool exclude);
	}
}
