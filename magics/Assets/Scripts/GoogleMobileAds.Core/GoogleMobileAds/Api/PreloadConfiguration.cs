using System;

namespace GoogleMobileAds.Api
{
	[Serializable]
	public sealed class PreloadConfiguration
	{
		public string AdUnitId;

		public AdFormat Format;

		public AdRequest Request;

		public uint BufferSize;

		public PreloadConfiguration()
		{
		}

		public PreloadConfiguration(PreloadConfiguration configuration)
		{
		}
	}
}
