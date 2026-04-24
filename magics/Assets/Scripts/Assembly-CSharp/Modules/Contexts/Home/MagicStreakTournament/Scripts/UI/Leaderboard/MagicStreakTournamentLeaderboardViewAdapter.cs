using System;
using System.Collections.Generic;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts.UI.Leaderboard
{
	// Token: 0x020008B2 RID: 2226
	public class MagicStreakTournamentLeaderboardViewAdapter : ScrollViewAdapter
	{
		// Token: 0x17000D26 RID: 3366
		// (get) Token: 0x06004839 RID: 18489 RVA: 0x000178C4 File Offset: 0x00015AC4
		public override int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0600483A RID: 18490 RVA: 0x000178C7 File Offset: 0x00015AC7
		public override void Initialize()
		{
		}

		// Token: 0x0600483B RID: 18491 RVA: 0x00029F7C File Offset: 0x0002817C
		public override Vector3 GetElementSize()
		{
			return default(Vector3);
		}

		// Token: 0x0600483C RID: 18492 RVA: 0x000178C9 File Offset: 0x00015AC9
		public override BasicView GetView(int index = -1)
		{
			return null;
		}

		// Token: 0x0600483D RID: 18493 RVA: 0x000178CC File Offset: 0x00015ACC
		public override void UpdateView(BasicView view, int index)
		{
		}

		// Token: 0x0600483E RID: 18494 RVA: 0x000178CE File Offset: 0x00015ACE
		public override void UpdateView(BasicView basicView, object viewModel)
		{
		}

		// Token: 0x0600483F RID: 18495 RVA: 0x000178D0 File Offset: 0x00015AD0
		public void UpdateAllViewElementRanks()
		{
		}

		// Token: 0x06004840 RID: 18496 RVA: 0x000178D2 File Offset: 0x00015AD2
		public void SetUserToIndex(int newRankIndex)
		{
		}

		// Token: 0x06004841 RID: 18497 RVA: 0x000178D4 File Offset: 0x00015AD4
		public MagicStreakTournamentLeaderboardPlayerViewModel GetViewModelAt(int index)
		{
			return null;
		}

		// Token: 0x06004842 RID: 18498 RVA: 0x000178D7 File Offset: 0x00015AD7
		public void RemoveFromModelList(int index)
		{
		}

		// Token: 0x06004843 RID: 18499 RVA: 0x000178D9 File Offset: 0x00015AD9
		public void InsertToModelList(int index, MagicStreakTournamentLeaderboardPlayerViewModel playerViewModel)
		{
		}

		// Token: 0x06004844 RID: 18500 RVA: 0x000178DB File Offset: 0x00015ADB
		public int GetUserIndex()
		{
			return 0;
		}

		// Token: 0x06004845 RID: 18501 RVA: 0x000178DE File Offset: 0x00015ADE
		public override void Reverse()
		{
		}

		// Token: 0x0400296C RID: 10604
		[SerializeField]
		private MagicStreakTournamentLeaderboardFactory _factory;

		// Token: 0x0400296D RID: 10605
		private List<MagicStreakTournamentLeaderboardPlayerViewModel> _viewModels;
	}
}
