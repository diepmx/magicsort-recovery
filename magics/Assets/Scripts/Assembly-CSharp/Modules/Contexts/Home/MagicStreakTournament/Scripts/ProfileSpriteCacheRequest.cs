using System;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts
{
	// Token: 0x02000886 RID: 2182
	public class ProfileSpriteCacheRequest
	{
		// Token: 0x060046B2 RID: 18098 RVA: 0x000171F5 File Offset: 0x000153F5
		public void Reset()
		{
		}

		// Token: 0x0400285C RID: 10332
		public string ImageId;

		// Token: 0x0400285D RID: 10333
		public string ImageUrl;

		// Token: 0x0400285E RID: 10334
		public string PublicId;

		// Token: 0x0400285F RID: 10335
		public bool RequestInProcess;

		// Token: 0x04002860 RID: 10336
		public bool IsLoaded;

		// Token: 0x04002861 RID: 10337
		public bool IsFailed;

		// Token: 0x04002862 RID: 10338
		public int Retries;

		// Token: 0x04002863 RID: 10339
		public ProfileSpriteCacheRequestProviderType? ProviderType;
	}
}
