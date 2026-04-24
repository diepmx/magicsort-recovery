using System;

namespace UnityEngine.Purchasing
{
	[Obsolete("UDP support will be removed in the next major update of In-App Purchasing. Right now, the UDP SDK will still function normally in tandem with IAP.")]
	public class FakeUDPExtension : IUDPExtensions, IStoreExtension
	{
		public object GetUserInfo()
		{
			return null;
		}

		public string GetLastInitializationError()
		{
			return null;
		}

		public string GetLastPurchaseError()
		{
			return null;
		}

		public void EnableDebugLog(bool enable)
		{
		}

		public void RegisterPurchaseDeferredListener(Action<Product> action)
		{
		}
	}
}
