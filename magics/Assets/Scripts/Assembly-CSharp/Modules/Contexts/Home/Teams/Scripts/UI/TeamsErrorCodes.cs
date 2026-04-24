using System;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000521 RID: 1313
	public static class TeamsErrorCodes
	{
		// Token: 0x0400152A RID: 5418
		public const int UnknownError = -1;

		// Token: 0x0400152B RID: 5419
		public const int Ok = 0;

		// Token: 0x0400152C RID: 5420
		public const int DataNotFound = 1;

		// Token: 0x0400152D RID: 5421
		public const int InternalError = 2;

		// Token: 0x0400152E RID: 5422
		public const int UnauthorizedRequest = 3;

		// Token: 0x0400152F RID: 5423
		public const int BadRequest = 4;

		// Token: 0x04001530 RID: 5424
		public const int LevelRequirementNotMet = 5;

		// Token: 0x04001531 RID: 5425
		public const int UserAlreadyInTeam = 6;

		// Token: 0x04001532 RID: 5426
		public const int UserBannedFromThisTeam = 7;

		// Token: 0x04001533 RID: 5427
		public const int TeamClosed = 8;

		// Token: 0x04001534 RID: 5428
		public const int TeamOpen = 9;

		// Token: 0x04001535 RID: 5429
		public const int TeamFull = 10;

		// Token: 0x04001536 RID: 5430
		public const int TeamNameInvalid = 11;

		// Token: 0x04001537 RID: 5431
		public const int TeamNotFound = 12;

		// Token: 0x04001538 RID: 5432
		public const int UserNotMemberOfTeam = 13;

		// Token: 0x04001539 RID: 5433
		public const int UserNotTeamMember = 14;

		// Token: 0x0400153A RID: 5434
		public const int UserNotEligibileForThisOperation = 15;

		// Token: 0x0400153B RID: 5435
		public const int HelpRequestInCooldown = 16;

		// Token: 0x0400153C RID: 5436
		public const int HelpLimitReached = 17;
	}
}
