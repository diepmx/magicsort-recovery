using System.Collections.Generic;
using GoogleMobileAds.Common;

namespace GoogleMobileAds.Api
{
	public class ResponseInfo
	{
		private IResponseInfoClient _client;

		public ResponseInfo(IResponseInfoClient client)
		{
		}

		public AdapterResponseInfo GetLoadedAdapterResponseInfo()
		{
			return null;
		}

		public List<AdapterResponseInfo> GetAdapterResponses()
		{
			return null;
		}

		public Dictionary<string, string> GetResponseExtras()
		{
			return null;
		}

		public string GetMediationAdapterClassName()
		{
			return null;
		}

		public string GetResponseId()
		{
			return null;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
