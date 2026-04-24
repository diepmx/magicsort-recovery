using System;
using System.Collections.Generic;

namespace UnityEngine.Purchasing.Extension
{
	public interface IStoreCallback
	{
		ProductCollection products { get; }

		bool useTransactionLog { get; set; }

		[Obsolete]
		void OnSetupFailed(InitializationFailureReason reason);

		void OnSetupFailed(InitializationFailureReason reason, string message);

		void OnProductsRetrieved(List<ProductDescription> products);

		void OnPurchaseSucceeded(string storeSpecificId, string receipt, string transactionIdentifier);

		void OnAllPurchasesRetrieved(List<Product> purchasedProducts);

		void OnPurchaseFailed(PurchaseFailureDescription desc);
	}
}
