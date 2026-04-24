using System;
using System.Collections.Generic;

namespace UnityEngine.Purchasing
{
	internal class FakeAppleExtensions : IAppleExtensions, IStoreExtension
	{
		private bool m_FailRefresh;

		public bool simulateAskToBuy { get; set; }

		public void RefreshAppReceipt(Action<string> successCallback, Action<string> errorCallback)
		{
		}

		[Obsolete("RefreshAppReceipt(Action<string> successCallback, Action errorCallback) is deprecated, please use RefreshAppReceipt(Action<string> successCallback, Action<string> errorCallback) instead.")]
		public void RefreshAppReceipt(Action<string> successCallback, Action errorCallback)
		{
		}

		[Obsolete("RestoreTransactions(Action<bool> callback) is deprecated, please use RestoreTransactions(Action<bool, string> callback) instead.")]
		public void RestoreTransactions(Action<bool>? callback)
		{
		}

		public void RestoreTransactions(Action<bool, string?>? callback)
		{
		}

		public void RegisterPurchaseDeferredListener(Action<Product> callback)
		{
		}

		public void FetchStorePromotionOrder(Action<List<Product>> successCallback, Action errorCallback)
		{
		}

		public void SetStorePromotionOrder(List<Product> products)
		{
		}

		public void FetchStorePromotionVisibility(Product product, Action<string, AppleStorePromotionVisibility> successCallback, Action errorCallback)
		{
		}

		public void SetStorePromotionVisibility(Product product, AppleStorePromotionVisibility visible)
		{
		}

		public void SetApplicationUsername(string applicationUsername)
		{
		}

		public string GetTransactionReceiptForProduct(Product product)
		{
			return null;
		}

		public void ContinuePromotionalPurchases()
		{
		}

		public Dictionary<string, string> GetIntroductoryPriceDictionary()
		{
			return null;
		}

		public Dictionary<string, string> GetProductDetails()
		{
			return null;
		}

		public void PresentCodeRedemptionSheet()
		{
		}
	}
}
