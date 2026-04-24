using System.Collections.Generic;

namespace Facebook.Unity
{
	public class FBSDKEventBinding
	{
		public string eventName { get; set; }

		public string eventType { get; set; }

		public string appVersion { get; set; }

		public string pathType { get; set; }

		public List<FBSDKCodelessPathComponent> path { get; set; }

		public List<string> parameters { get; set; }

		public FBSDKEventBinding(Dictionary<string, object> dict)
		{
		}
	}
}
