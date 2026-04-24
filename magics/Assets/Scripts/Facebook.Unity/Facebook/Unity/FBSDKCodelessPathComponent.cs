using System.Collections.Generic;

namespace Facebook.Unity
{
	public class FBSDKCodelessPathComponent
	{
		public string className { get; set; }

		public string text { get; set; }

		public string hint { get; set; }

		public string desc { get; set; }

		public string tag { get; set; }

		public long index { get; set; }

		public long section { get; set; }

		public long row { get; set; }

		public long matchBitmask { get; set; }

		public FBSDKCodelessPathComponent(Dictionary<string, object> dict)
		{
		}
	}
}
