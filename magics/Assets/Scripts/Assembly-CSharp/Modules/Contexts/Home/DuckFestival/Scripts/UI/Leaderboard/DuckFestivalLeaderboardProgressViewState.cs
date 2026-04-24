using System;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.DuckFestival.Scripts.UI.Leaderboard
{
	// Token: 0x02000A41 RID: 2625
	public class DuckFestivalLeaderboardProgressViewState : MonoBehaviour
	{
		// Token: 0x06005908 RID: 22792 RVA: 0x0001D22F File Offset: 0x0001B42F
		private void Awake()
		{
		}

		// Token: 0x06005909 RID: 22793 RVA: 0x0001D231 File Offset: 0x0001B431
		private void OnCloseButtonDown()
		{
		}

		// Token: 0x0600590A RID: 22794 RVA: 0x0001D233 File Offset: 0x0001B433
		private void OnDestroy()
		{
		}

		// Token: 0x0600590B RID: 22795 RVA: 0x0001D235 File Offset: 0x0001B435
		public void Show(bool shouldForceShowIncreaseProgressAnimation)
		{
		}

		// Token: 0x0600590C RID: 22796 RVA: 0x0001D237 File Offset: 0x0001B437
		public void Hide()
		{
		}

		// Token: 0x0600590D RID: 22797 RVA: 0x0001D239 File Offset: 0x0001B439
		public void Dispose()
		{
		}

		// Token: 0x0400332C RID: 13100
		[SerializeField]
		private DuckFestivalLeaderboardElementPlacementController _placementController;

		// Token: 0x0400332D RID: 13101
		[SerializeField]
		private Transform _inProgressStateParent;

		// Token: 0x0400332E RID: 13102
		[SerializeField]
		private Button _closeButton;
	}
}
