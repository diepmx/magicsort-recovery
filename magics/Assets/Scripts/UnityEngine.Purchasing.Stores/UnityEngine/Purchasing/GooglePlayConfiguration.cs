using System;
using UnityEngine.Purchasing.Extension;
using UnityEngine.Purchasing.Interfaces;

namespace UnityEngine.Purchasing
{
	internal class GooglePlayConfiguration : IGooglePlayConfiguration, IStoreConfiguration, IGooglePlayConfigurationInternal
	{
		private Action? m_InitializationConnectionLister;

		private readonly IGooglePlayStoreService m_GooglePlayStoreService;

		private Action<Product>? m_DeferredPurchaseAction;

		private Action<Product>? m_DeferredProrationUpgradeDowngradeSubscriptionAction;

		private Action<int>? m_QueryProductDetailsFailedListener;

		private bool m_FetchPurchasesAtInitialize;

		private bool m_FetchPurchasesExcludeDeferred;

		public GooglePlayConfiguration(IGooglePlayStoreService googlePlayStoreService)
		{
		}

		public void SetServiceDisconnectAtInitializeListener(Action action)
		{
		}

		public void NotifyInitializationConnectionFailed()
		{
		}

		public void SetQueryProductDetailsFailedListener(Action<int> action)
		{
		}

		public void NotifyQueryProductDetailsFailed(int retryCount)
		{
		}

		public void SetDeferredPurchaseListener(Action<Product> action)
		{
		}

		public void NotifyDeferredProrationUpgradeDowngradeSubscription(IStoreCallback? storeCallback, string productId)
		{
		}

		public bool IsFetchPurchasesAtInitializeSkipped()
		{
			return false;
		}

		public bool DoesRetrievePurchasesExcludeDeferred()
		{
			return false;
		}

		public void NotifyDeferredPurchase(IStoreCallback? storeCallback, IGooglePurchase? purchase, string? receipt, string? transactionId)
		{
		}

		public void SetDeferredProrationUpgradeDowngradeSubscriptionListener(Action<Product> action)
		{
		}

		public void SetObfuscatedAccountId(string accountId)
		{
		}

		public void SetObfuscatedProfileId(string? profileId)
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
