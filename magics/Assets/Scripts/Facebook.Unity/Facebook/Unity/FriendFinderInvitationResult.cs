using System.Collections.Generic;

namespace Facebook.Unity
{
	internal class FriendFinderInvitationResult : ResultBase, IFriendFinderInvitationResult, IResult
	{
		public const string InvitationsKey = "friends_invitations";

		public IList<FriendFinderInviation> Invitations { get; private set; }

		internal FriendFinderInvitationResult(ResultContainer resultContainer)
			: base(null)
		{
		}
	}
}
