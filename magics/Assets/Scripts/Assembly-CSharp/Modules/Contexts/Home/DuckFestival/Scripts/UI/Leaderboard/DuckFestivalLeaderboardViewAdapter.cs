using System;
using System.Collections.Generic;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.DuckFestival.Scripts.UI.Leaderboard
{
	// Token: 0x02000A42 RID: 2626
	public class DuckFestivalLeaderboardViewAdapter : ScrollViewAdapter
	{
		// Token: 0x170010CC RID: 4300
		// (get) Token: 0x0600590F RID: 22799 RVA: 0x0001D243 File Offset: 0x0001B443
		public override int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06005910 RID: 22800 RVA: 0x0001D246 File Offset: 0x0001B446
		public override void Initialize()
		{
		}

		// Token: 0x06005911 RID: 22801 RVA: 0x0002A54C File Offset: 0x0002874C
		public override Vector3 GetElementSize()
		{
			return default(Vector3);
		}

		// Token: 0x06005912 RID: 22802 RVA: 0x0002A564 File Offset: 0x00028764
		public override Vector3 GetElementSizeByIndex(int index)
		{
			return default(Vector3);
		}

		// Token: 0x06005913 RID: 22803 RVA: 0x0001D248 File Offset: 0x0001B448
		public override BasicView GetView(int index = -1)
		{
			return null;
		}

		// Token: 0x06005914 RID: 22804 RVA: 0x0001D24B File Offset: 0x0001B44B
		public override void UpdateView(BasicView view, int index)
		{
		}

		// Token: 0x06005915 RID: 22805 RVA: 0x0001D24D File Offset: 0x0001B44D
		public override void UpdateView(BasicView basicView, object viewModel)
		{
		}

		// Token: 0x06005916 RID: 22806 RVA: 0x0001D24F File Offset: 0x0001B44F
		public override void Reverse()
		{
		}

		// Token: 0x06005917 RID: 22807 RVA: 0x0001D251 File Offset: 0x0001B451
		public void SetUserToIndex(int newRankIndex)
		{
		}

		// Token: 0x06005918 RID: 22808 RVA: 0x0001D253 File Offset: 0x0001B453
		public int GetIndexEquivalentOfRank(int rank)
		{
			return 0;
		}

		// Token: 0x06005919 RID: 22809 RVA: 0x0001D256 File Offset: 0x0001B456
		public int GetUserIndex()
		{
			return 0;
		}

		// Token: 0x0600591A RID: 22810 RVA: 0x0001D259 File Offset: 0x0001B459
		public void UpdateAllViewElementRanks()
		{
		}

		// Token: 0x0600591B RID: 22811 RVA: 0x0001D25B File Offset: 0x0001B45B
		public DuckFestivalLeaderboardViewModel GetViewModelAt(int index)
		{
			return null;
		}

		// Token: 0x0600591C RID: 22812 RVA: 0x0001D25E File Offset: 0x0001B45E
		public void RemoveFromModelList(int index)
		{
		}

		// Token: 0x0600591D RID: 22813 RVA: 0x0001D260 File Offset: 0x0001B460
		public void InsertToModelList(int index, DuckFestivalLeaderboardViewModel playerViewModel)
		{
		}

		// Token: 0x0400332F RID: 13103
		[SerializeField]
		private DuckFestivalLeaderboardViewFactory _viewFactory;

		// Token: 0x04003330 RID: 13104
		[SerializeField]
		private Vector3 _elementSize;

		// Token: 0x04003331 RID: 13105
		[SerializeField]
		private DuckFestivalLeaderboardFramesController _leaderboardFramesController;

		// Token: 0x04003332 RID: 13106
		private List<DuckFestivalLeaderboardViewModel> _viewModels;
	}
}
