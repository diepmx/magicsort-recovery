using System;
using System.Collections.Generic;
using Modules.Contexts.Home.TeamArena.UI.Popups.StepRewardsScrollBar;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.TeamArena.UI.Popups
{
	// Token: 0x020005F8 RID: 1528
	public class TeamArenaEventInProgressController : MonoBehaviour
	{
		// Token: 0x06002E0B RID: 11787 RVA: 0x0000F4C3 File Offset: 0x0000D6C3
		public void Show(List<TeamArenaProgressStepViewModel> steps, bool canContribute, bool allStepsCompleted)
		{
		}

		// Token: 0x06002E0C RID: 11788 RVA: 0x0000F4C5 File Offset: 0x0000D6C5
		public void Hide()
		{
		}

		// Token: 0x06002E0D RID: 11789 RVA: 0x0000F4C7 File Offset: 0x0000D6C7
		public void Dispose()
		{
		}

		// Token: 0x06002E0E RID: 11790 RVA: 0x0000F4C9 File Offset: 0x0000D6C9
		private void ShowProgress(List<TeamArenaProgressStepViewModel> steps, bool canContribute, bool allStepsCompleted)
		{
		}

		// Token: 0x06002E0F RID: 11791 RVA: 0x0000F4CB File Offset: 0x0000D6CB
		private void OnEnable()
		{
		}

		// Token: 0x06002E10 RID: 11792 RVA: 0x0000F4CD File Offset: 0x0000D6CD
		private void OnDisable()
		{
		}

		// Token: 0x06002E11 RID: 11793 RVA: 0x0000F4CF File Offset: 0x0000D6CF
		private void OnStepsButtonSelected()
		{
		}

		// Token: 0x040019D1 RID: 6609
		[SerializeField]
		private TeamArenaEventProgressBarController _progressBar;

		// Token: 0x040019D2 RID: 6610
		[SerializeField]
		private TeamArenaLeaderboardController _leaderboardController;

		// Token: 0x040019D3 RID: 6611
		[SerializeField]
		private Button _stepsButton;

		// Token: 0x040019D4 RID: 6612
		[SerializeField]
		private TeamArenaStepsRewardTooltip _stepsRewardTooltip;

		// Token: 0x040019D5 RID: 6613
		private TeamArenaService _teamArenaService;

		// Token: 0x040019D6 RID: 6614
		private bool _canContribute;
	}
}
