using System;
using UnityEngine.Purchasing.Security;

namespace UnityEngine.Purchasing
{
	public class FakeGooglePlayStoreExtensions : IGooglePlayStoreExtensions, IStoreExtension
	{
		public void UpgradeDowngradeSubscription(string oldSku, string newSku)
		{
		}

		public void UpgradeDowngradeSubscription(string oldSku, string newSku, int desiredProrationMode)
		{
		}

		[Obsolete("Use UpgradeDowngradeSubscription(Product oldProduct, Product newProduct, GooglePlayReplacementMode desiredReplacementMode) instead.")]
		public void UpgradeDowngradeSubscription(string oldSku, string newSku, GooglePlayProrationMode desiredProrationMode)
		{
		}

		public void UpgradeDowngradeSubscription(string oldSku, string newSku, GooglePlayReplacementMode desiredReplacementMode)
		{
		}

		[Obsolete("RestoreTransactions(Action<bool> callback) is deprecated, please use RestoreTransactions(Action<bool, string> callback) instead.")]
		public void RestoreTransactions(Action<bool> callback)
		{
		}

		public void RestoreTransactions(Action<bool, string> callback)
		{
		}

		public void ConfirmSubscriptionPriceChange(string productId, Action<bool> callback)
		{
		}

		public bool IsPurchasedProductDeferred(Product product)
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
	}
}
