using System;
using Modules.Contexts.Application.Ads.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Application.TrackingSystems.Scripts
{
	// Token: 0x02000B5B RID: 2907
	public class ApplovinStatSender : IService, IInitializable, IDisposable
	{
		// Token: 0x060063EC RID: 25580 RVA: 0x00020830 File Offset: 0x0001EA30
		public ApplovinStatSender(AdService adService)
		{
		}

		// Token: 0x060063ED RID: 25581 RVA: 0x00020838 File Offset: 0x0001EA38
		public void Initialize()
		{
		}

		// Token: 0x060063EE RID: 25582 RVA: 0x0002083A File Offset: 0x0001EA3A
		public void SendLevelStartEvent(int level)
		{
		}

		// Token: 0x060063EF RID: 25583 RVA: 0x0002083C File Offset: 0x0001EA3C
		public void SendLevelCompleteEvent(int level)
		{
		}

		// Token: 0x060063F0 RID: 25584 RVA: 0x0002083E File Offset: 0x0001EA3E
		public void SendUserEarnedCurrencyEvent(int amount)
		{
		}

		// Token: 0x060063F1 RID: 25585 RVA: 0x00020840 File Offset: 0x0001EA40
		public void SendUserSpendCurrencyEvent(int amount)
		{
		}

		// Token: 0x060063F2 RID: 25586 RVA: 0x00020842 File Offset: 0x0001EA42
		public void SendTutorialCompleteEvent()
		{
		}

		// Token: 0x060063F3 RID: 25587 RVA: 0x00020844 File Offset: 0x0001EA44
		public void SendNoMoreLifeEvent()
		{
		}

		// Token: 0x060063F4 RID: 25588 RVA: 0x00020846 File Offset: 0x0001EA46
		public void SendUsedBoostersEvent()
		{
		}

		// Token: 0x060063F5 RID: 25589 RVA: 0x00020848 File Offset: 0x0001EA48
		public void SendShopOpenedEvent()
		{
		}

		// Token: 0x060063F6 RID: 25590 RVA: 0x0002084A File Offset: 0x0001EA4A
		public void Dispose()
		{
		}

		// Token: 0x040039C3 RID: 14787
		private AdService _adService;
	}
}
