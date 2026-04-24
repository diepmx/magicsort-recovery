namespace Facebook.Unity
{
	public class FriendFinderInviation
	{
		public string Id { get; private set; }

		public string ApplicationId { get; private set; }

		public string ApplicationName { get; private set; }

		public string FromId { get; private set; }

		public string FromName { get; private set; }

		public string ToId { get; private set; }

		public string ToName { get; private set; }

		public string Message { get; private set; }

		public string CreatedTime { get; private set; }

		internal FriendFinderInviation(string id, string applicationId, string applicationName, string fromId, string fromName, string toId, string toName, string message, string createdTime)
		{
		}

		private string sanityCheckParam(string param, string errorMsg)
		{
			return null;
		}
	}
}
