using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing
{
	internal class UDPImpl : JSONStore, IUDPExtensions, IStoreExtension
	{
		private INativeUDPStore m_Bindings;

		private object m_UserInfo;

		private string m_LastInitError;

		private const string k_Unknown = "Unknown";

		private bool m_Initialized;

		private const int PURCHASE_PENDING_CODE = -303;

		private Action<Product> m_DeferredCallback;

		private const string k_Errorcode = "errorCode";

		public void SetNativeStore(INativeUDPStore nativeUdpStore)
		{
		}

		public override void Initialize(IStoreCallback callback)
		{
		}

		public override void RetrieveProducts(ReadOnlyCollection<ProductDefinition> products)
		{
		}

		public override void Purchase(ProductDefinition product, string developerPayload)
		{
		}

		private void OnPurchaseDeferred(string productId)
		{
		}

		public override void FinishTransaction(ProductDefinition product, string transactionId)
		{
		}

		public string GetLastInitializationError()
		{
			return null;
		}

		public object GetUserInfo()
		{
			return null;
		}

		public void RegisterPurchaseDeferredListener(Action<Product> callback)
		{
		}

		public void EnableDebugLog(bool enable)
		{
		}

		private static void DictionaryToStringProperty(Dictionary<string, object> dic, object info)
		{
		}
	}
}
