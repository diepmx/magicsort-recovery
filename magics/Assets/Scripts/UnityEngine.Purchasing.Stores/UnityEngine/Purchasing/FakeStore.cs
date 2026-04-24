using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing
{
	internal class FakeStore : JSONStore, IFakeExtensions, IStoreExtension, INativeStore
	{
		protected enum DialogType
		{
			Purchase = 0,
			RetrieveProducts = 1
		}

		public const string Name = "fake";

		private IStoreCallback m_Biller;

		private readonly List<string> m_PurchasedProducts;

		public bool purchaseCalled;

		public bool restoreCalled;

		public FakeStoreUIMode UIMode;

		public string unavailableProductId { get; set; }

		public override void Initialize(IStoreCallback biller)
		{
		}

		public void RetrieveProducts(string json)
		{
		}

		public void StoreRetrieveProducts(ReadOnlyCollection<ProductDefinition> productDefinitions)
		{
		}

		public void Purchase(string productJSON, string developerPayload)
		{
		}

		private void FakePurchase(ProductDefinition product, string developerPayload)
		{
		}

		public void RestoreTransactions(Action<bool, string> callback)
		{
		}

		public void FinishTransaction(string productJSON, string transactionID)
		{
		}

		public override void FinishTransaction(ProductDefinition product, string transactionId)
		{
		}

		public void RegisterPurchaseForRestore(string productId)
		{
		}

		protected virtual bool StartUI<T>(object model, DialogType dialogType, Action<bool, T> callback)
		{
			return false;
		}
	}
}
