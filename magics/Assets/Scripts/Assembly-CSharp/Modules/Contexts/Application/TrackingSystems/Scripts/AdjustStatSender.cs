using System;
using Modules.Contexts.Application.IAP.Scripts;

namespace Modules.Contexts.Application.TrackingSystems.Scripts
{
	// Token: 0x02000B5A RID: 2906
	public class AdjustStatSender
	{
		// Token: 0x060063E7 RID: 25575 RVA: 0x00020820 File Offset: 0x0001EA20
		public AdjustStatSender(AdjustStatModelService adjustStatModelService, IAPService iapService)
		{
		}

		// Token: 0x060063E8 RID: 25576 RVA: 0x00020828 File Offset: 0x0001EA28
		public void SendLevelStart1Event()
		{
		}

		// Token: 0x060063E9 RID: 25577 RVA: 0x0002082A File Offset: 0x0001EA2A
		public void TrySendLevelReachedStat(int level)
		{
		}

		// Token: 0x060063EA RID: 25578 RVA: 0x0002082C File Offset: 0x0001EA2C
		public void SendIAPStat(string id)
		{
		}

		// Token: 0x060063EB RID: 25579 RVA: 0x0002082E File Offset: 0x0001EA2E
		public void SendCoinSpendEvent()
		{
		}

		// Token: 0x040039C1 RID: 14785
		private AdjustStatModelService _adjustStatModelService;

		// Token: 0x040039C2 RID: 14786
		private IAPService _iapService;
	}
}
