using System.Collections.Generic;
using GoogleMobileAds.Common;

namespace GoogleMobileAds.Api
{
	public class AdapterResponseInfo
	{
		private IAdapterResponseInfoClient _client;

		public string AdapterClassName => null;

		public string AdSourceId => null;

		public string AdSourceName => null;

		public string AdSourceInstanceId => null;

		public string AdSourceInstanceName => null;

		public Dictionary<string, string> AdUnitMapping => null;

		public AdError AdError => null;

		public long LatencyMillis => 0L;

		public AdapterResponseInfo(IAdapterResponseInfoClient client)
		{
		}

		public override string ToString()
		{
			return null;
		}
	}
}
