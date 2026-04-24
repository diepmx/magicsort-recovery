using System;

namespace Modules.Infrastructure.Social
{
	// Token: 0x020000E3 RID: 227
	public static class ReferralErrorCodes
	{
		// Token: 0x04000336 RID: 822
		public const int UnknownError = -1;

		// Token: 0x04000337 RID: 823
		public const int Ok = 0;

		// Token: 0x04000338 RID: 824
		public const int NotEligible = 24;

		// Token: 0x04000339 RID: 825
		public const int CannotReferSelf = 38;

		// Token: 0x0400033A RID: 826
		public const int AlreadyReferred = 39;

		// Token: 0x0400033B RID: 827
		public const int ReferrerNotFound = 40;

		// Token: 0x0400033C RID: 828
		public const int ReferralAlreadyEarned = 41;

		// Token: 0x0400033D RID: 829
		public const int ReferralAlreadyClaimed = 42;

		// Token: 0x0400033E RID: 830
		public const int NoRewardsToClaim = 43;
	}
}
