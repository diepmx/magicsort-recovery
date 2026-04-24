namespace UnityEngine.Purchasing
{
	internal class iOSStoreBindings : INativeAppleStore, INativeStore
	{
		public string appReceipt => null;

		public double appReceiptModificationDate => 0.0;

		public bool canMakePayments => false;

		public bool simulateAskToBuy
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public void SetUnityPurchasingCallback(UnityPurchasingCallback AsyncCallback)
		{
		}

		public void RestoreTransactions()
		{
		}

		public void RefreshAppReceipt()
		{
		}

		public void AddTransactionObserver()
		{
		}

		public void SetApplicationUsername(string applicationUsername)
		{
		}

		public void RetrieveProducts(string json)
		{
		}

		public void Purchase(string productJSON, string developerPayload)
		{
		}

		public void FinishTransaction(string productJSON, string transactionID)
		{
		}

		public void FetchStorePromotionOrder()
		{
		}

		public void SetStorePromotionOrder(string json)
		{
		}

		public void FetchStorePromotionVisibility(string productId)
		{
		}

		public void SetStorePromotionVisibility(string productId, string visibility)
		{
		}

		public string GetTransactionReceiptForProductId(string productId)
		{
			return null;
		}

		public void InterceptPromotionalPurchases()
		{
		}

		public void ContinuePromotionalPurchases()
		{
		}

		public void PresentCodeRedemptionSheet()
		{
		}
	}
}
