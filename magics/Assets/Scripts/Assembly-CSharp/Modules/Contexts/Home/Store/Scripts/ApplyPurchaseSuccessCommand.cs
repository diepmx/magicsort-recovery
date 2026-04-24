using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.Application.IAP.Scripts;
using Modules.Contexts.Application.Inventory.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.Store.Scripts
{
	// Token: 0x02000619 RID: 1561
	public class ApplyPurchaseSuccessCommand : ICommand
	{
		// Token: 0x1700082A RID: 2090
		// (get) Token: 0x06002EE2 RID: 12002 RVA: 0x0000F7A7 File Offset: 0x0000D9A7
		// (set) Token: 0x06002EE3 RID: 12003 RVA: 0x0000F7AF File Offset: 0x0000D9AF
		public string ProductId { get; set; }

		// Token: 0x1700082B RID: 2091
		// (get) Token: 0x06002EE4 RID: 12004 RVA: 0x0000F7B8 File Offset: 0x0000D9B8
		// (set) Token: 0x06002EE5 RID: 12005 RVA: 0x0000F7C0 File Offset: 0x0000D9C0
		public IAPOrigin IAPOrigin { get; set; }

		// Token: 0x1700082C RID: 2092
		// (get) Token: 0x06002EE6 RID: 12006 RVA: 0x0000F7C9 File Offset: 0x0000D9C9
		// (set) Token: 0x06002EE7 RID: 12007 RVA: 0x0000F7D1 File Offset: 0x0000D9D1
		public IAPReason IAPReason { get; set; }

		// Token: 0x1700082D RID: 2093
		// (get) Token: 0x06002EE8 RID: 12008 RVA: 0x0000F7DA File Offset: 0x0000D9DA
		// (set) Token: 0x06002EE9 RID: 12009 RVA: 0x0000F7E2 File Offset: 0x0000D9E2
		public IAPContext IAPContext { get; set; }

		// Token: 0x1700082E RID: 2094
		// (get) Token: 0x06002EEA RID: 12010 RVA: 0x0000F7EB File Offset: 0x0000D9EB
		// (set) Token: 0x06002EEB RID: 12011 RVA: 0x0000F7F3 File Offset: 0x0000D9F3
		public bool GiveRewardsWithoutAnimation { get; set; }

		// Token: 0x1700082F RID: 2095
		// (get) Token: 0x06002EEC RID: 12012 RVA: 0x0000F7FC File Offset: 0x0000D9FC
		// (set) Token: 0x06002EED RID: 12013 RVA: 0x0000F804 File Offset: 0x0000DA04
		public bool IsWithoutRequest { get; set; }

		// Token: 0x17000830 RID: 2096
		// (get) Token: 0x06002EEE RID: 12014 RVA: 0x0000F80D File Offset: 0x0000DA0D
		// (set) Token: 0x06002EEF RID: 12015 RVA: 0x0000F815 File Offset: 0x0000DA15
		public bool IsVerified { get; set; }

		// Token: 0x06002EF0 RID: 12016 RVA: 0x0000F81E File Offset: 0x0000DA1E
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06002EF1 RID: 12017 RVA: 0x0000F821 File Offset: 0x0000DA21
		private void ClaimRewards(float dollarEquivalent, List<RewardModel> rewards, bool giveRewardsWithoutAnimation, CurrencyEarnReason earnReason, bool bundleContainsNoAds)
		{
		}

		// Token: 0x06002EF2 RID: 12018 RVA: 0x0000F823 File Offset: 0x0000DA23
		private void SendInAppPurchaseEvent(IAPService iapService, StoreModelService storeModelService)
		{
		}

		// Token: 0x06002EF3 RID: 12019 RVA: 0x0000F825 File Offset: 0x0000DA25
		private List<RewardModel> GetRewards(StoreSpecialBundleModel model)
		{
			return null;
		}

		// Token: 0x06002EF4 RID: 12020 RVA: 0x0000F828 File Offset: 0x0000DA28
		private List<RewardModel> GetRewards(StorePermanentBundleModel model)
		{
			return null;
		}

		// Token: 0x06002EF5 RID: 12021 RVA: 0x0000F82B File Offset: 0x0000DA2B
		public void Dispose()
		{
		}
	}
}
