using System;
using UnityEngine;

namespace Modules.Contexts.Home.ChampionsLeague.UI
{
	// Token: 0x02000AC1 RID: 2753
	public class ChampionsLeagueLeaderboardInProgressViewState : MonoBehaviour
	{
		// Token: 0x06005D3C RID: 23868 RVA: 0x0001E58D File Offset: 0x0001C78D
		public void Show(bool shouldForceShowIncreaseProgressAnimation)
		{
		}

		// Token: 0x06005D3D RID: 23869 RVA: 0x0001E58F File Offset: 0x0001C78F
		public void Hide()
		{
		}

		// Token: 0x06005D3E RID: 23870 RVA: 0x0001E591 File Offset: 0x0001C791
		public void Dispose()
		{
		}

		// Token: 0x04003643 RID: 13891
		[SerializeField]
		private ChampionsLeagueLeaderboardElementPlacementController _placementController;

		// Token: 0x04003644 RID: 13892
		[SerializeField]
		private Transform _inProgressStateParent;
	}
}
