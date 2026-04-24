using System;
using UnityEngine;

namespace GoogleMobileAds.Api
{
	[Serializable]
	public class NativeTemplateTextStyle
	{
		public Color BackgroundColor { get; set; }

		public Color TextColor { get; set; }

		public int FontSize { get; set; }

		public NativeTemplateFontStyle Style { get; set; }
	}
}
