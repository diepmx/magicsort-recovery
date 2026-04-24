using System;
using System.Collections.Generic;
using Modules.Contexts.Application.IAP.Scripts;

namespace Modules.Contexts.Home.Store.Scripts
{
	// Token: 0x02000638 RID: 1592
	public class StoreViewModel
	{
		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x06002FC7 RID: 12231 RVA: 0x0000FC87 File Offset: 0x0000DE87
		// (set) Token: 0x06002FC8 RID: 12232 RVA: 0x0000FC8F File Offset: 0x0000DE8F
		public StoreViewType StoreViewType { get; private set; }

		// Token: 0x17000859 RID: 2137
		// (get) Token: 0x06002FC9 RID: 12233 RVA: 0x0000FC98 File Offset: 0x0000DE98
		// (set) Token: 0x06002FCA RID: 12234 RVA: 0x0000FCA0 File Offset: 0x0000DEA0
		public IAPConfigModel IAPConfigModel { get; private set; }

		// Token: 0x1700085A RID: 2138
		// (get) Token: 0x06002FCB RID: 12235 RVA: 0x0000FCA9 File Offset: 0x0000DEA9
		// (set) Token: 0x06002FCC RID: 12236 RVA: 0x0000FCB1 File Offset: 0x0000DEB1
		public string HeaderKey { get; private set; }

		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x06002FCD RID: 12237 RVA: 0x0000FCBA File Offset: 0x0000DEBA
		// (set) Token: 0x06002FCE RID: 12238 RVA: 0x0000FCC2 File Offset: 0x0000DEC2
		public bool IsPopular { get; private set; }

		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x06002FCF RID: 12239 RVA: 0x0000FCCB File Offset: 0x0000DECB
		// (set) Token: 0x06002FD0 RID: 12240 RVA: 0x0000FCD3 File Offset: 0x0000DED3
		public bool IsBest { get; private set; }

		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x06002FD1 RID: 12241 RVA: 0x0000FCDC File Offset: 0x0000DEDC
		// (set) Token: 0x06002FD2 RID: 12242 RVA: 0x0000FCE4 File Offset: 0x0000DEE4
		public string DiscountText { get; private set; }

		// Token: 0x1700085E RID: 2142
		// (get) Token: 0x06002FD3 RID: 12243 RVA: 0x0000FCED File Offset: 0x0000DEED
		// (set) Token: 0x06002FD4 RID: 12244 RVA: 0x0000FCF5 File Offset: 0x0000DEF5
		public int LifeDurationInHours { get; private set; }

		// Token: 0x1700085F RID: 2143
		// (get) Token: 0x06002FD5 RID: 12245 RVA: 0x0000FCFE File Offset: 0x0000DEFE
		// (set) Token: 0x06002FD6 RID: 12246 RVA: 0x0000FD06 File Offset: 0x0000DF06
		public int ShuffleAmount { get; private set; }

		// Token: 0x17000860 RID: 2144
		// (get) Token: 0x06002FD7 RID: 12247 RVA: 0x0000FD0F File Offset: 0x0000DF0F
		// (set) Token: 0x06002FD8 RID: 12248 RVA: 0x0000FD17 File Offset: 0x0000DF17
		public int ExtraBottleAmount { get; private set; }

		// Token: 0x17000861 RID: 2145
		// (get) Token: 0x06002FD9 RID: 12249 RVA: 0x0000FD20 File Offset: 0x0000DF20
		// (set) Token: 0x06002FDA RID: 12250 RVA: 0x0000FD28 File Offset: 0x0000DF28
		public int UndoAmount { get; private set; }

		// Token: 0x17000862 RID: 2146
		// (get) Token: 0x06002FDB RID: 12251 RVA: 0x0000FD31 File Offset: 0x0000DF31
		// (set) Token: 0x06002FDC RID: 12252 RVA: 0x0000FD39 File Offset: 0x0000DF39
		public int CoinAmount { get; private set; }

		// Token: 0x17000863 RID: 2147
		// (get) Token: 0x06002FDD RID: 12253 RVA: 0x0000FD42 File Offset: 0x0000DF42
		// (set) Token: 0x06002FDE RID: 12254 RVA: 0x0000FD4A File Offset: 0x0000DF4A
		public int PictureId { get; private set; }

		// Token: 0x17000864 RID: 2148
		// (get) Token: 0x06002FDF RID: 12255 RVA: 0x0000FD53 File Offset: 0x0000DF53
		// (set) Token: 0x06002FE0 RID: 12256 RVA: 0x0000FD5B File Offset: 0x0000DF5B
		public bool IsExistNoAds { get; private set; }

		// Token: 0x17000865 RID: 2149
		// (get) Token: 0x06002FE1 RID: 12257 RVA: 0x0000FD64 File Offset: 0x0000DF64
		// (set) Token: 0x06002FE2 RID: 12258 RVA: 0x0000FD6C File Offset: 0x0000DF6C
		public bool ShouldCloseAds { get; private set; }

		// Token: 0x17000866 RID: 2150
		// (get) Token: 0x06002FE3 RID: 12259 RVA: 0x0000FD75 File Offset: 0x0000DF75
		// (set) Token: 0x06002FE4 RID: 12260 RVA: 0x0000FD7D File Offset: 0x0000DF7D
		public List<StoreViewModel> ContainedBundleViewModels { get; private set; }

		// Token: 0x06002FE5 RID: 12261 RVA: 0x0000FD86 File Offset: 0x0000DF86
		public void Initialize(object storeBundleModel)
		{
		}

		// Token: 0x06002FE6 RID: 12262 RVA: 0x0000FD88 File Offset: 0x0000DF88
		private void Initialize(StoreBundleModel storeBundleModel)
		{
		}

		// Token: 0x06002FE7 RID: 12263 RVA: 0x0000FD8A File Offset: 0x0000DF8A
		public void Dispose()
		{
		}

		// Token: 0x06002FE8 RID: 12264 RVA: 0x0000FD8C File Offset: 0x0000DF8C
		private void Initialize(StorePermanentBundleModel permanentBundleModel)
		{
		}

		// Token: 0x06002FE9 RID: 12265 RVA: 0x0000FD8E File Offset: 0x0000DF8E
		private void Initialize(StoreSpecialBundleModel specialBundleModel)
		{
		}

		// Token: 0x06002FEA RID: 12266 RVA: 0x0000FD90 File Offset: 0x0000DF90
		private void Initialize(StoreBundleContainerModel bundleContainerModel)
		{
		}

		// Token: 0x06002FEB RID: 12267 RVA: 0x0000FD92 File Offset: 0x0000DF92
		private void Initialize(StoreDailyRewardModel storeDailyRewardModel)
		{
		}

		// Token: 0x06002FEC RID: 12268 RVA: 0x0000FD94 File Offset: 0x0000DF94
		private void Initialize(StoreMagicPassOfferModel storeMagicPassModel)
		{
		}

		// Token: 0x06002FED RID: 12269 RVA: 0x0000FD96 File Offset: 0x0000DF96
		private void Initialize(StoreViewType storeViewType)
		{
		}
	}
}
