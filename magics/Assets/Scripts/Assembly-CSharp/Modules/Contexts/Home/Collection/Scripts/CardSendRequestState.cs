using System;

namespace Modules.Contexts.Home.Collection.Scripts
{
	// Token: 0x02000A81 RID: 2689
	public enum CardSendRequestState
	{
		// Token: 0x04003444 RID: 13380
		SendActive,
		// Token: 0x04003445 RID: 13381
		SendNotActiveDailyLimit,
		// Token: 0x04003446 RID: 13382
		SendNotActiveNoDuplicate,
		// Token: 0x04003447 RID: 13383
		SendNotActiveGoldCard,
		// Token: 0x04003448 RID: 13384
		RequestActive,
		// Token: 0x04003449 RID: 13385
		RequestNotActiveDailyLimit,
		// Token: 0x0400344A RID: 13386
		RequestNotActiveGoldCard,
		// Token: 0x0400344B RID: 13387
		TeamsNotEnabled
	}
}
