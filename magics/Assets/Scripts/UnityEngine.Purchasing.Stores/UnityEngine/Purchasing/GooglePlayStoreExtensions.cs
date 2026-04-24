using System;
using UnityEngine.Purchasing.Extension;
using UnityEngine.Purchasing.Interfaces;
using UnityEngine.Purchasing.Security;
using UnityEngine.Purchasing.Telemetry;

namespace UnityEngine.Purchasing
{
	internal class GooglePlayStoreExtensions : IGooglePlayStoreExtensions, IStoreExtension, IGooglePlayStoreExtensionsInternal
	{
		private readonly IGooglePlayStoreService m_GooglePlayStoreService;

		private readonly IGooglePurchaseStateEnumProvider m_GooglePurchaseStateEnumProvider;

		private readonly ITelemetryDiagnostics m_TelemetryDiagnostics;

		private readonly ILogger m_Logger;

		private IStoreCallback? m_StoreCallback;

		private readonly Action<Product>? m_DeferredPurchaseAction;

		private readonly Action<Product>? m_DeferredProrationUpgradeDowngradeSubscriptionAction;

		internal GooglePlayStoreExtensions(IGooglePlayStoreService googlePlayStoreService, IGooglePurchaseStateEnumProvider googlePurchaseStateEnumProvider, ILogger logger, ITelemetryDiagnostics telemetryDiagnostics)
		{
		}

		public void UpgradeDowngradeSubscription(string oldSku, string newSku)
		{
		}

		public void UpgradeDowngradeSubscription(string oldSku, string newSku, int desiredProrationMode)
		{
		}

		public void UpgradeDowngradeSubscription(string oldSku, string newSku, GooglePlayProrationMode desiredProrationMode)
		{
		}

		public virtual void UpgradeDowngradeSubscription(string oldSku, string newSku, GooglePlayReplacementMode desiredReplacementMode)
		{
		}

		[Obsolete("RestoreTransactions(Action<bool> callback) is deprecated, please use RestoreTransactions(Action<bool, string> callback) instead.")]
		public virtual void RestoreTransactions(Action<bool>? callback)
		{
		}

		public virtual void RestoreTransactions(Action<bool, string?>? callback)
		{
		}

		public void ConfirmSubscriptionPriceChange(string productId, Action<bool> callback)
		{
		}

		public void SetStoreCallback(IStoreCallback storeCallback)
		{
		}

		public bool IsPurchasedProductDeferred(Product product)
		{
			return false;
		}

		private bool TryIsPurchasedProductDeferred(Product product)
		{
			return false;
		}

		public GooglePurchaseState GetPurchaseState(Product product)
		{
			return default(GooglePurchaseState);
		}

		public string GetObfuscatedAccountId(Product product)
		{
			return null;
		}

		public string GetObfuscatedProfileId(Product product)
		{
			return null;
		}

		private IGooglePurchase GooglePurchaseFromProduct(Product product)
		{
			return null;
		}
	}
}
