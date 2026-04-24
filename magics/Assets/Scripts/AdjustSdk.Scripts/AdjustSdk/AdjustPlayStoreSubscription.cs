using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace AdjustSdk
{
	public class AdjustPlayStoreSubscription
	{
		private List<string> innerCallbackParameters;

		private List<string> innerPartnerParameters;

		public string Price { get; private set; }

		public string Currency { get; private set; }

		public string ProductId { get; private set; }

		public string OrderId { get; private set; }

		public string Signature { get; private set; }

		public string PurchaseToken { get; private set; }

		public string PurchaseTime { get; set; }

		public ReadOnlyCollection<string> CallbackParameters => null;

		public ReadOnlyCollection<string> PartnerParameters => null;

		public AdjustPlayStoreSubscription(string price, string currency, string productId, string orderId, string signature, string purchaseToken)
		{
		}

		public void AddCallbackParameter(string key, string value)
		{
		}

		public void AddPartnerParameter(string key, string value)
		{
		}
	}
}
