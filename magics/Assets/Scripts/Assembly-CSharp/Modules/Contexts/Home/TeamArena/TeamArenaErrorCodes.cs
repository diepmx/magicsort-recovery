using System;

namespace Modules.Contexts.Home.TeamArena
{
	// Token: 0x020005DE RID: 1502
	public static class TeamArenaErrorCodes
	{
		// Token: 0x04001942 RID: 6466
		public const int UnknownError = -1;

		// Token: 0x04001943 RID: 6467
		public const int Ok = 0;

		// Token: 0x04001944 RID: 6468
		public const int UserNotMemberOfTeam = 13;

		// Token: 0x04001945 RID: 6469
		public const int UserNotTeamMember = 14;

		// Token: 0x04001946 RID: 6470
		public const int NotJoinedEvent = 24;

		// Token: 0x04001947 RID: 6471
		public const int InsufficientMemberCountToJoinEvent = 27;
	}
}
