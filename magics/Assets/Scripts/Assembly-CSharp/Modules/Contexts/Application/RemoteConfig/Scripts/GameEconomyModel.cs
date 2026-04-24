using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Inventory.Scripts;

namespace Modules.Contexts.Application.RemoteConfig.Scripts
{
	// Token: 0x02000BE9 RID: 3049
	public class GameEconomyModel
	{
		// Token: 0x170013F9 RID: 5113
		// (get) Token: 0x06006964 RID: 26980 RVA: 0x00022331 File Offset: 0x00020531
		// (set) Token: 0x06006965 RID: 26981 RVA: 0x00022339 File Offset: 0x00020539
		public int RefillPrice { get; set; }

		// Token: 0x170013FA RID: 5114
		// (get) Token: 0x06006966 RID: 26982 RVA: 0x00022342 File Offset: 0x00020542
		// (set) Token: 0x06006967 RID: 26983 RVA: 0x0002234A File Offset: 0x0002054A
		public int PlayOnPrice { get; set; }

		// Token: 0x170013FB RID: 5115
		// (get) Token: 0x06006968 RID: 26984 RVA: 0x00022353 File Offset: 0x00020553
		// (set) Token: 0x06006969 RID: 26985 RVA: 0x0002235B File Offset: 0x0002055B
		public int SecondPlayOnPrice { get; set; }

		// Token: 0x170013FC RID: 5116
		// (get) Token: 0x0600696A RID: 26986 RVA: 0x00022364 File Offset: 0x00020564
		// (set) Token: 0x0600696B RID: 26987 RVA: 0x0002236C File Offset: 0x0002056C
		public int ThirdSecondPlayOnPrice { get; set; }

		// Token: 0x170013FD RID: 5117
		// (get) Token: 0x0600696C RID: 26988 RVA: 0x00022375 File Offset: 0x00020575
		// (set) Token: 0x0600696D RID: 26989 RVA: 0x0002237D File Offset: 0x0002057D
		public int RefillDurationAsMinutes { get; set; }

		// Token: 0x170013FE RID: 5118
		// (get) Token: 0x0600696E RID: 26990 RVA: 0x00022386 File Offset: 0x00020586
		// (set) Token: 0x0600696F RID: 26991 RVA: 0x0002238E File Offset: 0x0002058E
		public int MaxLifeAmount { get; set; }

		// Token: 0x170013FF RID: 5119
		// (get) Token: 0x06006970 RID: 26992 RVA: 0x00022397 File Offset: 0x00020597
		// (set) Token: 0x06006971 RID: 26993 RVA: 0x0002239F File Offset: 0x0002059F
		public int InitialCoin { get; set; }

		// Token: 0x17001400 RID: 5120
		// (get) Token: 0x06006972 RID: 26994 RVA: 0x000223A8 File Offset: 0x000205A8
		// (set) Token: 0x06006973 RID: 26995 RVA: 0x000223B0 File Offset: 0x000205B0
		public int InitialUndoAmount { get; set; }

		// Token: 0x17001401 RID: 5121
		// (get) Token: 0x06006974 RID: 26996 RVA: 0x000223B9 File Offset: 0x000205B9
		// (set) Token: 0x06006975 RID: 26997 RVA: 0x000223C1 File Offset: 0x000205C1
		public int InitialShuffleAmount { get; set; }

		// Token: 0x17001402 RID: 5122
		// (get) Token: 0x06006976 RID: 26998 RVA: 0x000223CA File Offset: 0x000205CA
		// (set) Token: 0x06006977 RID: 26999 RVA: 0x000223D2 File Offset: 0x000205D2
		public int InitialExtraBottleAmount { get; set; }

		// Token: 0x17001403 RID: 5123
		// (get) Token: 0x06006978 RID: 27000 RVA: 0x000223DB File Offset: 0x000205DB
		// (set) Token: 0x06006979 RID: 27001 RVA: 0x000223E3 File Offset: 0x000205E3
		public int InitialFourthBoosterAmount { get; set; }

		// Token: 0x17001404 RID: 5124
		// (get) Token: 0x0600697A RID: 27002 RVA: 0x000223EC File Offset: 0x000205EC
		// (set) Token: 0x0600697B RID: 27003 RVA: 0x000223F4 File Offset: 0x000205F4
		public int UndoUnlockAtLevel { get; set; }

		// Token: 0x17001405 RID: 5125
		// (get) Token: 0x0600697C RID: 27004 RVA: 0x000223FD File Offset: 0x000205FD
		// (set) Token: 0x0600697D RID: 27005 RVA: 0x00022405 File Offset: 0x00020605
		public int ShuffleUnlockAtLevel { get; set; }

		// Token: 0x17001406 RID: 5126
		// (get) Token: 0x0600697E RID: 27006 RVA: 0x0002240E File Offset: 0x0002060E
		// (set) Token: 0x0600697F RID: 27007 RVA: 0x00022416 File Offset: 0x00020616
		public int ExtraBottleUnlockAtLevel { get; set; }

		// Token: 0x17001407 RID: 5127
		// (get) Token: 0x06006980 RID: 27008 RVA: 0x0002241F File Offset: 0x0002061F
		// (set) Token: 0x06006981 RID: 27009 RVA: 0x00022427 File Offset: 0x00020627
		public int UndoPrice { get; set; }

		// Token: 0x17001408 RID: 5128
		// (get) Token: 0x06006982 RID: 27010 RVA: 0x00022430 File Offset: 0x00020630
		// (set) Token: 0x06006983 RID: 27011 RVA: 0x00022438 File Offset: 0x00020638
		public int ShufflePrice { get; set; }

		// Token: 0x17001409 RID: 5129
		// (get) Token: 0x06006984 RID: 27012 RVA: 0x00022441 File Offset: 0x00020641
		// (set) Token: 0x06006985 RID: 27013 RVA: 0x00022449 File Offset: 0x00020649
		public int ExtraBottlePrice { get; set; }

		// Token: 0x1700140A RID: 5130
		// (get) Token: 0x06006986 RID: 27014 RVA: 0x00022452 File Offset: 0x00020652
		// (set) Token: 0x06006987 RID: 27015 RVA: 0x0002245A File Offset: 0x0002065A
		public int MegaShufflePrice { get; set; }

		// Token: 0x1700140B RID: 5131
		// (get) Token: 0x06006988 RID: 27016 RVA: 0x00022463 File Offset: 0x00020663
		// (set) Token: 0x06006989 RID: 27017 RVA: 0x0002246B File Offset: 0x0002066B
		public int RevealPrice { get; set; }

		// Token: 0x1700140C RID: 5132
		// (get) Token: 0x0600698A RID: 27018 RVA: 0x00022474 File Offset: 0x00020674
		// (set) Token: 0x0600698B RID: 27019 RVA: 0x0002247C File Offset: 0x0002067C
		public List<PlayOnConfigModel> PlayOnConfigModels { get; set; }

		// Token: 0x1700140D RID: 5133
		// (get) Token: 0x0600698C RID: 27020 RVA: 0x00022485 File Offset: 0x00020685
		// (set) Token: 0x0600698D RID: 27021 RVA: 0x0002248D File Offset: 0x0002068D
		public bool IsFirstPlayOnFree { get; set; }

		// Token: 0x0600698E RID: 27022 RVA: 0x00022496 File Offset: 0x00020696
		public int GetPriceByCurrency(CurrencyType currencyType)
		{
			return 0;
		}
	}
}
