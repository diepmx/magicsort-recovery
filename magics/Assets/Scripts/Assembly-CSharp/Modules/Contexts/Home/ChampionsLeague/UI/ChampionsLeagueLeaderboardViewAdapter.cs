using System;
using System.Collections.Generic;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.ChampionsLeague.UI
{
	// Token: 0x02000AC8 RID: 2760
	public class ChampionsLeagueLeaderboardViewAdapter : ScrollViewAdapter
	{
		// Token: 0x17001176 RID: 4470
		// (get) Token: 0x06005D6A RID: 23914 RVA: 0x0001E69A File Offset: 0x0001C89A
		public override int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06005D6B RID: 23915 RVA: 0x0001E69D File Offset: 0x0001C89D
		public override void Initialize()
		{
		}

		// Token: 0x06005D6C RID: 23916 RVA: 0x0002A66C File Offset: 0x0002886C
		public override Vector3 GetElementSize()
		{
			return default(Vector3);
		}

		// Token: 0x06005D6D RID: 23917 RVA: 0x0002A684 File Offset: 0x00028884
		public override Vector3 GetElementSizeByIndex(int index)
		{
			return default(Vector3);
		}

		// Token: 0x06005D6E RID: 23918 RVA: 0x0001E69F File Offset: 0x0001C89F
		public override BasicView GetView(int index = -1)
		{
			return null;
		}

		// Token: 0x06005D6F RID: 23919 RVA: 0x0001E6A2 File Offset: 0x0001C8A2
		public override void UpdateView(BasicView view, int index)
		{
		}

		// Token: 0x06005D70 RID: 23920 RVA: 0x0001E6A4 File Offset: 0x0001C8A4
		public override void UpdateView(BasicView basicView, object viewModel)
		{
		}

		// Token: 0x06005D71 RID: 23921 RVA: 0x0001E6A6 File Offset: 0x0001C8A6
		public override void Reverse()
		{
		}

		// Token: 0x06005D72 RID: 23922 RVA: 0x0001E6A8 File Offset: 0x0001C8A8
		public void SetUserToIndex(int newRankIndex)
		{
		}

		// Token: 0x06005D73 RID: 23923 RVA: 0x0001E6AA File Offset: 0x0001C8AA
		public int GetIndexEquivalentOfRank(int rank)
		{
			return 0;
		}

		// Token: 0x06005D74 RID: 23924 RVA: 0x0001E6AD File Offset: 0x0001C8AD
		public int GetUserIndex()
		{
			return 0;
		}

		// Token: 0x06005D75 RID: 23925 RVA: 0x0001E6B0 File Offset: 0x0001C8B0
		public void UpdateAllViewElementRanks()
		{
		}

		// Token: 0x06005D76 RID: 23926 RVA: 0x0001E6B2 File Offset: 0x0001C8B2
		public IChampionsLeagueLeaderboardViewModel GetViewModelAt(int index)
		{
			return null;
		}

		// Token: 0x06005D77 RID: 23927 RVA: 0x0001E6B5 File Offset: 0x0001C8B5
		public void RemoveFromModelList(int index)
		{
		}

		// Token: 0x06005D78 RID: 23928 RVA: 0x0001E6B7 File Offset: 0x0001C8B7
		public void InsertToModelList(int index, IChampionsLeagueLeaderboardViewModel playerViewModel)
		{
		}

		// Token: 0x04003669 RID: 13929
		[SerializeField]
		private ChampionsLeagueLeaderboardViewFactory _viewFactory;

		// Token: 0x0400366A RID: 13930
		private List<IChampionsLeagueLeaderboardViewModel> _viewModels;

		// Token: 0x0400366B RID: 13931
		private Dictionary<Type, ChampionsLeagueLeaderboardViewAdapter.ExtraElementInfo> _elementSizeByType;

		// Token: 0x02001190 RID: 4496
		public class ExtraElementInfo
		{
			// Token: 0x04005147 RID: 20807
			public Vector3 Size;
		}
	}
}
