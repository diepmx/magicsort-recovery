using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace AdjustSdk
{
	public class AdjustThirdPartySharing
	{
		private List<string> innerGranularOptions;

		private List<string> innerPartnerSharingSettings;

		public bool? IsEnabled { get; private set; }

		public ReadOnlyCollection<string> GranularOptions => null;

		public ReadOnlyCollection<string> PartnerSharingSettings => null;

		public AdjustThirdPartySharing(bool? isEnabled)
		{
		}

		public void AddGranularOption(string partnerName, string key, string value)
		{
		}

		public void AddPartnerSharingSetting(string partnerName, string key, bool value)
		{
		}
	}
}
