using System;
using System.Collections.Generic;
using GoogleMobileAds.Api.Mediation;

namespace GoogleMobileAds.Api
{
	[Serializable]
	public class AdRequest
	{
		public const string TestDeviceSimulator = "SIMULATOR";

		public Dictionary<string, string> CustomTargeting;

		public HashSet<string> Keywords;

		public Dictionary<string, string> Extras;

		public List<MediationExtras> MediationExtras;

		public static string Version { get; private set; }

		static AdRequest()
		{
		}

		public AdRequest()
		{
		}

		public AdRequest(AdRequest request)
		{
		}

		internal static string BuildVersionString(string nativePluginVersion = null)
		{
			return null;
		}
	}
}
