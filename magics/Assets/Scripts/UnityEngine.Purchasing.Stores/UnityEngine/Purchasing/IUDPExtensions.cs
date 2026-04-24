using System;

namespace UnityEngine.Purchasing
{
	[Obsolete("UDP support will be removed in the next major update of In-App Purchasing. Right now, the UDP SDK will still function normally in tandem with IAP.")]
	public interface IUDPExtensions : IStoreExtension
	{
		object GetUserInfo();

		string GetLastInitializationError();

		void EnableDebugLog(bool enable);

		void RegisterPurchaseDeferredListener(Action<Product> action);
	}
}
