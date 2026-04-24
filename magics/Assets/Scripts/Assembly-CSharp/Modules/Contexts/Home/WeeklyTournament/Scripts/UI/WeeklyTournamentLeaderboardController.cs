using System;
using System.Collections.Generic;
using Modules.Contexts.Home.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.WeeklyTournament.Scripts.UI
{
	// Token: 0x020004E1 RID: 1249
	public class WeeklyTournamentLeaderboardController : MonoBehaviour
	{
		// Token: 0x06002421 RID: 9249 RVA: 0x0000C2B7 File Offset: 0x0000A4B7
		public void Awake()
		{
		}

		// Token: 0x06002422 RID: 9250 RVA: 0x0000C2B9 File Offset: 0x0000A4B9
		public void OnDestroy()
		{
		}

		// Token: 0x06002423 RID: 9251 RVA: 0x0000C2BB File Offset: 0x0000A4BB
		public void Initialize()
		{
		}

		// Token: 0x06002424 RID: 9252 RVA: 0x0000C2BD File Offset: 0x0000A4BD
		public void Dispose()
		{
		}

		// Token: 0x06002425 RID: 9253 RVA: 0x0000C2BF File Offset: 0x0000A4BF
		public void Show()
		{
		}

		// Token: 0x06002426 RID: 9254 RVA: 0x0000C2C1 File Offset: 0x0000A4C1
		public void Hide()
		{
		}

		// Token: 0x06002427 RID: 9255 RVA: 0x0000C2C3 File Offset: 0x0000A4C3
		private void UpdateView()
		{
		}

		// Token: 0x06002428 RID: 9256 RVA: 0x0000C2C5 File Offset: 0x0000A4C5
		private void UpdateViewModels()
		{
		}

		// Token: 0x04001357 RID: 4951
		private WeeklyTournamentService _weeklyTournamentService;

		// Token: 0x04001358 RID: 4952
		[SerializeField]
		private WeeklyTournamentInProgressView _weeklyTournamentInProgressView;

		// Token: 0x04001359 RID: 4953
		[SerializeField]
		private WeeklyTournamentInResultView _weeklyTournamentInResultView;

		// Token: 0x0400135A RID: 4954
		private List<WeeklyTournamentLeaderboardPlayerViewModel> _degreeViewModels;

		// Token: 0x0400135B RID: 4955
		private List<WeeklyTournamentLeaderboardPlayerViewModel> _viewModels;

		// Token: 0x0400135C RID: 4956
		[SerializeField]
		private GameObject _noInternetConnectionGameObject;

		// Token: 0x0400135D RID: 4957
		[SerializeField]
		private GameObject _visibleParentGameObject;

		// Token: 0x0400135E RID: 4958
		[SerializeField]
		private GameObject _heroImage;

		// Token: 0x0400135F RID: 4959
		private bool _isInitialized;

		// Token: 0x04001360 RID: 4960
		private HomeUIRoot _homeUIRoot;
	}
}
