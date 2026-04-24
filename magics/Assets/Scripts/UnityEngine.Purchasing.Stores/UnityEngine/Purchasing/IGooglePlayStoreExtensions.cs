using System;
using UnityEngine.Purchasing.Security;

namespace UnityEngine.Purchasing
{
	public interface IGooglePlayStoreExtensions : IStoreExtension
	{
		void UpgradeDowngradeSubscription(string oldSku, string newSku);

		void UpgradeDowngradeSubscription(string oldSku, string newSku, int desiredProrationMode);

		[Obsolete("Use UpgradeDowngradeSubscription(Product oldProduct, Product newProduct, GooglePlayReplacementMode desiredReplacementMode) instead.")]
		void UpgradeDowngradeSubscription(string oldSku, string newSku, GooglePlayProrationMode desiredProrationMode);

		void UpgradeDowngradeSubscription(string oldSku, string newSku, GooglePlayReplacementMode desiredReplacementMode);

		[Obsolete("RestoreTransactions(Action<bool> callback) is deprecated, please use RestoreTransactions(Action<bool, string> callback) instead.")]
		void RestoreTransactions(Action<bool> callback);

		void RestoreTransactions(Action<bool, string> callback);

		[Obsolete("No longer functional. This calls launchPriceChangeConfirmationFlow which was removed from Google Play Billing Library 6.0.0")]
		void ConfirmSubscriptionPriceChange(string productId, Action<bool> callback);

		bool IsPurchasedProductDeferred(Product product);

		GooglePurchaseState GetPurchaseState(Product product);

		string GetObfuscatedAccountId(Product product);

		string GetObfuscatedProfileId(Product product);
	}
}
