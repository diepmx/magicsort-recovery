using System;
using System.Collections.Generic;

namespace UnityEngine.Purchasing
{
	public interface IAppleExtensions : IStoreExtension
	{
		bool simulateAskToBuy { get; set; }

		void RefreshAppReceipt(Action<string> successCallback, Action<string> errorCallback);

		[Obsolete("RefreshAppReceipt(Action<string> successCallback, Action errorCallback) is deprecated, please use RefreshAppReceipt(Action<string> successCallback, Action<string> errorCallback) instead.")]
		void RefreshAppReceipt(Action<string> successCallback, Action errorCallback);

		string GetTransactionReceiptForProduct(Product product);

		[Obsolete("RestoreTransactions(Action<bool> callback) is deprecated, please use RestoreTransactions(Action<bool, string> callback) instead.")]
		void RestoreTransactions(Action<bool> callback);

		void RestoreTransactions(Action<bool, string> callback);

		void RegisterPurchaseDeferredListener(Action<Product> callback);

		void SetApplicationUsername(string applicationUsername);

		void FetchStorePromotionOrder(Action<List<Product>> successCallback, Action errorCallback);

		void SetStorePromotionOrder(List<Product> products);

		void FetchStorePromotionVisibility(Product product, Action<string, AppleStorePromotionVisibility> successCallback, Action errorCallback);

		void SetStorePromotionVisibility(Product product, AppleStorePromotionVisibility visible);

		void ContinuePromotionalPurchases();

		Dictionary<string, string> GetIntroductoryPriceDictionary();

		Dictionary<string, string> GetProductDetails();

		void PresentCodeRedemptionSheet();
	}
}
