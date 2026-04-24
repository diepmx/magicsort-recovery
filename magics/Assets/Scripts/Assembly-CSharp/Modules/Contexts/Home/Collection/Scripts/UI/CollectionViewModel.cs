using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Reward.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.Collection.Scripts.UI
{
	// Token: 0x02000AA6 RID: 2726
	public class CollectionViewModel
	{
		// Token: 0x1700114A RID: 4426
		// (get) Token: 0x06005C91 RID: 23697 RVA: 0x0001E23A File Offset: 0x0001C43A
		// (set) Token: 0x06005C92 RID: 23698 RVA: 0x0001E242 File Offset: 0x0001C442
		public List<CollectionThemeData> Themes { get; set; }

		// Token: 0x1700114B RID: 4427
		// (get) Token: 0x06005C93 RID: 23699 RVA: 0x0001E24B File Offset: 0x0001C44B
		// (set) Token: 0x06005C94 RID: 23700 RVA: 0x0001E253 File Offset: 0x0001C453
		public Dictionary<string, CollectionThemeData> CardIdThemeMap { get; set; }

		// Token: 0x1700114C RID: 4428
		// (get) Token: 0x06005C95 RID: 23701 RVA: 0x0001E25C File Offset: 0x0001C45C
		// (set) Token: 0x06005C96 RID: 23702 RVA: 0x0001E264 File Offset: 0x0001C464
		public List<CollectionBonusChestModel> BonusChests { get; set; }

		// Token: 0x1700114D RID: 4429
		// (get) Token: 0x06005C97 RID: 23703 RVA: 0x0001E26D File Offset: 0x0001C46D
		// (set) Token: 0x06005C98 RID: 23704 RVA: 0x0001E275 File Offset: 0x0001C475
		public int TotalCardCount { get; set; }

		// Token: 0x1700114E RID: 4430
		// (get) Token: 0x06005C99 RID: 23705 RVA: 0x0001E27E File Offset: 0x0001C47E
		// (set) Token: 0x06005C9A RID: 23706 RVA: 0x0001E286 File Offset: 0x0001C486
		public List<CollectionThemeRewardModel> ThemeRewards { get; set; }

		// Token: 0x1700114F RID: 4431
		// (get) Token: 0x06005C9B RID: 23707 RVA: 0x0001E28F File Offset: 0x0001C48F
		// (set) Token: 0x06005C9C RID: 23708 RVA: 0x0001E297 File Offset: 0x0001C497
		public string CollectionName { get; set; }

		// Token: 0x17001150 RID: 4432
		// (get) Token: 0x06005C9D RID: 23709 RVA: 0x0001E2A0 File Offset: 0x0001C4A0
		// (set) Token: 0x06005C9E RID: 23710 RVA: 0x0001E2A8 File Offset: 0x0001C4A8
		public string TokenName { get; set; }

		// Token: 0x17001151 RID: 4433
		// (get) Token: 0x06005C9F RID: 23711 RVA: 0x0001E2B1 File Offset: 0x0001C4B1
		// (set) Token: 0x06005CA0 RID: 23712 RVA: 0x0001E2B9 File Offset: 0x0001C4B9
		public Dictionary<string, int> ThemesProgress { get; set; }

		// Token: 0x17001152 RID: 4434
		// (get) Token: 0x06005CA1 RID: 23713 RVA: 0x0001E2C2 File Offset: 0x0001C4C2
		// (set) Token: 0x06005CA2 RID: 23714 RVA: 0x0001E2CA File Offset: 0x0001C4CA
		public Dictionary<string, int> ThemesNewCardCounts { get; set; }

		// Token: 0x17001153 RID: 4435
		// (get) Token: 0x06005CA3 RID: 23715 RVA: 0x0001E2D3 File Offset: 0x0001C4D3
		// (set) Token: 0x06005CA4 RID: 23716 RVA: 0x0001E2DB File Offset: 0x0001C4DB
		public int ExtraStarCount { get; set; }

		// Token: 0x17001154 RID: 4436
		// (get) Token: 0x06005CA5 RID: 23717 RVA: 0x0001E2E4 File Offset: 0x0001C4E4
		// (set) Token: 0x06005CA6 RID: 23718 RVA: 0x0001E2EC File Offset: 0x0001C4EC
		public bool IsGoldCollectionActive { get; set; }

		// Token: 0x17001155 RID: 4437
		// (get) Token: 0x06005CA7 RID: 23719 RVA: 0x0001E2F5 File Offset: 0x0001C4F5
		// (set) Token: 0x06005CA8 RID: 23720 RVA: 0x0001E2FD File Offset: 0x0001C4FD
		public int TotalCardProgress { get; set; }

		// Token: 0x17001156 RID: 4438
		// (get) Token: 0x06005CA9 RID: 23721 RVA: 0x0001E306 File Offset: 0x0001C506
		// (set) Token: 0x06005CAA RID: 23722 RVA: 0x0001E30E File Offset: 0x0001C50E
		public string ActiveTokenId { get; set; }

		// Token: 0x17001157 RID: 4439
		// (get) Token: 0x06005CAB RID: 23723 RVA: 0x0001E317 File Offset: 0x0001C517
		// (set) Token: 0x06005CAC RID: 23724 RVA: 0x0001E31F File Offset: 0x0001C51F
		public Dictionary<string, Sprite> ThemeIcons { get; set; }

		// Token: 0x17001158 RID: 4440
		// (get) Token: 0x06005CAD RID: 23725 RVA: 0x0001E328 File Offset: 0x0001C528
		// (set) Token: 0x06005CAE RID: 23726 RVA: 0x0001E330 File Offset: 0x0001C530
		public Dictionary<string, Sprite> CardIcons { get; set; }

		// Token: 0x17001159 RID: 4441
		// (get) Token: 0x06005CAF RID: 23727 RVA: 0x0001E339 File Offset: 0x0001C539
		// (set) Token: 0x06005CB0 RID: 23728 RVA: 0x0001E341 File Offset: 0x0001C541
		public RewardModel ActiveCollectionReward { get; set; }

		// Token: 0x1700115A RID: 4442
		// (get) Token: 0x06005CB1 RID: 23729 RVA: 0x0001E34A File Offset: 0x0001C54A
		// (set) Token: 0x06005CB2 RID: 23730 RVA: 0x0001E352 File Offset: 0x0001C552
		public RewardModel ActiveCollectionRewardWithToken { get; set; }

		// Token: 0x1700115B RID: 4443
		// (get) Token: 0x06005CB3 RID: 23731 RVA: 0x0001E35B File Offset: 0x0001C55B
		// (set) Token: 0x06005CB4 RID: 23732 RVA: 0x0001E363 File Offset: 0x0001C563
		public bool IsEventActive { get; set; }

		// Token: 0x06005CB5 RID: 23733 RVA: 0x0001E36C File Offset: 0x0001C56C
		public Sprite GetThemeIcon(string themeId)
		{
			return null;
		}

		// Token: 0x06005CB6 RID: 23734 RVA: 0x0001E36F File Offset: 0x0001C56F
		public Sprite GetCardIcon(string cardId)
		{
			return null;
		}

		// Token: 0x06005CB7 RID: 23735 RVA: 0x0001E372 File Offset: 0x0001C572
		public int GetThemeProgress(string themeId)
		{
			return 0;
		}

		// Token: 0x06005CB8 RID: 23736 RVA: 0x0001E375 File Offset: 0x0001C575
		public int GetThemeNewCardCount(string themeId)
		{
			return 0;
		}
	}
}
