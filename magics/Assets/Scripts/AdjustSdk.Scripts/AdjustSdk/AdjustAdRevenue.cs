using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace AdjustSdk
{
	public class AdjustAdRevenue
	{
		private List<string> innerCallbackParameters;

		private List<string> innerPartnerParameters;

		public string Source { get; private set; }

		public double? Revenue { get; private set; }

		public string Currency { get; private set; }

		public int? AdImpressionsCount { get; set; }

		public string AdRevenueNetwork { get; set; }

		public string AdRevenueUnit { get; set; }

		public string AdRevenuePlacement { get; set; }

		public ReadOnlyCollection<string> CallbackParameters => null;

		public ReadOnlyCollection<string> PartnerParameters => null;

		public AdjustAdRevenue(string source)
		{
		}

		public void SetRevenue(double revenue, string currency)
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
